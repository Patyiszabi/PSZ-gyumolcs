namespace PSZ_gyumolcs
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAdatok;
        private System.Windows.Forms.Button btnMagyar;
        private System.Windows.Forms.Button btnOlcso;
        private System.Windows.Forms.Button btnMennyiseg;
        private System.Windows.Forms.Button btnLejart;
        private System.Windows.Forms.Button btnBevetel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvAdatok = new System.Windows.Forms.DataGridView();
            this.btnMagyar = new System.Windows.Forms.Button();
            this.btnOlcso = new System.Windows.Forms.Button();
            this.btnMennyiseg = new System.Windows.Forms.Button();
            this.btnLejart = new System.Windows.Forms.Button();
            this.btnBevetel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdatok)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAdatok
            // 
            this.dgvAdatok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdatok.Location = new System.Drawing.Point(12, 12);
            this.dgvAdatok.Name = "dgvAdatok";
            this.dgvAdatok.Size = new System.Drawing.Size(660, 250);
            this.dgvAdatok.TabIndex = 0;
            // 
            // btnMagyar
            // 
            this.btnMagyar.Location = new System.Drawing.Point(12, 280);
            this.btnMagyar.Name = "btnMagyar";
            this.btnMagyar.Size = new System.Drawing.Size(120, 30);
            this.btnMagyar.TabIndex = 1;
            this.btnMagyar.Text = "1. Magyar";
            this.btnMagyar.Click += new System.EventHandler(this.btnMagyar_Click);
            // 
            // btnOlcso
            // 
            this.btnOlcso.Location = new System.Drawing.Point(140, 280);
            this.btnOlcso.Name = "btnOlcso";
            this.btnOlcso.Size = new System.Drawing.Size(120, 30);
            this.btnOlcso.TabIndex = 2;
            this.btnOlcso.Text = "2. Olcsó";
            this.btnOlcso.Click += new System.EventHandler(this.btnOlcso_Click);
            // 
            // btnMennyiseg
            // 
            this.btnMennyiseg.Location = new System.Drawing.Point(270, 280);
            this.btnMennyiseg.Name = "btnMennyiseg";
            this.btnMennyiseg.Size = new System.Drawing.Size(120, 30);
            this.btnMennyiseg.TabIndex = 3;
            this.btnMennyiseg.Text = "3. Mennyiség";
            this.btnMennyiseg.Click += new System.EventHandler(this.btnMennyiseg_Click);
            // 
            // btnLejart
            // 
            this.btnLejart.Location = new System.Drawing.Point(400, 280);
            this.btnLejart.Name = "btnLejart";
            this.btnLejart.Size = new System.Drawing.Size(120, 30);
            this.btnLejart.TabIndex = 4;
            this.btnLejart.Text = "4. Lejárt";
            this.btnLejart.Click += new System.EventHandler(this.btnLejart_Click);
            // 
            // btnBevetel
            // 
            this.btnBevetel.Location = new System.Drawing.Point(530, 280);
            this.btnBevetel.Name = "btnBevetel";
            this.btnBevetel.Size = new System.Drawing.Size(120, 30);
            this.btnBevetel.TabIndex = 5;
            this.btnBevetel.Text = "5. Bevétel";
            this.btnBevetel.Click += new System.EventHandler(this.btnBevetel_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(684, 330);
            this.Controls.Add(this.dgvAdatok);
            this.Controls.Add(this.btnMagyar);
            this.Controls.Add(this.btnOlcso);
            this.Controls.Add(this.btnMennyiseg);
            this.Controls.Add(this.btnLejart);
            this.Controls.Add(this.btnBevetel);
            this.Name = "Form1";
            this.Text = "PSZ-gyumolcs";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdatok)).EndInit();
            this.ResumeLayout(false);

        }
    }
}