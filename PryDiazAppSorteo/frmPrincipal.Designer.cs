namespace PryDiazAppSorteo
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TxtNombresSorteo = new TextBox();
            TxtCantidadParticipantes = new TextBox();
            BtnRegistrar = new Button();
            LblNombreSorteo = new Label();
            LblFechaSorteo = new Label();
            LblParticipantes = new Label();
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // TxtNombresSorteo
            // 
            TxtNombresSorteo.Location = new Point(221, 56);
            TxtNombresSorteo.Name = "TxtNombresSorteo";
            TxtNombresSorteo.Size = new Size(173, 23);
            TxtNombresSorteo.TabIndex = 0;
            TxtNombresSorteo.TextChanged += textBox1_TextChanged;
            // 
            // TxtCantidadParticipantes
            // 
            TxtCantidadParticipantes.Location = new Point(221, 219);
            TxtCantidadParticipantes.Name = "TxtCantidadParticipantes";
            TxtCantidadParticipantes.Size = new Size(85, 23);
            TxtCantidadParticipantes.TabIndex = 2;
            // 
            // BtnRegistrar
            // 
            BtnRegistrar.BackColor = Color.Silver;
            BtnRegistrar.Location = new Point(306, 310);
            BtnRegistrar.Name = "BtnRegistrar";
            BtnRegistrar.Size = new Size(168, 63);
            BtnRegistrar.TabIndex = 3;
            BtnRegistrar.Text = "Registrar";
            BtnRegistrar.UseVisualStyleBackColor = false;
            // 
            // LblNombreSorteo
            // 
            LblNombreSorteo.AutoSize = true;
            LblNombreSorteo.Location = new Point(48, 59);
            LblNombreSorteo.Name = "LblNombreSorteo";
            LblNombreSorteo.Size = new Size(106, 15);
            LblNombreSorteo.TabIndex = 4;
            LblNombreSorteo.Text = "Nombre del sorteo";
            LblNombreSorteo.Click += label1_Click;
            // 
            // LblFechaSorteo
            // 
            LblFechaSorteo.AutoSize = true;
            LblFechaSorteo.Location = new Point(48, 138);
            LblFechaSorteo.Name = "LblFechaSorteo";
            LblFechaSorteo.Size = new Size(94, 15);
            LblFechaSorteo.TabIndex = 5;
            LblFechaSorteo.Text = "Fecha del Sorteo";
            LblFechaSorteo.Click += label2_Click;
            // 
            // LblParticipantes
            // 
            LblParticipantes.AutoSize = true;
            LblParticipantes.Location = new Point(48, 227);
            LblParticipantes.Name = "LblParticipantes";
            LblParticipantes.Size = new Size(142, 15);
            LblParticipantes.TabIndex = 6;
            LblParticipantes.Text = "Cantidad de participantes";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(221, 138);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(134, 23);
            dateTimePicker1.TabIndex = 7;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePicker1);
            Controls.Add(LblParticipantes);
            Controls.Add(LblFechaSorteo);
            Controls.Add(LblNombreSorteo);
            Controls.Add(BtnRegistrar);
            Controls.Add(TxtCantidadParticipantes);
            Controls.Add(TxtNombresSorteo);
            Name = "frmPrincipal";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TxtNombresSorteo;
        private TextBox TxtCantidadParticipantes;
        private Button BtnRegistrar;
        private Label LblNombreSorteo;
        private Label LblFechaSorteo;
        private Label LblParticipantes;
        private DateTimePicker dateTimePicker1;
    }
}
