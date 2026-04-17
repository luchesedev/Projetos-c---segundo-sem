namespace cadastro_com_forms_e_banco_de_dados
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
            txtId = new TextBox();
            txtNome = new TextBox();
            txtquantidade = new TextBox();
            txtPreco = new TextBox();
            txtGrupo = new TextBox();
            lblid = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lbl = new Label();
            lblStatus = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(97, 64);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(143, 23);
            txtId.TabIndex = 0;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(124, 116);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(143, 23);
            txtNome.TabIndex = 1;
            // 
            // txtquantidade
            // 
            txtquantidade.Location = new Point(163, 145);
            txtquantidade.Name = "txtquantidade";
            txtquantidade.Size = new Size(143, 23);
            txtquantidade.TabIndex = 2;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(124, 180);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(143, 23);
            txtPreco.TabIndex = 3;
            // 
            // txtGrupo
            // 
            txtGrupo.Location = new Point(124, 209);
            txtGrupo.Name = "txtGrupo";
            txtGrupo.Size = new Size(143, 23);
            txtGrupo.TabIndex = 4;
            // 
            // lblid
            // 
            lblid.AutoSize = true;
            lblid.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblid.Location = new Point(68, 69);
            lblid.Name = "lblid";
            lblid.Size = new Size(23, 18);
            lblid.TabIndex = 5;
            lblid.Text = "ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(68, 121);
            label1.Name = "label1";
            label1.Size = new Size(50, 18);
            label1.TabIndex = 6;
            label1.Text = "Nome";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(68, 150);
            label2.Name = "label2";
            label2.Size = new Size(89, 18);
            label2.TabIndex = 7;
            label2.Text = "Quantidade";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(68, 180);
            label3.Name = "label3";
            label3.Size = new Size(50, 18);
            label3.TabIndex = 8;
            label3.Text = "Preço";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(68, 214);
            label4.Name = "label4";
            label4.Size = new Size(51, 18);
            label4.TabIndex = 9;
            label4.Text = "Grupo";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Arial Black", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl.Location = new Point(486, 94);
            lbl.Name = "lbl";
            lbl.Size = new Size(160, 45);
            lbl.TabIndex = 10;
            lbl.Text = "STATUS";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Arial Black", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(467, 160);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 45);
            lblStatus.TabIndex = 11;
            // 
            // button1
            // 
            button1.Location = new Point(42, 329);
            button1.Name = "button1";
            button1.Size = new Size(115, 24);
            button1.TabIndex = 12;
            button1.Text = "adicionar";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(410, 329);
            button2.Name = "button2";
            button2.Size = new Size(115, 24);
            button2.TabIndex = 13;
            button2.Text = "pesquisar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(289, 329);
            button3.Name = "button3";
            button3.Size = new Size(115, 24);
            button3.TabIndex = 14;
            button3.Text = "remover";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(168, 329);
            button4.Name = "button4";
            button4.Size = new Size(115, 24);
            button4.TabIndex = 15;
            button4.Text = "atualizar";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(531, 329);
            button5.Name = "button5";
            button5.Size = new Size(115, 24);
            button5.TabIndex = 16;
            button5.Text = "proximo";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(652, 329);
            button6.Name = "button6";
            button6.Size = new Size(115, 24);
            button6.TabIndex = 17;
            button6.Text = "anterior";
            button6.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(800, 450);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lblStatus);
            Controls.Add(lbl);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblid);
            Controls.Add(txtGrupo);
            Controls.Add(txtPreco);
            Controls.Add(txtquantidade);
            Controls.Add(txtNome);
            Controls.Add(txtId);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtNome;
        private TextBox txtquantidade;
        private TextBox txtPreco;
        private TextBox txtGrupo;
        private Label lblid;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lbl;
        private Label lblStatus;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}
