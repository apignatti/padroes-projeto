namespace Senac.ADS.PPFA.DesignPatterWinForms
{
    partial class nome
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
            grbEstruturais = new GroupBox();
            btnFluentBuilder = new Button();
            btnBuider = new Button();
            groupBox1 = new GroupBox();
            label1 = new Label();
            txtModelo = new TextBox();
            label2 = new Label();
            cboFabricante = new ComboBox();
            label3 = new Label();
            txtAnoFabricacao = new MaskedTextBox();
            label4 = new Label();
            txtAnoModelo = new MaskedTextBox();
            btnSalvar = new Button();
            grbEstruturais.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // grbEstruturais
            // 
            grbEstruturais.Controls.Add(btnFluentBuilder);
            grbEstruturais.Controls.Add(btnBuider);
            grbEstruturais.Location = new Point(154, 67);
            grbEstruturais.Name = "grbEstruturais";
            grbEstruturais.Size = new Size(207, 316);
            grbEstruturais.TabIndex = 0;
            grbEstruturais.TabStop = false;
            grbEstruturais.Text = "Padrões Estruturais";
            // 
            // btnFluentBuilder
            // 
            btnFluentBuilder.Location = new Point(19, 78);
            btnFluentBuilder.Name = "btnFluentBuilder";
            btnFluentBuilder.Size = new Size(164, 23);
            btnFluentBuilder.TabIndex = 1;
            btnFluentBuilder.Text = "FluentBuilder Patten";
            btnFluentBuilder.UseVisualStyleBackColor = true;
            btnFluentBuilder.Click += button1_Click;
            // 
            // btnBuider
            // 
            btnBuider.Location = new Point(19, 37);
            btnBuider.Name = "btnBuider";
            btnBuider.Size = new Size(164, 23);
            btnBuider.TabIndex = 0;
            btnBuider.Text = "Builder Pattern";
            btnBuider.UseVisualStyleBackColor = true;
            btnBuider.Click += btnBuider_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSalvar);
            groupBox1.Controls.Add(txtAnoModelo);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtAnoFabricacao);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboFabricante);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtModelo);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(425, 77);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 306);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do Carro";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "Modelo";
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(6, 37);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(156, 23);
            txtModelo.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 68);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 2;
            label2.Text = "Fabricante";
            // 
            // cboFabricante
            // 
            cboFabricante.FormattingEnabled = true;
            cboFabricante.Items.AddRange(new object[] { "BMW", "Mercedez", "Audi", "Porsche", "Ford" });
            cboFabricante.Location = new Point(6, 86);
            cboFabricante.Name = "cboFabricante";
            cboFabricante.Size = new Size(156, 23);
            cboFabricante.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 112);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 4;
            label3.Text = "Ano Fabricação";
            // 
            // txtAnoFabricacao
            // 
            txtAnoFabricacao.Location = new Point(6, 130);
            txtAnoFabricacao.Mask = "/####";
            txtAnoFabricacao.Name = "txtAnoFabricacao";
            txtAnoFabricacao.Size = new Size(156, 23);
            txtAnoFabricacao.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 168);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 6;
            label4.Text = "Ano Modelo";
            // 
            // txtAnoModelo
            // 
            txtAnoModelo.Location = new Point(6, 186);
            txtAnoModelo.Mask = "/####";
            txtAnoModelo.Name = "txtAnoModelo";
            txtAnoModelo.Size = new Size(156, 23);
            txtAnoModelo.TabIndex = 7;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(103, 259);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 8;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // nome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(grbEstruturais);
            Name = "nome";
            Text = "nome";
            grbEstruturais.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grbEstruturais;
        private Button btnBuider;
        private Button btnFluentBuilder;
        private GroupBox groupBox1;
        private TextBox txtModelo;
        private Label label1;
        private Label label2;
        private MaskedTextBox txtAnoModelo;
        private Label label4;
        private MaskedTextBox txtAnoFabricacao;
        private Label label3;
        private ComboBox cboFabricante;
        private Button btnSalvar;
    }
}
