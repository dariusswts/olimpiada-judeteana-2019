namespace jud_2019
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtDescriere = new System.Windows.Forms.TextBox();
            this.btnLogare = new System.Windows.Forms.Button();
            this.picSigla = new System.Windows.Forms.PictureBox();
            this.btnInregistrare = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picSigla)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDescriere
            // 
            this.txtDescriere.Location = new System.Drawing.Point(32, 199);
            this.txtDescriere.Multiline = true;
            this.txtDescriere.Name = "txtDescriere";
            this.txtDescriere.ReadOnly = true;
            this.txtDescriere.Size = new System.Drawing.Size(619, 75);
            this.txtDescriere.TabIndex = 3;
            this.txtDescriere.Text = resources.GetString("txtDescriere.Text");
            // 
            // btnLogare
            // 
            this.btnLogare.Location = new System.Drawing.Point(138, 351);
            this.btnLogare.Name = "btnLogare";
            this.btnLogare.Size = new System.Drawing.Size(75, 23);
            this.btnLogare.TabIndex = 4;
            this.btnLogare.Text = "Logare";
            this.btnLogare.UseVisualStyleBackColor = true;
            this.btnLogare.Click += new System.EventHandler(this.btnAutentificare_Click);
            // 
            // picSigla
            // 
            this.picSigla.Cursor = System.Windows.Forms.Cursors.PanNorth;
            this.picSigla.Image = ((System.Drawing.Image)(resources.GetObject("picSigla.Image")));
            this.picSigla.Location = new System.Drawing.Point(32, 33);
            this.picSigla.Name = "picSigla";
            this.picSigla.Size = new System.Drawing.Size(704, 160);
            this.picSigla.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picSigla.TabIndex = 5;
            this.picSigla.TabStop = false;
            // 
            // btnInregistrare
            // 
            this.btnInregistrare.Location = new System.Drawing.Point(472, 351);
            this.btnInregistrare.Name = "btnInregistrare";
            this.btnInregistrare.Size = new System.Drawing.Size(75, 23);
            this.btnInregistrare.TabIndex = 6;
            this.btnInregistrare.Text = "Inregistrare";
            this.btnInregistrare.UseVisualStyleBackColor = true;
            this.btnInregistrare.Click += new System.EventHandler(this.btnInregistrare_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnInregistrare);
            this.Controls.Add(this.picSigla);
            this.Controls.Add(this.btnLogare);
            this.Controls.Add(this.txtDescriere);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.picSigla)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtDescriere;
        private System.Windows.Forms.Button btnLogare;
        private System.Windows.Forms.PictureBox picSigla;
        private System.Windows.Forms.Button btnInregistrare;
    }
}

