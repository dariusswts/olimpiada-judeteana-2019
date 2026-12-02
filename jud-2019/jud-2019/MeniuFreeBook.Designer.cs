namespace jud_2019
{
    partial class MeniuFreeBook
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
            this.dgvCartiImprumutate = new System.Windows.Forms.DataGridView();
            this.lblDisponibilitate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartiImprumutate)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCartiImprumutate
            // 
            this.dgvCartiImprumutate.AllowUserToAddRows = false;
            this.dgvCartiImprumutate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCartiImprumutate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCartiImprumutate.Location = new System.Drawing.Point(24, 78);
            this.dgvCartiImprumutate.Name = "dgvCartiImprumutate";
            this.dgvCartiImprumutate.ReadOnly = true;
            this.dgvCartiImprumutate.Size = new System.Drawing.Size(709, 195);
            this.dgvCartiImprumutate.TabIndex = 0;
            // 
            // lblDisponibilitate
            // 
            this.lblDisponibilitate.AutoSize = true;
            this.lblDisponibilitate.Location = new System.Drawing.Point(53, 324);
            this.lblDisponibilitate.Name = "lblDisponibilitate";
            this.lblDisponibilitate.Size = new System.Drawing.Size(35, 13);
            this.lblDisponibilitate.TabIndex = 1;
            this.lblDisponibilitate.Text = "label1";
            // 
            // MeniuFreeBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblDisponibilitate);
            this.Controls.Add(this.dgvCartiImprumutate);
            this.Name = "MeniuFreeBook";
            this.Text = "MeniuFreeBook";
            this.Load += new System.EventHandler(this.MeniuFreeBook_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartiImprumutate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCartiImprumutate;
        private System.Windows.Forms.Label lblDisponibilitate;
    }
}