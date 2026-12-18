using System;
using System.Collections.Generic;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Servicio
{
    /// <summary>
    /// Operaciones generales de un CRUD sobre una entidad con clave de texto: listar, buscar, guardar y eliminar.
    /// Los servicios concretos heredan de esta clase y agregan sus reglas de negocio.
    /// </summary>
    public abstract class CrudServicio<T> where T : class
    {
        private readonly Repositorio<T> repositorio;
        private readonly Func<T, string> id;

        protected CrudServicio(Repositorio<T> repositorio, Func<T, string> id)
        {
            this.repositorio = repositorio;
            this.id = id;
        }

        public virtual List<T> Listar()
        {
            return repositorio.ListarTodos();
        }

        /// <summary>Devuelve la entidad o lanza 404 si no existe.</summary>
        public virtual T Buscar(string codigo)
        {
            T entidad = string.IsNullOrWhiteSpace(codigo) ? null : repositorio.BuscarPorId(codigo);
            if (entidad == null)
            {
                throw new ExcepcionEstado(404, "Registro no encontrado");
            }
            return entidad;
        }

        /// <summary>Inserta la entidad si su clave no existe; en caso contrario actualiza sus valores.</summary>
        public virtual T Guardar(T entidad)
        {
            T existente = repositorio.BuscarPorId(id(entidad));
            if (existente == null)
            {
                repositorio.Agregar(entidad);
            }
            else
            {
                repositorio.Actualizar(existente, entidad);
            }
            repositorio.GuardarCambios();
            return existente ?? entidad;
        }

        public virtual void Eliminar(string codigo)
        {
            T entidad = Buscar(codigo);
            repositorio.Eliminar(entidad);
            repositorio.GuardarCambios();
        }
    }
}
