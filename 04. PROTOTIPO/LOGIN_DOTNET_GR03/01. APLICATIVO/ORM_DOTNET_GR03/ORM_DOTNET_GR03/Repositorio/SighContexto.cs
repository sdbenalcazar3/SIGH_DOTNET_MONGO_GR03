using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
using System.Linq;
using System.Reflection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using ORM_DOTNET_GR03.Modelo;

namespace ORM_DOTNET_GR03.Repositorio
{
    /// <summary>
    /// Contexto de MongoDB sobre la base SIGH_GR3 usando MongoDB.Driver.
    /// Reemplaza a Entity Framework 6 manteniendo la misma interfaz para repositorios y servicios.
    /// La cadena de conexion "SighContexto" se define en Web.config (mongodb://localhost:27017/SIGH_GR3).
    /// </summary>
    public class SighContexto : IDisposable
    {
        private static readonly ConcurrentDictionary<string, MongoClient> Clientes = new ConcurrentDictionary<string, MongoClient>();
        private static readonly object BloqueoMapa = new object();
        private static bool MapasRegistrados;

        private readonly IMongoDatabase baseDatos;
        private readonly List<Action> operacionesPendientes = new List<Action>();
        private readonly Dictionary<string, Action> rastreados = new Dictionary<string, Action>();

        static SighContexto()
        {
            RegistrarMapas();
        }

        public SighContexto()
        {
            string cadena = ConfigurationManager.ConnectionStrings["SighContexto"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cadena))
            {
                cadena = "mongodb://localhost:27017/SIGH_GR3";
            }
            var url = new MongoUrl(cadena);
            string nombreBase = string.IsNullOrWhiteSpace(url.DatabaseName) ? "SIGH_GR3" : url.DatabaseName;
            var cliente = Clientes.GetOrAdd(cadena, c => new MongoClient(c));
            baseDatos = cliente.GetDatabase(nombreBase);
        }

        public IMongoDatabase BaseDatos => baseDatos;

        public IMongoCollection<T> Coleccion<T>() where T : class
        {
            return baseDatos.GetCollection<T>(NombreColeccion(typeof(T)));
        }

        public IMongoCollection<Genero> Generos => Coleccion<Genero>();
        public IMongoCollection<EstadoCivil> EstadosCiviles => Coleccion<EstadoCivil>();
        public IMongoCollection<Departamento> Departamentos => Coleccion<Departamento>();
        public IMongoCollection<Cargo> Cargos => Coleccion<Cargo>();
        public IMongoCollection<Estado> Estados => Coleccion<Estado>();
        public IMongoCollection<Sistema> Sistemas => Coleccion<Sistema>();
        public IMongoCollection<Persona> Personas => Coleccion<Persona>();
        public IMongoCollection<Usuario> Usuarios => Coleccion<Usuario>();
        public IMongoCollection<Perfil> Perfiles => Coleccion<Perfil>();
        public IMongoCollection<Opcion> Opciones => Coleccion<Opcion>();
        public IMongoCollection<UsuPer> UsuPers => Coleccion<UsuPer>();
        public IMongoCollection<OpcPer> OpcPers => Coleccion<OpcPer>();
        public IMongoCollection<TokenRecuperacion> TokensRecuperacion => Coleccion<TokenRecuperacion>();

        public static string NombreColeccion(Type tipo)
        {
            var tabla = tipo.GetCustomAttribute<TableAttribute>();
            return tabla != null && !string.IsNullOrWhiteSpace(tabla.Name) ? tabla.Name : tipo.Name;
        }

        public static PropertyInfo PropiedadClave(Type tipo)
        {
            return tipo.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null);
        }

        public static object ObtenerId<T>(T entidad) where T : class
        {
            var prop = PropiedadClave(typeof(T));
            return prop == null ? null : prop.GetValue(entidad);
        }

        public void Rastrear<T>(T entidad) where T : class
        {
            if (entidad == null) return;
            object id = ObtenerId(entidad);
            if (id == null) return;
            string clave = typeof(T).FullName + ":" + id;
            rastreados[clave] = () =>
            {
                var filtro = Builders<T>.Filter.Eq("_id", BsonValue.Create(id));
                Coleccion<T>().ReplaceOne(filtro, entidad, new ReplaceOptions { IsUpsert = true });
            };
        }

        public void RegistrarInsercion<T>(T entidad) where T : class
        {
            if (entidad is TokenRecuperacion token && token.Codigo == 0)
            {
                var ultimo = TokensRecuperacion.Find(FilterDefinition<TokenRecuperacion>.Empty)
                    .SortByDescending(t => t.Codigo).Limit(1).FirstOrDefault();
                token.Codigo = ultimo == null ? 1 : ultimo.Codigo + 1;
            }
            operacionesPendientes.Add(() => Coleccion<T>().InsertOne(entidad));
        }

        public void RegistrarActualizacion<T>(T entidad) where T : class
        {
            object id = ObtenerId(entidad);
            string clave = typeof(T).FullName + ":" + id;
            rastreados.Remove(clave);
            operacionesPendientes.Add(() =>
            {
                var filtro = Builders<T>.Filter.Eq("_id", BsonValue.Create(id));
                Coleccion<T>().ReplaceOne(filtro, entidad, new ReplaceOptions { IsUpsert = true });
            });
        }

        public void RegistrarEliminacion<T>(T entidad) where T : class
        {
            object id = ObtenerId(entidad);
            string clave = typeof(T).FullName + ":" + id;
            rastreados.Remove(clave);
            operacionesPendientes.Add(() =>
            {
                var filtro = Builders<T>.Filter.Eq("_id", BsonValue.Create(id));
                Coleccion<T>().DeleteOne(filtro);
            });
        }

        public int SaveChanges()
        {
            int total = 0;
            foreach (var accion in operacionesPendientes)
            {
                accion();
                total++;
            }
            operacionesPendientes.Clear();

            foreach (var accion in rastreados.Values.ToList())
            {
                accion();
                total++;
            }
            rastreados.Clear();
            return total;
        }

        public void Dispose()
        {
            operacionesPendientes.Clear();
            rastreados.Clear();
        }

        private static void RegistrarMapas()
        {
            if (MapasRegistrados) return;
            lock (BloqueoMapa)
            {
                if (MapasRegistrados) return;
                Type[] modelos =
                {
                    typeof(Genero), typeof(EstadoCivil), typeof(Departamento), typeof(Cargo),
                    typeof(Estado), typeof(Sistema), typeof(Persona), typeof(Usuario),
                    typeof(Perfil), typeof(Opcion), typeof(UsuPer), typeof(OpcPer),
                    typeof(TokenRecuperacion)
                };
                foreach (Type tipo in modelos)
                {
                    if (BsonClassMap.IsClassMapRegistered(tipo)) continue;
                    var mapa = new BsonClassMap(tipo);
                    mapa.SetIgnoreExtraElements(true);
                    foreach (PropertyInfo prop in tipo.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                    {
                        if (prop.GetCustomAttribute<ForeignKeyAttribute>() != null ||
                            prop.GetCustomAttribute<InversePropertyAttribute>() != null)
                        {
                            continue;
                        }
                        var col = prop.GetCustomAttribute<ColumnAttribute>();
                        var key = prop.GetCustomAttribute<KeyAttribute>();
                        if (key != null)
                        {
                            mapa.MapIdMember(prop);
                        }
                        else if (col != null)
                        {
                            mapa.MapMember(prop).SetElementName(col.Name);
                        }
                    }
                    BsonClassMap.RegisterClassMap(mapa);
                }
                MapasRegistrados = true;
            }
        }
    }
}
