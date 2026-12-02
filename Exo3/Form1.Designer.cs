namespace Exo3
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
            chkNom = new CheckBox();
            txtNom = new TextBox();
            pnlNom = new Panel();
            txtPrenom = new TextBox();
            panel2 = new Panel();
            chkPrenom = new CheckBox();
            txtDateNaiss = new TextBox();
            panel1 = new Panel();
            chkDateNaiss = new CheckBox();
            txtLieuNaiss = new TextBox();
            panel3 = new Panel();
            chkLieuNaiss = new CheckBox();
            txtTel = new TextBox();
            panel4 = new Panel();
            chkTel = new CheckBox();
            txtResultat = new TextBox();
            pnlNom.SuspendLayout();
            SuspendLayout();
            // 
            // chkNom
            // 
            chkNom.AutoSize = true;
            chkNom.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkNom.Location = new Point(31, 30);
            chkNom.Name = "chkNom";
            chkNom.Size = new Size(70, 27);
            chkNom.TabIndex = 0;
            chkNom.Text = "Nom";
            chkNom.UseVisualStyleBackColor = true;
            chkNom.CheckedChanged += chkNom_CheckedChanged;
            // 
            // txtNom
            // 
            txtNom.BorderStyle = BorderStyle.None;
            txtNom.Location = new Point(6, 5);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(338, 20);
            txtNom.TabIndex = 1;
            // 
            // pnlNom
            // 
            pnlNom.BackColor = SystemColors.ControlLight;
            pnlNom.Controls.Add(txtNom);
            pnlNom.Location = new Point(384, 28);
            pnlNom.Name = "pnlNom";
            pnlNom.Padding = new Padding(3);
            pnlNom.Size = new Size(348, 29);
            pnlNom.TabIndex = 2;
            // 
            // txtPrenom
            // 
            txtPrenom.BorderStyle = BorderStyle.None;
            txtPrenom.Location = new Point(389, 81);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(338, 20);
            txtPrenom.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlLight;
            panel2.Location = new Point(384, 76);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(3);
            panel2.Size = new Size(348, 31);
            panel2.TabIndex = 5;
            // 
            // chkPrenom
            // 
            chkPrenom.AutoSize = true;
            chkPrenom.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkPrenom.Location = new Point(34, 76);
            chkPrenom.Name = "chkPrenom";
            chkPrenom.Size = new Size(92, 27);
            chkPrenom.TabIndex = 3;
            chkPrenom.Text = "Prenom";
            chkPrenom.UseVisualStyleBackColor = true;
            chkPrenom.CheckedChanged += chkPrenom_CheckedChanged;
            // 
            // txtDateNaiss
            // 
            txtDateNaiss.BorderStyle = BorderStyle.None;
            txtDateNaiss.Location = new Point(390, 125);
            txtDateNaiss.Name = "txtDateNaiss";
            txtDateNaiss.Size = new Size(338, 20);
            txtDateNaiss.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Location = new Point(385, 120);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(3);
            panel1.Size = new Size(348, 29);
            panel1.TabIndex = 8;
            // 
            // chkDateNaiss
            // 
            chkDateNaiss.AutoSize = true;
            chkDateNaiss.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkDateNaiss.Location = new Point(36, 122);
            chkDateNaiss.Name = "chkDateNaiss";
            chkDateNaiss.Size = new Size(170, 27);
            chkDateNaiss.TabIndex = 6;
            chkDateNaiss.Text = "Date de naissance";
            chkDateNaiss.UseVisualStyleBackColor = true;
            chkDateNaiss.CheckedChanged += chkDateNaiss_CheckedChanged;
            // 
            // txtLieuNaiss
            // 
            txtLieuNaiss.BorderStyle = BorderStyle.None;
            txtLieuNaiss.Location = new Point(388, 175);
            txtLieuNaiss.Name = "txtLieuNaiss";
            txtLieuNaiss.Size = new Size(341, 20);
            txtLieuNaiss.TabIndex = 10;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLight;
            panel3.Location = new Point(383, 170);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(3);
            panel3.Size = new Size(351, 29);
            panel3.TabIndex = 11;
            // 
            // chkLieuNaiss
            // 
            chkLieuNaiss.AutoSize = true;
            chkLieuNaiss.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkLieuNaiss.Location = new Point(37, 172);
            chkLieuNaiss.Name = "chkLieuNaiss";
            chkLieuNaiss.Size = new Size(165, 27);
            chkLieuNaiss.TabIndex = 9;
            chkLieuNaiss.Text = "Lieu de naissance";
            chkLieuNaiss.UseVisualStyleBackColor = true;
            chkLieuNaiss.CheckedChanged += chkLieuNaiss_CheckedChanged;
            // 
            // txtTel
            // 
            txtTel.BorderStyle = BorderStyle.None;
            txtTel.Location = new Point(390, 227);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(338, 20);
            txtTel.TabIndex = 13;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ControlLight;
            panel4.Location = new Point(385, 222);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(3);
            panel4.Size = new Size(348, 29);
            panel4.TabIndex = 14;
            // 
            // chkTel
            // 
            chkTel.AutoSize = true;
            chkTel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkTel.Location = new Point(38, 224);
            chkTel.Name = "chkTel";
            chkTel.Size = new Size(52, 27);
            chkTel.TabIndex = 12;
            chkTel.Text = "Tél";
            chkTel.UseVisualStyleBackColor = true;
            chkTel.CheckedChanged += chkTel_CheckedChanged;
            // 
            // txtResultat
            // 
            txtResultat.BorderStyle = BorderStyle.FixedSingle;
            txtResultat.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtResultat.Location = new Point(42, 279);
            txtResultat.Multiline = true;
            txtResultat.Name = "txtResultat";
            txtResultat.ReadOnly = true;
            txtResultat.Size = new Size(501, 172);
            txtResultat.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(906, 477);
            Controls.Add(txtResultat);
            Controls.Add(txtTel);
            Controls.Add(panel4);
            Controls.Add(chkTel);
            Controls.Add(txtLieuNaiss);
            Controls.Add(panel3);
            Controls.Add(chkLieuNaiss);
            Controls.Add(txtDateNaiss);
            Controls.Add(panel1);
            Controls.Add(chkDateNaiss);
            Controls.Add(txtPrenom);
            Controls.Add(panel2);
            Controls.Add(chkPrenom);
            Controls.Add(pnlNom);
            Controls.Add(chkNom);
            Name = "Form1";
            Padding = new Padding(3);
            Text = "Form1";
            pnlNom.ResumeLayout(false);
            pnlNom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkNom;
        private TextBox txtNom;
        private Panel pnlNom;
        private TextBox txtPrenom;
        private Panel panel2;
        private CheckBox chkPrenom;
        private TextBox txtDateNaiss;
        private Panel panel1;
        private CheckBox chkDateNaiss;
        private TextBox txtLieuNaiss;
        private Panel panel3;
        private CheckBox chkLieuNaiss;
        private TextBox txtTel;
        private Panel panel4;
        private CheckBox chkTel;
        private TextBox txtResultat;
    }
}
