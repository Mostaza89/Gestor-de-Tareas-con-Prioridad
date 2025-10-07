using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Tareas_con_Prioridad
{
    internal class ClaseTarea
    {
        public enum Prioridad { Alta=1, Media=2, Baja=3 }

        public class Tarea
        {
            public string Titulo {get; set;}
            public string Descripcion {get; set;}
            public Prioridad Prioridad {get; set;}
            public DateTime FechaVencimiento {get; set;}
            public string Responsable {get; set;}
            public bool Completada {get; set;}

            public Tarea(string titulo, string descripcion, Prioridad prioridad, DateTime fechaVencimiento, string responsable)
            {
                Titulo = titulo;
                Descripcion = descripcion;
                Prioridad = prioridad;
                FechaVencimiento = fechaVencimiento;
                Responsable = responsable;
                Completada = false;
            }
        }
    }
}
