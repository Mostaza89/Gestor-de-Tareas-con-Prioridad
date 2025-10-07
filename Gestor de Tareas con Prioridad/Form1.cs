using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Gestor_de_Tareas_con_Prioridad.clases.ClaseGestorTareas;
using static Gestor_de_Tareas_con_Prioridad.ClaseTarea;

namespace Gestor_de_Tareas_con_Prioridad
{
    public partial class Form1 : Form
    {
        private GestorTareas gestor = new GestorTareas();
        public Form1()
        {
            InitializeComponent();
            if (dataGridView1prioridadresponsable.Columns.Count == 0)
            {
                dataGridView1prioridadresponsable.Columns.Add("Titulo", "Título");
                dataGridView1prioridadresponsable.Columns.Add("Descripcion", "Descripción");
                dataGridView1prioridadresponsable.Columns.Add("Prioridad", "Prioridad");
                dataGridView1prioridadresponsable.Columns.Add("FechaVencimiento", "Fecha Vencimiento");
                dataGridView1prioridadresponsable.Columns.Add("Responsable", "Responsable");
                dataGridView1prioridadresponsable.Columns.Add("Estado", "Estado");
            }
            comboBoxprioridad.Items.AddRange(new string[] { "Alta", "Media", "Baja" });
            comboBoxprioridad.SelectedIndex = 0;

            comboBox2.Items.AddRange(new string[] { "Alta", "Media", "Baja" });
            comboBox2.SelectedIndex = 0;
        }

        private void ActualizarGrid()
        {
            dataGridView1prioridadresponsable.Rows.Clear();
            foreach (var t in gestor.Tareas)
            {
                dataGridView1prioridadresponsable.Rows.Add(
                    t.Titulo, t.Descripcion, t.Prioridad.ToString(), t.FechaVencimiento.ToShortDateString(),
                    t.Responsable, t.Completada ? "Completada" : "Pendiente"
                );
            }
            comboBox3.Items.Clear();
            foreach (var resp in gestor.Tareas.Select(t => t.Responsable).Distinct())
                comboBox3.Items.Add(resp);
        }

        private void MostrarLista(List<Tarea> lista)
        {
            dataGridView1prioridadresponsable.Rows.Clear();
            foreach (var t in lista)
            {
                dataGridView1prioridadresponsable.Rows.Add(
                    t.Titulo, t.Descripcion, t.Prioridad.ToString(), t.FechaVencimiento.ToShortDateString(),
                    t.Responsable, t.Completada ? "Completada" : "Pendiente"
                );
            }
        }

        private void LimpiarFormulario()
        {
            textBoxtitulo.Text = "";
            textBoxdescripcion.Text = "";
            comboBoxprioridad.SelectedIndex = 0;
            dateTimePickerfechavencimiento.Value = DateTime.Now;
            textBoxresponsable.Text = "";
        }

        private void textBoxtitulo_TextChanged(object sender, EventArgs e) { }
        private void textBoxdescripcion_TextChanged(object sender, EventArgs e) { }
        private void comboBoxprioridad_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dateTimePickerfechavencimiento_ValueChanged(object sender, EventArgs e) { }
        private void textBoxresponsable_TextChanged(object sender, EventArgs e) { }

        private void buttonagregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxtitulo.Text) || string.IsNullOrWhiteSpace(textBoxresponsable.Text))
            {
                MessageBox.Show("Título y Responsable son obligatorios.");
                return;
            }

            var nuevaTarea = new Tarea(
                textBoxtitulo.Text,
                textBoxdescripcion.Text,
                (Prioridad)(comboBoxprioridad.SelectedIndex + 1), 
                dateTimePickerfechavencimiento.Value,
                textBoxresponsable.Text
            );

            gestor.AgregarTarea(nuevaTarea);
            ActualizarGrid();
            LimpiarFormulario();
        }

        private void buttoncompleta_Click(object sender, EventArgs e)
        {
            if (dataGridView1prioridadresponsable.CurrentRow == null) return;
            int idx = dataGridView1prioridadresponsable.CurrentRow.Index;
            gestor.MarcarCompletada(idx);
            ActualizarGrid();
        }

        private void buttonreasignar_Click(object sender, EventArgs e)
        {
            if (dataGridView1prioridadresponsable.CurrentRow == null) return;
            int idx = dataGridView1prioridadresponsable.CurrentRow.Index;
            using (var inputForm = new Form())
            {
                inputForm.Text = "Reasignar Responsable";
                var label = new Label() { Left = 10, Top = 20, Text = "Nuevo responsable:" };
                var textBox = new TextBox() { Left = 130, Top = 18, Width = 200 };
                var buttonOk = new Button() { Text = "OK", Left = 130, Width = 80, Top = 50, DialogResult = DialogResult.OK };
                inputForm.Controls.Add(label);
                inputForm.Controls.Add(textBox);
                inputForm.Controls.Add(buttonOk);
                inputForm.AcceptButton = buttonOk;
                inputForm.StartPosition = FormStartPosition.CenterParent;
                inputForm.ClientSize = new Size(350, 90);

                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    string nuevoResp = textBox.Text;
                    if (!string.IsNullOrWhiteSpace(nuevoResp))
                    {
                        gestor.ReasignarResponsable(idx, nuevoResp);
                        ActualizarGrid();
                    }
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) 
        {

        }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e) 
        {

        }

        private void buttonfiltrar_Click(object sender, EventArgs e)
        {
            var prioridad = (Prioridad)(comboBox2.SelectedIndex + 1); // ajustado por el valor explícito del enum
            MostrarLista(gestor.FiltrarPorPrioridad(prioridad));
        }

        private void buttonfiltrar2_Click(object sender, EventArgs e)
        {
            string responsable = comboBox3.Text;
            if (!string.IsNullOrWhiteSpace(responsable))
                MostrarLista(gestor.FiltrarPorResponsable(responsable));
        }

        private void buttonreportar_Click(object sender, EventArgs e)
        {
            var reporte = gestor.ReportePendientesPorPrioridad();
            if (reporte.Count == 0)
            {
                MessageBox.Show("No hay tareas pendientes para reportar.", "Reporte");
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("REPORTE DE TAREAS PENDIENTES POR PRIORIDAD");
                sb.AppendLine("---------------------------------------------");
                foreach (var t in reporte)
                {
                    sb.AppendLine($"Título: {t.Titulo}");
                    sb.AppendLine($"Descripción: {t.Descripcion}");
                    sb.AppendLine($"Prioridad: {t.Prioridad}");
                    sb.AppendLine($"Fecha Vencimiento: {t.FechaVencimiento.ToShortDateString()}");
                    sb.AppendLine($"Responsable: {t.Responsable}");
                    sb.AppendLine("---------------------------------------------");
                }
                MessageBox.Show(sb.ToString(), "Reporte de pendientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label2_Click(object sender, EventArgs e) 
        {
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonQuitar_Click(object sender, EventArgs e)
        {
            if (dataGridView1prioridadresponsable.CurrentRow == null) return;
            int idx = dataGridView1prioridadresponsable.CurrentRow.Index;
            if (idx >= 0 && idx < gestor.Tareas.Count)
            {
                gestor.Tareas.RemoveAt(idx);
                ActualizarGrid();
            }
        }
    }
}
