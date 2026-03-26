namespace LISTBOX
{
    partial class Form1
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
            label1 = new Label();
            cmbcontinente = new ComboBox();
            btnagregar = new Button();
            btnborrar = new Button();
            btncargar = new Button();
            istpais = new ListBox();
            istlista = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(179, 38);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 0;
            label1.Text = "Continente";
            label1.Click += label1_Click;
            // 
            // cmbcontinente
            // 
            cmbcontinente.FormattingEnabled = true;
            cmbcontinente.Location = new Point(251, 35);
            cmbcontinente.Name = "cmbcontinente";
            cmbcontinente.Size = new Size(170, 23);
            cmbcontinente.TabIndex = 1;
            cmbcontinente.TabStop = false;
            cmbcontinente.SelectedIndexChanged += cmbcontinente_SelectedIndexChanged;
            // 
            // btnagregar
            // 
            btnagregar.Location = new Point(445, 35);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(80, 25);
            btnagregar.TabIndex = 2;
            btnagregar.Text = "Agregar";
            btnagregar.UseVisualStyleBackColor = true;
            btnagregar.Click += btnagregar_Click;
            // 
            // btnborrar
            // 
            btnborrar.Location = new Point(360, 197);
            btnborrar.Name = "btnborrar";
            btnborrar.Size = new Size(80, 25);
            btnborrar.TabIndex = 3;
            btnborrar.Text = "Borrar";
            btnborrar.UseVisualStyleBackColor = true;
            btnborrar.Click += btnborrar_Click;
            // 
            // btncargar
            // 
            btncargar.Location = new Point(360, 136);
            btncargar.Name = "btncargar";
            btncargar.Size = new Size(80, 25);
            btncargar.TabIndex = 4;
            btncargar.Text = "Cargar";
            btncargar.UseVisualStyleBackColor = true;
            btncargar.Click += btncargar_Click;
            // 
            // istpais
            // 
            istpais.FormattingEnabled = true;
            istpais.Location = new Point(159, 127);
            istpais.Name = "istpais";
            istpais.Size = new Size(160, 109);
            istpais.TabIndex = 5;
            istpais.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // istlista
            // 
            istlista.FormattingEnabled = true;
            istlista.Location = new Point(472, 127);
            istlista.Name = "istlista";
            istlista.Size = new Size(160, 109);
            istlista.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(istlista);
            Controls.Add(istpais);
            Controls.Add(btncargar);
            Controls.Add(btnborrar);
            Controls.Add(btnagregar);
            Controls.Add(cmbcontinente);
            Controls.Add(label1);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbcontinente;
        private Button btnagregar;
        private Button btnborrar;
        private Button btncargar;
        private ListBox istpais;
        private ListBox istlista;
    }
}
