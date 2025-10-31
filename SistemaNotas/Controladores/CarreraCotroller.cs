

using SistemaNotas.Modelos;
using System;
using System.Collections.Generic;

namespace SistemaNotas.Controladores
{
    public class CarreraCotroller
    {
        private List<Carrera> carreras = new List<Carrera>();
        public Boolean Agregar(string nombre, string codigo)
        {
            try
            {
                Carrera carrera = new Carrera(nombre, codigo);
                carreras.Add(carrera);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// Obtiene todos los registros de carreras
        /// </summary>
        /// <returns></returns>
        public List<Carrera> GetCarreras()
        {
            return carreras;
        }
        /// <summary>
        /// Buscar un elemento y muestra todos los registros que coincidan
        /// </summary>
        /// <param name="dato"></param>
        /// <returns></returns>
        public List<Carrera> GetCarreras (string dato)
        {
            List<Carrera> lista = new List<Carrera>();

            return carreras.FindAll(c => c.Nombre.Contains(dato));
           
        }

        public Carrera GetCarrera(string codigo, string nombre)
        {
            Carrera carrera = carreras.Find(c => c.Codigo == codigo);
            return carrera;
        }

        public Boolean Eliminar(string codigo, string nombre)
        {
            Carrera carrera = GetCarrera(codigo, nombre);
            if (carrera == null)
            {
                return true;
            }
            carreras.Remove(carrera);
            return true;
        }
        
        
    }       

}
