using System.Collections.Generic;
using System.Linq;
using MongoDB.Bson;
using MongoDB.Driver;

namespace ORM_DOTNET_GR03.Repositorio
{
    /// <summary>
    /// Repositorio generico sobre una coleccion de MongoDB (MongoDB.Driver).
    /// Mantiene las mismas operaciones de listar, buscar por clave, agregar, actualizar, eliminar y guardar.
    /// </summary>
    public class Repositorio<T> where T : class
    {
        protected readonly SighContexto Contexto;
        protected readonly IMongoCollection<T> Coleccion;

        public Repositorio(SighContexto contexto)
        {
            Contexto = contexto;
            Coleccion = contexto.Coleccion<T>();
        }

        public virtual List<T> ListarTodos()
        {
            return Coleccion.Find(FilterDefinition<T>.Empty).ToList();
        }

        public virtual T BuscarPorId(object id)
        {
            if (id == null) return null;
            var filtro = Builders<T>.Filter.Eq("_id", BsonValue.Create(id));
            T entidad = Coleccion.Find(filtro).FirstOrDefault();
            if (entidad != null)
            {
                Contexto.Rastrear(entidad);
            }
            return entidad;
        }

        public bool Existe(object id)
        {
            if (id == null) return false;
            var filtro = Builders<T>.Filter.Eq("_id", BsonValue.Create(id));
            return Coleccion.Find(filtro).Limit(1).Any();
        }

        public IQueryable<T> Consultar()
        {
            return Coleccion.AsQueryable();
        }

        public void Agregar(T entidad)
        {
            Contexto.RegistrarInsercion(entidad);
        }

        public void Actualizar(T existente, T nuevosValores)
        {
            Contexto.RegistrarActualizacion(nuevosValores);
        }

        public void Eliminar(T entidad)
        {
            Contexto.RegistrarEliminacion(entidad);
        }

        public int GuardarCambios()
        {
            return Contexto.SaveChanges();
        }
    }
}
