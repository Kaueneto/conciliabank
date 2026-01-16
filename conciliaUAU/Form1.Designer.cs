namespace conciliaUAU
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            btPesquisar = new Button();
            TablePagamentos = new DataGridView();
            label3 = new Label();
            pickerfimvenc = new DateTimePicker();
            pickerinicioVenc = new DateTimePicker();
            label4 = new Label();
            label2 = new Label();
            pickerfimRec = new DateTimePicker();
            pickerInicioRec = new DateTimePicker();
            label5 = new Label();
            label6 = new Label();
            cboxFiltroParcela = new ComboBox();
            groupBox1 = new GroupBox();
            Tableparcelas = new DataGridView();
            groupBox2 = new GroupBox();
            tablerateios = new DataGridView();
            label7 = new Label();
            btnMenu = new Button();
            pnlMenu = new Panel();
            checkTema = new CheckBox();
            btFecharPainel = new Button();
            timerMenu = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)TablePagamentos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Tableparcelas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tablerateios).BeginInit();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(12, 32);
            label1.Name = "label1";
            label1.Size = new Size(154, 19);
            label1.TabIndex = 1;
            label1.Text = "Período de recebimento";
            // 
            // btPesquisar
            // 
            btPesquisar.Location = new Point(539, 54);
            btPesquisar.Name = "btPesquisar";
            btPesquisar.Size = new Size(108, 27);
            btPesquisar.TabIndex = 4;
            btPesquisar.Text = "Pesquisar";
            btPesquisar.UseVisualStyleBackColor = true;
            btPesquisar.Click += btPesquisar_Click;
            // 
            // TablePagamentos
            // 
            TablePagamentos.AllowUserToDeleteRows = false;
            TablePagamentos.AllowUserToOrderColumns = true;
            TablePagamentos.BackgroundColor = SystemColors.ButtonFace;
            TablePagamentos.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            TablePagamentos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            TablePagamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TablePagamentos.Location = new Point(12, 98);
            TablePagamentos.Name = "TablePagamentos";
            TablePagamentos.Size = new Size(814, 135);
            TablePagamentos.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(391, 54);
            label3.Name = "label3";
            label3.Size = new Size(16, 19);
            label3.TabIndex = 11;
            label3.Text = "à";
            // 
            // pickerfimvenc
            // 
            pickerfimvenc.Format = DateTimePickerFormat.Short;
            pickerfimvenc.Location = new Point(413, 54);
            pickerfimvenc.Name = "pickerfimvenc";
            pickerfimvenc.Size = new Size(111, 23);
            pickerfimvenc.TabIndex = 3;
            // 
            // pickerinicioVenc
            // 
            pickerinicioVenc.Format = DateTimePickerFormat.Short;
            pickerinicioVenc.Location = new Point(277, 54);
            pickerinicioVenc.Name = "pickerinicioVenc";
            pickerinicioVenc.Size = new Size(111, 23);
            pickerinicioVenc.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(277, 32);
            label4.Name = "label4";
            label4.Size = new Size(150, 19);
            label4.TabIndex = 8;
            label4.Text = "Período de Vencimento";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(126, 54);
            label2.Name = "label2";
            label2.Size = new Size(16, 19);
            label2.TabIndex = 7;
            label2.Text = "à";
            // 
            // pickerfimRec
            // 
            pickerfimRec.Format = DateTimePickerFormat.Short;
            pickerfimRec.Location = new Point(148, 54);
            pickerfimRec.Name = "pickerfimRec";
            pickerfimRec.Size = new Size(111, 23);
            pickerfimRec.TabIndex = 1;
            // 
            // pickerInicioRec
            // 
            pickerInicioRec.Format = DateTimePickerFormat.Short;
            pickerInicioRec.Location = new Point(12, 54);
            pickerInicioRec.Name = "pickerInicioRec";
            pickerInicioRec.Size = new Size(111, 23);
            pickerInicioRec.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.Blue;
            label5.Location = new Point(12, 11);
            label5.Name = "label5";
            label5.Size = new Size(264, 21);
            label5.TabIndex = 12;
            label5.Text = "Consultar pagamentos realizados";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.Blue;
            label6.Location = new Point(12, 262);
            label6.Name = "label6";
            label6.Size = new Size(147, 21);
            label6.TabIndex = 13;
            label6.Text = "Parcelas da venda";
            // 
            // cboxFiltroParcela
            // 
            cboxFiltroParcela.FormattingEnabled = true;
            cboxFiltroParcela.Location = new Point(12, 292);
            cboxFiltroParcela.Name = "cboxFiltroParcela";
            cboxFiltroParcela.Size = new Size(121, 23);
            cboxFiltroParcela.TabIndex = 14;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(165, 272);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(661, 11);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            // 
            // Tableparcelas
            // 
            Tableparcelas.BackgroundColor = SystemColors.ButtonFace;
            Tableparcelas.BorderStyle = BorderStyle.Fixed3D;
            Tableparcelas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Tableparcelas.Location = new Point(12, 321);
            Tableparcelas.Name = "Tableparcelas";
            Tableparcelas.Size = new Size(814, 158);
            Tableparcelas.TabIndex = 15;
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(165, 512);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(661, 11);
            groupBox2.TabIndex = 20;
            groupBox2.TabStop = false;
            // 
            // tablerateios
            // 
            tablerateios.BackgroundColor = SystemColors.ButtonFace;
            tablerateios.BorderStyle = BorderStyle.Fixed3D;
            tablerateios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablerateios.Location = new Point(12, 534);
            tablerateios.Name = "tablerateios";
            tablerateios.Size = new Size(814, 158);
            tablerateios.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.ForeColor = Color.Blue;
            label7.Location = new Point(12, 502);
            label7.Name = "label7";
            label7.Size = new Size(149, 21);
            label7.TabIndex = 17;
            label7.Text = "Rateios da parcela";
            // 
            // btnMenu
            // 
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 15F);
            btnMenu.Location = new Point(1257, 0);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(73, 51);
            btnMenu.TabIndex = 23;
            btnMenu.Text = "☰";
            btnMenu.UseVisualStyleBackColor = true;
            btnMenu.Click += btnMenu_Click;
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.Silver;
            pnlMenu.Controls.Add(checkTema);
            pnlMenu.Controls.Add(btFecharPainel);
            pnlMenu.Dock = DockStyle.Right;
            pnlMenu.Location = new Point(1100, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(233, 798);
            pnlMenu.TabIndex = 24;
            // 
            // checkTema
            // 
            checkTema.Appearance = Appearance.Button;
            checkTema.AutoSize = true;
            checkTema.FlatAppearance.BorderSize = 0;
            checkTema.FlatStyle = FlatStyle.Flat;
            checkTema.Font = new Font("Segoe UI", 10F);
            checkTema.Location = new Point(15, 65);
            checkTema.Name = "checkTema";
            checkTema.Size = new Size(123, 29);
            checkTema.TabIndex = 26;
            checkTema.Text = "Modo escuro 🌙";
            checkTema.UseVisualStyleBackColor = true;
            checkTema.CheckedChanged += checkTema_CheckedChanged;
            // 
            // btFecharPainel
            // 
            btFecharPainel.FlatAppearance.BorderSize = 0;
            btFecharPainel.FlatStyle = FlatStyle.Flat;
            btFecharPainel.Font = new Font("Segoe UI", 15F);
            btFecharPainel.ForeColor = Color.White;
            btFecharPainel.Location = new Point(3, 8);
            btFecharPainel.Name = "btFecharPainel";
            btFecharPainel.Size = new Size(73, 51);
            btFecharPainel.TabIndex = 25;
            btFecharPainel.Text = "X";
            btFecharPainel.UseVisualStyleBackColor = true;
            btFecharPainel.Click += button2_Click;
            // 
            // timerMenu
            // 
            timerMenu.Interval = 10;
            timerMenu.Tick += timerMenu_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1333, 798);
            Controls.Add(pnlMenu);
            Controls.Add(btnMenu);
            Controls.Add(groupBox2);
            Controls.Add(tablerateios);
            Controls.Add(label7);
            Controls.Add(groupBox1);
            Controls.Add(Tableparcelas);
            Controls.Add(cboxFiltroParcela);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(TablePagamentos);
            Controls.Add(label3);
            Controls.Add(pickerfimvenc);
            Controls.Add(btPesquisar);
            Controls.Add(label1);
            Controls.Add(pickerinicioVenc);
            Controls.Add(pickerInicioRec);
            Controls.Add(label4);
            Controls.Add(pickerfimRec);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Gerenciador de pagamentos | IMOBITECH ";
            ((System.ComponentModel.ISupportInitialize)TablePagamentos).EndInit();
            ((System.ComponentModel.ISupportInitialize)Tableparcelas).EndInit();
            ((System.ComponentModel.ISupportInitialize)tablerateios).EndInit();
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btPesquisar;
        private DataGridView TablePagamentos;
        private DateTimePicker pickerInicioRec;
        private Label label3;
        private DateTimePicker pickerfimvenc;
        private DateTimePicker pickerinicioVenc;
        private Label label4;
        private Label label2;
        private DateTimePicker pickerfimRec;
        private Label label5;
        private Label label6;
        private ComboBox cboxFiltroParcela;
        private GroupBox groupBox1;
        private DataGridView Tableparcelas;
        private GroupBox groupBox2;
        private DataGridView tablerateios;
        private Label label7;
        private Button btnMenu;
        private Panel pnlMenu;
        private System.Windows.Forms.Timer timerMenu;
        private Button btFecharPainel;
        private CheckBox checkTema;
    }
}
