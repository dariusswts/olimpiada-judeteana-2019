namespace AplicatieFreeBookV2
{
    partial class CreeazaContFreeBook
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.txtPrenume = new System.Windows.Forms.TextBox();
            this.txtParola = new System.Windows.Forms.TextBox();
            this.txtConfirmare = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblNume = new System.Windows.Forms.Label();
            this.lblPrenume = new System.Windows.Forms.Label();
            this.lblParola = new System.Windows.Forms.Label();
            this.lblConfirmare = new System.Windows.Forms.Label();
            this.btnInregistrare = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(237, 89);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(215, 20);
            this.txtEmail.TabIndex = 0;
            // 
            // txtNume
            // 
            this.txtNume.Location = new System.Drawing.Point(237, 145);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(215, 20);
            this.txtNume.TabIndex = 1;
            // 
            // txtPrenume
            // 
            this.txtPrenume.Location = new System.Drawing.Point(237, 199);
            this.txtPrenume.Name = "txtPrenume";
            this.txtPrenume.Size = new System.Drawing.Size(215, 20);
            this.txtPrenume.TabIndex = 2;
            // 
            // txtParola
            // 
            this.txtParola.Location = new System.Drawing.Point(237, 257);
            this.txtParola.Name = "txtParola";
            this.txtParola.Size = new System.Drawing.Size(215, 20);
            this.txtParola.TabIndex = 3;
            // 
            // txtConfirmare
            // 
            this.txtConfirmare.Location = new System.Drawing.Point(237, 314);
            this.txtConfirmare.Name = "txtConfirmare";
            this.txtConfirmare.Size = new System.Drawing.Size(215, 20);
            this.txtConfirmare.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(199, 96);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(32, 13);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email";
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(196, 152);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(35, 13);
            this.lblNume.TabIndex = 6;
            this.lblNume.Text = "Nume";
            // 
            // lblPrenume
            // 
            this.lblPrenume.AutoSize = true;
            this.lblPrenume.Location = new System.Drawing.Point(182, 206);
            this.lblPrenume.Name = "lblPrenume";
            this.lblPrenume.Size = new System.Drawing.Size(49, 13);
            this.lblPrenume.TabIndex = 7;
            this.lblPrenume.Text = "Prenume";
            // 
            // lblParola
            // 
            this.lblParola.AutoSize = true;
            this.lblParola.Location = new System.Drawing.Point(194, 264);
            this.lblParola.Name = "lblParola";
            this.lblParola.Size = new System.Drawing.Size(37, 13);
            this.lblParola.TabIndex = 8;
            this.lblParola.Text = "Parola";
            // 
            // lblConfirmare
            // 
            this.lblConfirmare.AutoSize = true;
            this.lblConfirmare.Location = new System.Drawing.Point(141, 321);
            this.lblConfirmare.Name = "lblConfirmare";
            this.lblConfirmare.Size = new System.Drawing.Size(90, 13);
            this.lblConfirmare.TabIndex = 9;
            this.lblConfirmare.Text = "Confirmare Parola";
            // 
            // btnInregistrare
            // 
            this.btnInregistrare.Location = new System.Drawing.Point(293, 366);
            this.btnInregistrare.Name = "btnInregistrare";
            this.btnInregistrare.Size = new System.Drawing.Size(75, 23);
            this.btnInregistrare.TabIndex = 10;
            this.btnInregistrare.Text = "Inregistrare";
            this.btnInregistrare.UseVisualStyleBackColor = true;
            this.btnInregistrare.Click += new System.EventHandler(this.btnInregistrare_Click);
            // 
            // CreeazaContFreeBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnInregistrare);
            this.Controls.Add(this.lblConfirmare);
            this.Controls.Add(this.lblParola);
            this.Controls.Add(this.lblPrenume);
            this.Controls.Add(this.lblNume);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtConfirmare);
            this.Controls.Add(this.txtParola);
            this.Controls.Add(this.txtPrenume);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.txtEmail);
            this.Name = "CreeazaContFreeBook";
            this.Text = "CreeazaContFreeBook";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.TextBox txtParola;
        private System.Windows.Forms.TextBox txtConfirmare;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.Label lblPrenume;
        private System.Windows.Forms.Label lblParola;
        private System.Windows.Forms.Label lblConfirmare;
        private System.Windows.Forms.Button btnInregistrare;
    }
}