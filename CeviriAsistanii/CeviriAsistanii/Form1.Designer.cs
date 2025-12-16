namespace CeviriAsistanii
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblKaynak = new System.Windows.Forms.Label();
            this.txtKaynak = new System.Windows.Forms.TextBox();
            this.lblHedef = new System.Windows.Forms.Label();
            this.txtHedef = new System.Windows.Forms.TextBox();
            this.cmbDiller = new System.Windows.Forms.ComboBox();
            this.btnCevir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblKaynak
            // 
            this.lblKaynak.AutoSize = true;
            this.lblKaynak.Location = new System.Drawing.Point(193, 29);
            this.lblKaynak.Name = "lblKaynak";
            this.lblKaynak.Size = new System.Drawing.Size(89, 13);
            this.lblKaynak.TabIndex = 0;
            this.lblKaynak.Text = "Çevrilecek Metin:";
            // 
            // txtKaynak
            // 
            this.txtKaynak.Location = new System.Drawing.Point(98, 59);
            this.txtKaynak.Multiline = true;
            this.txtKaynak.Name = "txtKaynak";
            this.txtKaynak.Size = new System.Drawing.Size(356, 39);
            this.txtKaynak.TabIndex = 1;
            // 
            // lblHedef
            // 
            this.lblHedef.AutoSize = true;
            this.lblHedef.Location = new System.Drawing.Point(196, 101);
            this.lblHedef.Name = "lblHedef";
            this.lblHedef.Size = new System.Drawing.Size(76, 13);
            this.lblHedef.TabIndex = 2;
            this.lblHedef.Text = "Çeviri Sonucu:";
            this.lblHedef.Click += new System.EventHandler(this.lblHedef_Click);
            // 
            // txtHedef
            // 
            this.txtHedef.Location = new System.Drawing.Point(98, 140);
            this.txtHedef.Multiline = true;
            this.txtHedef.Name = "txtHedef";
            this.txtHedef.ReadOnly = true;
            this.txtHedef.Size = new System.Drawing.Size(334, 39);
            this.txtHedef.TabIndex = 3;
            // 
            // cmbDiller
            // 
            this.cmbDiller.FormattingEnabled = true;
            this.cmbDiller.Location = new System.Drawing.Point(199, 185);
            this.cmbDiller.Name = "cmbDiller";
            this.cmbDiller.Size = new System.Drawing.Size(121, 21);
            this.cmbDiller.TabIndex = 4;
            // 
            // btnCevir
            // 
            this.btnCevir.Location = new System.Drawing.Point(196, 244);
            this.btnCevir.Name = "btnCevir";
            this.btnCevir.Size = new System.Drawing.Size(75, 23);
            this.btnCevir.TabIndex = 5;
            this.btnCevir.Text = "ÇEVİR";
            this.btnCevir.UseVisualStyleBackColor = true;
            this.btnCevir.Click += new System.EventHandler(this.btnCevir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 363);
            this.Controls.Add(this.btnCevir);
            this.Controls.Add(this.cmbDiller);
            this.Controls.Add(this.txtHedef);
            this.Controls.Add(this.lblHedef);
            this.Controls.Add(this.txtKaynak);
            this.Controls.Add(this.lblKaynak);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKaynak;
        private System.Windows.Forms.TextBox txtKaynak;
        private System.Windows.Forms.Label lblHedef;
        private System.Windows.Forms.TextBox txtHedef;
        private System.Windows.Forms.ComboBox cmbDiller;
        private System.Windows.Forms.Button btnCevir;
    }
}

