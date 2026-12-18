// =====================================================================
// SIGH_GR3 - Base de datos del Sistema de Gestion Hospitalaria (GR03)
// Version MongoDB para ORM_DOTNET_GR03 (ASP.NET MVC 5 + MongoDB.Driver).
// Crea las colecciones, indices y datos iniciales de prueba de forma idempotente.
// Ejecutar en mongosh:
//   mongosh "mongodb://localhost:27017/SIGH_GR3" SIGH_GR3_MongoDB.js
// Usuarios de prueba (clave Sigh2026):
//   demo.sigh  -> perfil ADM, con la opcion DEP (departamentos)
//   luis.mora  -> perfil ENF, sin la opcion DEP
// =====================================================================

db = db.getSiblingDB("SIGH_GR3");

function upsert(col, docs) {
  docs.forEach(function (doc) {
    db.getCollection(col).updateOne(
      { _id: doc._id },
      { $setOnInsert: doc },
      { upsert: true }
    );
  });
}

// 1. Catalogos
upsert("SEEST_ESTADO", [
  { _id: "A", SEEST_CODIGO: "A", SEEST_NOMBRE: "Activo", SEEST_ACTIVO: true },
  { _id: "I", SEEST_CODIGO: "I", SEEST_NOMBRE: "Inactivo", SEEST_ACTIVO: true }
]);

upsert("SESIS_SISTEM", [
  { _id: "SG", SESIS_CODIGO: "SG", SESIS_NOMBRE: "Sistema de Gestion Hospitalaria", SESIS_ACTIVO: true }
]);

upsert("PEGEN_GENERO", [
  { _id: "F", PEGEN_CODIGO: "F", PEGEN_NOMBRE: "Femenino", PEGEN_ACTIVO: true },
  { _id: "M", PEGEN_CODIGO: "M", PEGEN_NOMBRE: "Masculino", PEGEN_ACTIVO: true }
]);

upsert("PEEST_ESTADO", [
  { _id: "S", PEEST_CODIGO: "S", PEEST_NOMBRE: "Soltero", PEEST_ACTIVO: true },
  { _id: "C", PEEST_CODIGO: "C", PEEST_NOMBRE: "Casado", PEEST_ACTIVO: true },
  { _id: "D", PEEST_CODIGO: "D", PEEST_NOMBRE: "Divorciado", PEEST_ACTIVO: true },
  { _id: "V", PEEST_CODIGO: "V", PEEST_NOMBRE: "Viudo", PEEST_ACTIVO: true }
]);

upsert("PEDEP_DEPART", [
  { _id: "D01", PEDEP_CODIGO: "D01", PEDEP_NOMBRE: "Administracion", PEDEP_ACTIVO: true },
  { _id: "D02", PEDEP_CODIGO: "D02", PEDEP_NOMBRE: "Emergencia", PEDEP_ACTIVO: true },
  { _id: "D03", PEDEP_CODIGO: "D03", PEDEP_NOMBRE: "Consulta Externa", PEDEP_ACTIVO: true }
]);

upsert("PECAR_CARGO", [
  { _id: "C01", PECAR_CODIGO: "C01", PECAR_NOMBRE: "Analista de sistemas", PECAR_ACTIVO: true },
  { _id: "C02", PECAR_CODIGO: "C02", PECAR_NOMBRE: "Enfermera", PECAR_ACTIVO: true },
  { _id: "C03", PECAR_CODIGO: "C03", PECAR_NOMBRE: "Medico general", PECAR_ACTIVO: true }
]);

// 2. Personal
upsert("PEPER_PERSON", [
  {
    _id: "P00001",
    PEPER_CODIGO: "P00001",
    PEPER_CODEXT: "EXT0000001",
    PEPER_NOMBRE: "Ana",
    PEPER_APELLI: "Ejemplo",
    PEPER_FUNCIO: "Administradora del sistema",
    PEPER_HABILI: null,
    PEPER_ACTIVO: true,
    PEPER_TIPDOC: "CEDULA",
    PEPER_NUMDOC: "1700000001",
    PEPER_FECNAC: new Date("1995-04-12T00:00:00Z"),
    PEPER_TELEFO: "0990000001",
    PEPER_CORREO: "ana.ejemplo@sigh.local",
    PEGEN_CODIGO: "F",
    PEEST_CODIGO: "S",
    PEDEP_CODIGO: "D01",
    PECAR_CODIGO: "C01"
  },
  {
    _id: "P00002",
    PEPER_CODIGO: "P00002",
    PEPER_CODEXT: "EXT0000002",
    PEPER_NOMBRE: "Luis",
    PEPER_APELLI: "Mora",
    PEPER_FUNCIO: "Enfermero de turno",
    PEPER_HABILI: null,
    PEPER_ACTIVO: true,
    PEPER_TIPDOC: "CEDULA",
    PEPER_NUMDOC: "1700000002",
    PEPER_FECNAC: new Date("1992-09-30T00:00:00Z"),
    PEPER_TELEFO: "0990000002",
    PEPER_CORREO: "luis.mora@sigh.local",
    PEGEN_CODIGO: "M",
    PEEST_CODIGO: "C",
    PEDEP_CODIGO: "D02",
    PECAR_CODIGO: "C02"
  }
]);

// 3. Seguridad (Hash SHA-256 de "Sigh2026")
var ahora = new Date();
var ayer = new Date(ahora.getTime() - 24 * 60 * 60 * 1000);

