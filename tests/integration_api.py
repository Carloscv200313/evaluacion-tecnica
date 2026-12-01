import concurrent.futures
import datetime
import json
import itertools
import os
import secrets
import subprocess
import unittest
import urllib.error
import urllib.request
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
API_URL = os.environ.get("TEST_API_URL", "http://localhost:5226/api").rstrip("/")


def request(method, path, payload=None):
    encoded = None if payload is None else json.dumps(payload).encode("utf-8")
    operation = urllib.request.Request(
        API_URL + path, data=encoded, method=method,
        headers={"Content-Type": "application/json"},
    )
    try:
        response = urllib.request.urlopen(operation, timeout=20)
    except urllib.error.HTTPError as error:
        response = error
    with response:
        body = response.read().decode("utf-8")
        return response.status, json.loads(body) if body else None, response.headers


def execute_sql(statement):
    result = subprocess.run(
        ["docker", "compose", "exec", "-T", "sqlserver", "sh", "-c",
         'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd '
         '-S localhost -U sa -C -b -d BeneficiariosDB -h -1 -W'],
        input="SET NOCOUNT ON;\n" + statement + "\nGO\n", text=True,
        capture_output=True, cwd=ROOT, check=True,
    )
    return [line.strip() for line in result.stdout.splitlines() if line.strip()]


class BeneficiariosApiIntegrationTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        status, _, _ = request("GET", "/documentos-identidad")
        if status != 200:
            raise RuntimeError("La API debe estar disponible y conectada a SQL Server.")
        cls.fixture_token = secrets.token_hex(4)
        cls.ids = []
        cls.document_numbers = itertools.count(1)
        cls.document_ids = []
        cls.addClassCleanup(cls.cleanup_fixtures)
        for suffix, length, numeric, active in [("N", 8, 1, 1), ("A", 9, 0, 1), ("I", 8, 1, 0)]:
            abbreviation = cls.fixture_token + suffix
            lines = execute_sql(
                "INSERT INTO dbo.DocumentoIdentidad (Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo) "
                f"OUTPUT inserted.Id VALUES ('Prueba de integración', '{abbreviation}', 'Pruebas', {length}, {numeric}, {active});"
            )
            cls.document_ids.append(int(lines[0]))
        cls.numeric_id, cls.text_id, cls.inactive_id = cls.document_ids

    @classmethod
    def cleanup_fixtures(cls):
        errors = []
        for beneficiary_id in cls.ids:
            status, _, _ = request("DELETE", f"/beneficiarios/{beneficiary_id}")
            if status not in (204, 404):
                errors.append(f"No se pudo limpiar beneficiario {beneficiary_id}: HTTP {status}")
        if cls.document_ids:
            document_ids = ",".join(str(value) for value in cls.document_ids)
            execute_sql(f"DELETE FROM dbo.DocumentoIdentidad WHERE Id IN ({document_ids});")
        if errors:
            raise AssertionError("; ".join(errors))

    def payload(self, **changes):
        data = {
            "nombres": "Prueba automática",
            "apellidos": "Integración independiente",
            "documentoIdentidadId": self.numeric_id,
            "numeroDocumento": str(next(self.document_numbers)).zfill(8),
            "fechaNacimiento": "1992-02-29",
            "sexo": "F",
        }
        data.update(changes)
        return data

    def create(self, data=None):
        data = data or self.payload()
        status, body, headers = request("POST", "/beneficiarios", data)
        if status == 201:
            self.ids.append(body["id"])
        self.assertEqual(201, status, body)
        self.assertIn(f"/api/beneficiarios/{body['id']}", headers["Location"])
        return body

    def assert_validation(self, data, field=None):
        status, body, headers = request("POST", "/beneficiarios", data)
        self.assertEqual(400, status, body)
        self.assertEqual(400, body["status"])
        self.assertIn("application/problem+json", headers["Content-Type"])
        self.assertIn("errors", body)
        if field:
            self.assertIn(field.lower(), [key.lower() for key in body["errors"]])
        self.assertNotIn("stackTrace", body)

    def test_01_crear_datos_validos(self):
        data = self.payload()
        body = self.create(data)
        self.assertEqual(data["nombres"], body["nombres"])
        self.assertEqual(data["numeroDocumento"], body["numeroDocumento"])
        self.assertEqual(data["fechaNacimiento"], body["fechaNacimiento"])

    def test_02_listar_beneficiarios(self):
        created = self.create()
        status, body, _ = request("GET", "/beneficiarios")
        self.assertEqual(200, status)
        self.assertIn(created["id"], [item["id"] for item in body])

    def test_03_obtener_por_id(self):
        created = self.create()
        status, body, _ = request("GET", f"/beneficiarios/{created['id']}")
        self.assertEqual(200, status)
        self.assertEqual(created, body)

    def test_04_editar_beneficiario(self):
        data = self.payload()
        created = self.create(data)
        data.update(nombres="Nombre actualizado", sexo="M", fechaNacimiento="2000-01-01")
        status, body, _ = request("PUT", f"/beneficiarios/{created['id']}", data)
        self.assertEqual(200, status, body)
        status, persisted, _ = request("GET", f"/beneficiarios/{created['id']}")
        self.assertEqual(200, status)
        self.assertEqual("Nombre actualizado", persisted["nombres"])
        self.assertEqual("2000-01-01", persisted["fechaNacimiento"])
        self.assertEqual("M", persisted["sexo"])

    def test_05_eliminar_beneficiario(self):
        created = self.create()
        status, body, _ = request("DELETE", f"/beneficiarios/{created['id']}")
        self.assertEqual(204, status)
        self.assertIsNone(body)
        status, _, _ = request("GET", f"/beneficiarios/{created['id']}")
        self.assertEqual(404, status)

    def test_06_rechazar_duplicado(self):
        data = self.payload()
        self.create(data)
        status, body, _ = request("POST", "/beneficiarios", data)
        self.assertEqual(409, status, body)
        self.assertEqual(409, body["status"])
        self.assertNotIn("SqlException", json.dumps(body))
        self.assertNotIn("Password", json.dumps(body))

    def test_07_rechazar_longitud_incorrecta(self):
        for value in ["1234567", "123456789"]:
            with self.subTest(value=value):
                self.assert_validation(self.payload(numeroDocumento=value), "NumeroDocumento")

    def test_08_rechazar_letras_en_documento_numerico(self):
        self.assert_validation(self.payload(numeroDocumento="1234567A"), "NumeroDocumento")

    def test_09_aceptar_letras_y_simbolos_si_solo_numeros_es_falso(self):
        for value in ["AB-!01234", "ABCDEFGHI"]:
            with self.subTest(value=value):
                created = self.create(self.payload(documentoIdentidadId=self.text_id, numeroDocumento=value))
                self.assertEqual(value, created["numeroDocumento"])

    def test_10_rechazar_fecha_futura(self):
        tomorrow = datetime.date.today() + datetime.timedelta(days=2)
        self.assert_validation(self.payload(fechaNacimiento=tomorrow.isoformat()), "FechaNacimiento")

    def test_11_rechazar_campos_obligatorios_vacios(self):
        fields = ["nombres", "apellidos", "numeroDocumento", "fechaNacimiento", "sexo"]
        for field in fields:
            with self.subTest(field=field):
                self.assert_validation(self.payload(**{field: ""}))
        self.assert_validation(self.payload(documentoIdentidadId=0), "DocumentoIdentidadId")
        for field in ["nombres", "apellidos", "numeroDocumento"]:
            with self.subTest(field=field, spaces=True):
                self.assert_validation(self.payload(**{field: "   "}), field)
        for field in fields + ["documentoIdentidadId"]:
            with self.subTest(field=field, missing=True):
                data = self.payload()
                del data[field]
                self.assert_validation(data)

    def test_12_rechazar_tipo_inexistente(self):
        self.assert_validation(self.payload(documentoIdentidadId=2147483647), "DocumentoIdentidadId")

    def test_13_rechazar_tipo_inactivo(self):
        self.assert_validation(self.payload(documentoIdentidadId=self.inactive_id), "DocumentoIdentidadId")

    def test_14_listar_solo_documentos_activos(self):
        status, body, _ = request("GET", "/documentos-identidad")
        self.assertEqual(200, status)
        self.assertTrue(all(document["activo"] for document in body))
        ids = [document["id"] for document in body]
        self.assertIn(self.numeric_id, ids)
        self.assertIn(self.text_id, ids)
        self.assertNotIn(self.inactive_id, ids)

    def test_15_actualizar_con_documento_propio(self):
        data = self.payload()
        created = self.create(data)
        data["apellidos"] = "Apellido modificado"
        status, body, _ = request("PUT", f"/beneficiarios/{created['id']}", data)
        self.assertEqual(200, status, body)
        self.assertEqual(created["numeroDocumento"], body["numeroDocumento"])

    def test_16_rechazar_actualizacion_duplicada(self):
        first_data = self.payload()
        first = self.create(first_data)
        second_data = self.payload()
        second = self.create(second_data)
        status, body, _ = request("PUT", f"/beneficiarios/{second['id']}", first_data)
        self.assertEqual(409, status, body)
        _, unchanged, _ = request("GET", f"/beneficiarios/{second['id']}")
        self.assertEqual(second_data["numeroDocumento"], unchanged["numeroDocumento"])
        self.assertNotEqual(first["id"], second["id"])

    def test_17_id_inexistente_devuelve_404(self):
        for method in ["GET", "PUT", "DELETE"]:
            with self.subTest(method=method):
                status, body, _ = request(method, "/beneficiarios/2147483647", self.payload() if method == "PUT" else None)
                self.assertEqual(404, status, body)
                self.assertEqual(404, body["status"])

    def test_18_conservar_ceros_iniciales(self):
        number = "00123456"
        created = self.create(self.payload(numeroDocumento=number))
        status, body, _ = request("GET", f"/beneficiarios/{created['id']}")
        self.assertEqual(200, status)
        self.assertIsInstance(body["numeroDocumento"], str)
        self.assertEqual(number, body["numeroDocumento"])

    def test_19_unicidad_ante_ocho_peticiones_concurrentes(self):
        data = self.payload()
        with concurrent.futures.ThreadPoolExecutor(max_workers=8) as executor:
            results = list(executor.map(lambda _: request("POST", "/beneficiarios", data), range(8)))
        statuses = [result[0] for result in results]
        for status, body, _ in results:
            if status == 201:
                self.ids.append(body["id"])
        self.assertEqual(1, statuses.count(201), statuses)
        self.assertEqual(7, statuses.count(409), statuses)
        _, beneficiaries, _ = request("GET", "/beneficiarios")
        matches = [item for item in beneficiaries if item["documentoIdentidadId"] == self.numeric_id and item["numeroDocumento"] == data["numeroDocumento"]]
        self.assertEqual(1, len(matches))

    def test_20_rechazar_fechas_invalidas_y_fecha_con_hora(self):
        for value in ["2025-02-29", "2000-13-01", "no-es-fecha", "2000-01-01T00:00:00Z"]:
            with self.subTest(value=value):
                self.assert_validation(self.payload(fechaNacimiento=value))

    def test_21_rechazar_longitudes_maximas_excedidas(self):
        for field, value in [("nombres", "A" * 101), ("apellidos", "A" * 101), ("numeroDocumento", "1" * 21)]:
            with self.subTest(field=field):
                self.assert_validation(self.payload(**{field: value}), field)

    def test_22_rechazar_sexo_invalido(self):
        for value in ["X", "m", "f", "MF"]:
            with self.subTest(value=value):
                self.assert_validation(self.payload(sexo=value), "Sexo")

    def test_23_actualizar_tambien_valida_reglas(self):
        data = self.payload()
        created = self.create(data)
        data["numeroDocumento"] = "1234567A"
        status, body, _ = request("PUT", f"/beneficiarios/{created['id']}", data)
        self.assertEqual(400, status, body)

    def test_24_documento_numerico_no_acepta_digitos_unicode(self):
        self.assert_validation(self.payload(numeroDocumento="１２３４５６７８"), "NumeroDocumento")

    def test_25_peticiones_json_invalidas(self):
        self.assert_validation({})
        self.assert_validation(self.payload(documentoIdentidadId="tipo-no-numerico"))
        self.assert_validation(self.payload(fechaNacimiento=None))


if __name__ == "__main__":
    unittest.main(verbosity=2)
