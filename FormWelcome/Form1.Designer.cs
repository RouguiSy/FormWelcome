namespace FormWelcome
{
    partial class frmWelcome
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
            txtNom = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtPrenom = new TextBox();
            txtEmail = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 48);
            label1.Name = "label1";
            label1.Size = new Size(67, 32);
            label1.TabIndex = 0;
            label1.Text = "Nom";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(51, 104);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(418, 39);
            txtNom.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 207);
            label2.Name = "label2";
            label2.Size = new Size(97, 32);
            label2.TabIndex = 2;
            label2.Text = "Prenom";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 370);
            label3.Name = "label3";
            label3.Size = new Size(71, 32);
            label3.TabIndex = 3;
            label3.Text = "Email";
            label3.Click += label3_Click;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(51, 271);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(418, 39);
            txtPrenom.TabIndex = 2;
            txtPrenom.TextChanged += textBox2_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(51, 425);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(418, 39);
            txtEmail.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(62, 525);
            button1.Name = "button1";
            button1.Size = new Size(160, 54);
            button1.TabIndex = 4;
            button1.Text = "&Valider";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(325, 525);
            button2.Name = "button2";
            button2.Size = new Size(160, 54);
            button2.TabIndex = 5;
            button2.Text = "&Quitter";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // frmWelcome
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(601, 609);
            ControlBox = false;
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtEmail);
            Controls.Add(txtPrenom);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNom);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frmWelcome";
            Text = "Gestion de bienvemue";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNom;
        private Label label2;
        private Label label3;
        private TextBox txtPrenom;
        private TextBox txtEmail;
        private Button button1;
        private Button button2;
    }
}
