namespace Gestor_de_Tareas_con_Prioridad
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxtitulo = new System.Windows.Forms.TextBox();
            this.comboBoxprioridad = new System.Windows.Forms.ComboBox();
            this.dateTimePickerfechavencimiento = new System.Windows.Forms.DateTimePicker();
            this.buttonagregar = new System.Windows.Forms.Button();
            this.dataGridView1prioridadresponsable = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxdescripcion = new System.Windows.Forms.TextBox();
            this.textBoxresponsable = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.buttoncompleta = new System.Windows.Forms.Button();
            this.buttonreasignar = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.buttonfiltrar = new System.Windows.Forms.Button();
            this.buttonfiltrar2 = new System.Windows.Forms.Button();
            this.buttonreportar = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonQuitar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1prioridadresponsable)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxtitulo
            // 
            this.textBoxtitulo.Location = new System.Drawing.Point(61, 20);
            this.textBoxtitulo.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxtitulo.Name = "textBoxtitulo";
            this.textBoxtitulo.Size = new System.Drawing.Size(132, 22);
            this.textBoxtitulo.TabIndex = 0;
            this.textBoxtitulo.TextChanged += new System.EventHandler(this.textBoxtitulo_TextChanged);
            // 
            // comboBoxprioridad
            // 
            this.comboBoxprioridad.FormattingEnabled = true;
            this.comboBoxprioridad.Location = new System.Drawing.Point(79, 50);
            this.comboBoxprioridad.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxprioridad.Name = "comboBoxprioridad";
            this.comboBoxprioridad.Size = new System.Drawing.Size(160, 24);
            this.comboBoxprioridad.TabIndex = 1;
            this.comboBoxprioridad.SelectedIndexChanged += new System.EventHandler(this.comboBoxprioridad_SelectedIndexChanged);
            // 
            // dateTimePickerfechavencimiento
            // 
            this.dateTimePickerfechavencimiento.Location = new System.Drawing.Point(98, 88);
            this.dateTimePickerfechavencimiento.Margin = new System.Windows.Forms.Padding(4);
            this.dateTimePickerfechavencimiento.Name = "dateTimePickerfechavencimiento";
            this.dateTimePickerfechavencimiento.Size = new System.Drawing.Size(265, 22);
            this.dateTimePickerfechavencimiento.TabIndex = 2;
            this.dateTimePickerfechavencimiento.ValueChanged += new System.EventHandler(this.dateTimePickerfechavencimiento_ValueChanged);
            // 
            // buttonagregar
            // 
            this.buttonagregar.Location = new System.Drawing.Point(118, 131);
            this.buttonagregar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonagregar.Name = "buttonagregar";
            this.buttonagregar.Size = new System.Drawing.Size(100, 28);
            this.buttonagregar.TabIndex = 3;
            this.buttonagregar.Text = "Agregar";
            this.buttonagregar.UseVisualStyleBackColor = true;
            this.buttonagregar.Click += new System.EventHandler(this.buttonagregar_Click);
            // 
            // dataGridView1prioridadresponsable
            // 
            this.dataGridView1prioridadresponsable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1prioridadresponsable.Location = new System.Drawing.Point(535, 15);
            this.dataGridView1prioridadresponsable.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1prioridadresponsable.Name = "dataGridView1prioridadresponsable";
            this.dataGridView1prioridadresponsable.RowHeadersWidth = 51;
            this.dataGridView1prioridadresponsable.Size = new System.Drawing.Size(515, 526);
            this.dataGridView1prioridadresponsable.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 23);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Titulo: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(226, 23);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Descripcion: ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 56);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Prioridad:";
            // 
            // textBoxdescripcion
            // 
            this.textBoxdescripcion.Location = new System.Drawing.Point(319, 17);
            this.textBoxdescripcion.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxdescripcion.Name = "textBoxdescripcion";
            this.textBoxdescripcion.Size = new System.Drawing.Size(132, 22);
            this.textBoxdescripcion.TabIndex = 8;
            this.textBoxdescripcion.TextChanged += new System.EventHandler(this.textBoxdescripcion_TextChanged);
            // 
            // textBoxresponsable
            // 
            this.textBoxresponsable.Location = new System.Drawing.Point(352, 52);
            this.textBoxresponsable.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxresponsable.Name = "textBoxresponsable";
            this.textBoxresponsable.Size = new System.Drawing.Size(132, 22);
            this.textBoxresponsable.TabIndex = 9;
            this.textBoxresponsable.TextChanged += new System.EventHandler(this.textBoxresponsable_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 93);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Vencimiento: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(259, 56);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 16);
            this.label5.TabIndex = 11;
            this.label5.Text = "Responsable:";
            // 
            // buttoncompleta
            // 
            this.buttoncompleta.Location = new System.Drawing.Point(412, 175);
            this.buttoncompleta.Margin = new System.Windows.Forms.Padding(4);
            this.buttoncompleta.Name = "buttoncompleta";
            this.buttoncompleta.Size = new System.Drawing.Size(100, 28);
            this.buttoncompleta.TabIndex = 12;
            this.buttoncompleta.Text = "Completada";
            this.buttoncompleta.UseVisualStyleBackColor = true;
            this.buttoncompleta.Click += new System.EventHandler(this.buttoncompleta_Click);
            // 
            // buttonreasignar
            // 
            this.buttonreasignar.Location = new System.Drawing.Point(412, 306);
            this.buttonreasignar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonreasignar.Name = "buttonreasignar";
            this.buttonreasignar.Size = new System.Drawing.Size(100, 28);
            this.buttonreasignar.TabIndex = 13;
            this.buttonreasignar.Text = "Reasignar";
            this.buttonreasignar.UseVisualStyleBackColor = true;
            this.buttonreasignar.Click += new System.EventHandler(this.buttonreasignar_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 234);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 16);
            this.label6.TabIndex = 14;
            this.label6.Text = "Filtrar prioridad";
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(118, 226);
            this.comboBox2.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(160, 24);
            this.comboBox2.TabIndex = 15;
            this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 281);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "Filtrar responsable";
            // 
            // comboBox3
            // 
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Location = new System.Drawing.Point(140, 273);
            this.comboBox3.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(160, 24);
            this.comboBox3.TabIndex = 17;
            this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
            // 
            // buttonfiltrar
            // 
            this.buttonfiltrar.Location = new System.Drawing.Point(296, 223);
            this.buttonfiltrar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonfiltrar.Name = "buttonfiltrar";
            this.buttonfiltrar.Size = new System.Drawing.Size(100, 28);
            this.buttonfiltrar.TabIndex = 18;
            this.buttonfiltrar.Text = "Filtrar";
            this.buttonfiltrar.UseVisualStyleBackColor = true;
            this.buttonfiltrar.Click += new System.EventHandler(this.buttonfiltrar_Click);
            // 
            // buttonfiltrar2
            // 
            this.buttonfiltrar2.Location = new System.Drawing.Point(308, 270);
            this.buttonfiltrar2.Margin = new System.Windows.Forms.Padding(4);
            this.buttonfiltrar2.Name = "buttonfiltrar2";
            this.buttonfiltrar2.Size = new System.Drawing.Size(100, 28);
            this.buttonfiltrar2.TabIndex = 19;
            this.buttonfiltrar2.Text = "Filtrar";
            this.buttonfiltrar2.UseVisualStyleBackColor = true;
            this.buttonfiltrar2.Click += new System.EventHandler(this.buttonfiltrar2_Click);
            // 
            // buttonreportar
            // 
            this.buttonreportar.Location = new System.Drawing.Point(412, 510);
            this.buttonreportar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonreportar.Name = "buttonreportar";
            this.buttonreportar.Size = new System.Drawing.Size(100, 30);
            this.buttonreportar.TabIndex = 20;
            this.buttonreportar.Text = "Reportes";
            this.buttonreportar.UseVisualStyleBackColor = true;
            this.buttonreportar.Click += new System.EventHandler(this.buttonreportar_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(20, 510);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 30);
            this.button1.TabIndex = 21;
            this.button1.Text = "Salir";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonQuitar
            // 
            this.buttonQuitar.Location = new System.Drawing.Point(283, 131);
            this.buttonQuitar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonQuitar.Name = "buttonQuitar";
            this.buttonQuitar.Size = new System.Drawing.Size(100, 28);
            this.buttonQuitar.TabIndex = 22;
            this.buttonQuitar.Text = "Quitar";
            this.buttonQuitar.UseVisualStyleBackColor = true;
            this.buttonQuitar.Click += new System.EventHandler(this.buttonQuitar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.buttonQuitar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonreportar);
            this.Controls.Add(this.buttonfiltrar2);
            this.Controls.Add(this.buttonfiltrar);
            this.Controls.Add(this.comboBox3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.buttonreasignar);
            this.Controls.Add(this.buttoncompleta);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxresponsable);
            this.Controls.Add(this.textBoxdescripcion);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1prioridadresponsable);
            this.Controls.Add(this.buttonagregar);
            this.Controls.Add(this.dateTimePickerfechavencimiento);
            this.Controls.Add(this.comboBoxprioridad);
            this.Controls.Add(this.textBoxtitulo);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1prioridadresponsable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxtitulo;
        private System.Windows.Forms.ComboBox comboBoxprioridad;
        private System.Windows.Forms.DateTimePicker dateTimePickerfechavencimiento;
        private System.Windows.Forms.Button buttonagregar;
        private System.Windows.Forms.DataGridView dataGridView1prioridadresponsable;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxdescripcion;
        private System.Windows.Forms.TextBox textBoxresponsable;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button buttoncompleta;
        private System.Windows.Forms.Button buttonreasignar;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.Button buttonfiltrar;
        private System.Windows.Forms.Button buttonfiltrar2;
        private System.Windows.Forms.Button buttonreportar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button buttonQuitar;
    }
}

