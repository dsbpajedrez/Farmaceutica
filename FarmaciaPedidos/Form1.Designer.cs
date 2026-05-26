namespace FarmaciaPedidos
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtMedicamento = new TextBox();
            txtCantidad = new TextBox();
            cmbTipo = new ComboBox();
            rbCofarma = new RadioButton();
            rbEmpsephar = new RadioButton();
            rbCemefar = new RadioButton();
            chkPrincipal = new CheckBox();
            chkSecundaria = new CheckBox();
            btnConfirmar = new Button();
            btnBorrar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(87, 50);
            label1.Name = "label1";
            label1.Size = new Size(225, 25);
            label1.TabIndex = 0;
            label1.Text = "Nombre del medicamento:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 99);
            label2.Name = "label2";
            label2.Size = new Size(194, 25);
            label2.TabIndex = 0;
            label2.Text = "Tipo del medicamento:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(87, 149);
            label3.Name = "label3";
            label3.Size = new Size(87, 25);
            label3.TabIndex = 0;
            label3.Text = "Cantidad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(87, 203);
            label4.Name = "label4";
            label4.Size = new Size(110, 25);
            label4.TabIndex = 0;
            label4.Text = "Distribuidor:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(87, 388);
            label5.Name = "label5";
            label5.Size = new Size(81, 25);
            label5.TabIndex = 0;
            label5.Text = "Sucursal:";
            label5.Click += label5_Click;
            // 
            // txtMedicamento
            // 
            txtMedicamento.Location = new Point(405, 44);
            txtMedicamento.Name = "txtMedicamento";
            txtMedicamento.Size = new Size(150, 31);
            txtMedicamento.TabIndex = 1;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(405, 149);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(150, 31);
            txtCantidad.TabIndex = 1;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(405, 96);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(182, 33);
            cmbTipo.TabIndex = 2;
            // 
            // rbCofarma
            // 
            rbCofarma.AutoSize = true;
            rbCofarma.Location = new Point(87, 246);
            rbCofarma.Name = "rbCofarma";
            rbCofarma.Size = new Size(105, 29);
            rbCofarma.TabIndex = 3;
            rbCofarma.TabStop = true;
            rbCofarma.Text = "Cofarma";
            rbCofarma.UseVisualStyleBackColor = true;
            rbCofarma.CheckedChanged += rbCofarma_CheckedChanged;
            // 
            // rbEmpsephar
            // 
            rbEmpsephar.AutoSize = true;
            rbEmpsephar.Location = new Point(87, 290);
            rbEmpsephar.Name = "rbEmpsephar";
            rbEmpsephar.Size = new Size(126, 29);
            rbEmpsephar.TabIndex = 3;
            rbEmpsephar.TabStop = true;
            rbEmpsephar.Text = "Empsephar";
            rbEmpsephar.UseVisualStyleBackColor = true;
            rbEmpsephar.CheckedChanged += rbEmpsephar_CheckedChanged;
            // 
            // rbCemefar
            // 
            rbCemefar.AutoSize = true;
            rbCemefar.Location = new Point(87, 336);
            rbCemefar.Name = "rbCemefar";
            rbCemefar.Size = new Size(103, 29);
            rbCemefar.TabIndex = 3;
            rbCemefar.TabStop = true;
            rbCemefar.Text = "Cemefar";
            rbCemefar.UseVisualStyleBackColor = true;
            // 
            // chkPrincipal
            // 
            chkPrincipal.AutoSize = true;
            chkPrincipal.Location = new Point(88, 434);
            chkPrincipal.Name = "chkPrincipal";
            chkPrincipal.Size = new Size(104, 29);
            chkPrincipal.TabIndex = 4;
            chkPrincipal.Text = "Principal";
            chkPrincipal.UseVisualStyleBackColor = true;
            // 
            // chkSecundaria
            // 
            chkSecundaria.AutoSize = true;
            chkSecundaria.Location = new Point(87, 484);
            chkSecundaria.Name = "chkSecundaria";
            chkSecundaria.Size = new Size(124, 29);
            chkSecundaria.TabIndex = 4;
            chkSecundaria.Text = "Secundaria";
            chkSecundaria.UseVisualStyleBackColor = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(98, 546);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(112, 34);
            btnConfirmar.TabIndex = 5;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(405, 546);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(112, 34);
            btnBorrar.TabIndex = 5;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(678, 592);
            Controls.Add(btnBorrar);
            Controls.Add(btnConfirmar);
            Controls.Add(chkSecundaria);
            Controls.Add(chkPrincipal);
            Controls.Add(rbCemefar);
            Controls.Add(rbEmpsephar);
            Controls.Add(rbCofarma);
            Controls.Add(cmbTipo);
            Controls.Add(txtCantidad);
            Controls.Add(txtMedicamento);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Sistema de Pedidos Farmacia";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtMedicamento;
        private TextBox txtCantidad;
        private ComboBox cmbTipo;
        private RadioButton rbCofarma;
        private RadioButton rbEmpsephar;
        private RadioButton rbCemefar;
        private CheckBox chkPrincipal;
        private CheckBox chkSecundaria;
        private Button btnConfirmar;
        private Button btnBorrar;
    }
}