upsert("SEUSU_USUARI", [
  {
    _id: "U00001",
    SEUSU_CODIGO: "U00001",
    SEUSU_USUARI: "demo.sigh",
    SEUSU_HASHCL: "c4670d723a6334e6c55813cd5c87efcf5514c7913449105048877cb6f1938138",
    SEUSU_INTFAL: 0,
    SEUSU_BLOHAS: null,
    SEUSU_FECCRE: ahora,
    SEUSU_FECMOD: null,
    SEUSU_PIEFIR: "Ana Ejemplo - Administracion",
    PEPER_CODIGO: "P00001",
    SEEST_CODIGO: "A"
  },
  {
    _id: "U00002",
    SEUSU_CODIGO: "U00002",
    SEUSU_USUARI: "luis.mora",
    SEUSU_HASHCL: "c4670d723a6334e6c55813cd5c87efcf5514c7913449105048877cb6f1938138",
    SEUSU_INTFAL: 0,
    SEUSU_BLOHAS: null,
    SEUSU_FECCRE: ahora,
    SEUSU_FECMOD: null,
    SEUSU_PIEFIR: "Luis Mora - Emergencia",
    PEPER_CODIGO: "P00002",
    SEEST_CODIGO: "A"
  }
]);

upsert("SEPER_PERFIL", [
  { _id: "ADM", SEPER_CODIGO: "ADM", SEPER_NOMBRE: "Administrador", SEPER_ACTIVO: true, SEPER_DESCRI: "Administracion del SIGH", SEPER_OBSERV: null, SEEST_CODIGO: "A" },
  { _id: "ENF", SEPER_CODIGO: "ENF", SEPER_NOMBRE: "Enfermeria", SEPER_ACTIVO: true, SEPER_DESCRI: "Personal de enfermeria", SEPER_OBSERV: null, SEEST_CODIGO: "A" }
]);

upsert("SEOPC_OPCION", [
  { _id: "USU", SEOPC_CODIGO: "USU", SEOPC_NOMBRE: "Usuarios", SEOPC_MODULO: "Seguridad", SEOPC_OPERAC: "Consulta", SEOPC_DESCRI: "Consulta de usuarios del sistema", SEOPC_ACTIVO: true, SESIS_CODIGO: "SG", SEEST_CODIGO: "A" },
  { _id: "AGE", SEOPC_CODIGO: "AGE", SEOPC_NOMBRE: "Agenda de turnos", SEOPC_MODULO: "Atencion", SEOPC_OPERAC: "Consulta", SEOPC_DESCRI: "Consulta de la agenda de turnos", SEOPC_ACTIVO: true, SESIS_CODIGO: "SG", SEEST_CODIGO: "A" },
  { _id: "DEP", SEOPC_CODIGO: "DEP", SEOPC_NOMBRE: "Departamentos", SEOPC_MODULO: "Personal", SEOPC_OPERAC: "Mantenimiento", SEOPC_DESCRI: "Consulta, registro, edicion y eliminacion de departamentos", SEOPC_ACTIVO: true, SESIS_CODIGO: "SG", SEEST_CODIGO: "A" }
]);

upsert("SEUXP_USUPER", [
  { _id: "UP0001", SEUXP_CODIGO: "UP0001", SEUXP_DESDE: ayer, SEUXP_HASTA: null, SEUXP_AMBITO: "Asignacion inicial", SEUXP_VIGENT: true, SEUSU_CODIGO: "U00001", SEPER_CODIGO: "ADM", SEUSU_CODIGO_ASIGNA: "U00001" },
  { _id: "UP0002", SEUXP_CODIGO: "UP0002", SEUXP_DESDE: ayer, SEUXP_HASTA: null, SEUXP_AMBITO: "Turno de emergencia", SEUXP_VIGENT: true, SEUSU_CODIGO: "U00002", SEPER_CODIGO: "ENF", SEUSU_CODIGO_ASIGNA: "U00001" }
]);

upsert("SEOXP_OPCPER", [
  { _id: "OP0001", SEOXP_CODIGO: "OP0001", SEOXP_AMBITO: "Consulta de usuarios", SEOXP_VIGENT: true, SEOXP_DESDE: ayer, SEOXP_HASTA: null, SEPER_CODIGO: "ADM", SEOPC_CODIGO: "USU", SEUSU_CODIGO: "U00001" },
  { _id: "OP0002", SEOXP_CODIGO: "OP0002", SEOXP_AMBITO: "Consulta de agenda", SEOXP_VIGENT: true, SEOXP_DESDE: ayer, SEOXP_HASTA: null, SEPER_CODIGO: "ENF", SEOPC_CODIGO: "AGE", SEUSU_CODIGO: "U00001" },
  { _id: "OPL001", SEOXP_CODIGO: "OPL001", SEOXP_AMBITO: "Mantenimiento de departamentos desde el login", SEOXP_VIGENT: true, SEOXP_DESDE: ayer, SEOXP_HASTA: null, SEPER_CODIGO: "ADM", SEOPC_CODIGO: "DEP", SEUSU_CODIGO: "U00001" }
]);

// 4. Coleccion de tokens de recuperacion de clave
db.createCollection("SETOK_RECUPE");

// 5. Indices unicos y de consulta
db.SEUSU_USUARI.createIndex({ SEUSU_USUARI: 1 }, { unique: true, name: "AK_SEUSU_1" });
db.SEUSU_USUARI.createIndex({ PEPER_CODIGO: 1 }, { unique: true, name: "AK_SEUSU_2" });
db.SEPER_PERFIL.createIndex({ SEPER_NOMBRE: 1 }, { unique: true, name: "AK_SEPER_1" });
db.SETOK_RECUPE.createIndex({ SETOK_TOKEN: 1 }, { unique: true, name: "AK_SETOK_TOKEN" });
db.SETOK_RECUPE.createIndex({ SEUSU_CODIGO: 1 }, { name: "IX_SETOK_SEUSU" });

print("Base de datos SIGH_GR3 en MongoDB inicializada correctamente.");
