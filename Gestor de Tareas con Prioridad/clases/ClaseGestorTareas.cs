using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Gestor_de_Tareas_con_Prioridad.ClaseTarea;

namespace Gestor_de_Tareas_con_Prioridad.clases
{
    internal class ClaseGestorTareas
    {
        public class GestorTareas
        {
            public List<Tarea> Tareas {get; set;} = new List<Tarea>();

            public void AgregarTarea(Tarea tarea)
            {
                Tareas.Add(tarea);
            }

            public void MarcarCompletada(int indice)
            {
                if (indice >= 0 && indice < Tareas.Count)
                    Tareas[indice].Completada = true;
            }

            public void ReasignarResponsable(int indice, string nuevoResponsable)
            {
                if (indice >= 0 && indice < Tareas.Count)
                    Tareas[indice].Responsable = nuevoResponsable;
            }

            public List<Tarea> FiltrarPorPrioridad(Prioridad prioridad)
            {
                return Tareas.Where(t => t.Prioridad == prioridad).ToList();
            }

            public List<Tarea> FiltrarPorResponsable(string responsable)
            {
                return Tareas.Where(t => t.Responsable.Equals(responsable, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            public List<Tarea> ReportePendientesPorPrioridad()
            {
                return Tareas
                    .Where(t => !t.Completada)
                    .OrderBy(t => (int)t.Prioridad)
                    .ThenBy(t => t.FechaVencimiento)
                    .ToList();
            }
        }
    }
}
