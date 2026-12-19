namespace YMH219_Chatbot.Arayuz
{
    partial class AyarlarFormu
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
            this.grpBaglanti = new System.Windows.Forms.GroupBox();
            this.lblAnahtar = new System.Windows.Forms.Label();
            this.txtAnahtar = new System.Windows.Forms.TextBox();
            this.chkGoster = new System.Windows.Forms.CheckBox();
            this.lblKaynak = new System.Windows.Forms.Label();
            this.lblCalismaAlani = new System.Windows.Forms.Label();
            this.txtCalismaAlani = new System.Windows.Forms.TextBox();
            this.btnSina = new System.Windows.Forms.Button();
            this.lblSinama = new System.Windows.Forms.Label();
            this.lblGuvenlik = new System.Windows.Forms.Label();
            this.grpYanit = new System.Windows.Forms.GroupBox();
            this.lblMaksToken = new System.Windows.Forms.Label();
            this.nudMaksToken = new System.Windows.Forms.NumericUpDown();
            this.lblMaksAciklama = new System.Windows.Forms.Label();
            this.lblBaglam = new System.Windows.Forms.Label();
            this.nudBaglam = new System.Windows.Forms.NumericUpDown();
            this.lblBaglamAciklama = new System.Windows.Forms.Label();
            this.lblBaglamBilgi = new System.Windows.Forms.Label();
            this.btnAnahtariSil = new System.Windows.Forms.Button();
            this.btnTamam = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.grpBaglanti.SuspendLayout();
            this.grpYanit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaksToken)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaglam)).BeginInit();
            this.SuspendLayout();
            // 
            // grpBaglanti
            // 
            this.grpBaglanti.Controls.Add(this.lblGuvenlik);
            this.grpBaglanti.Controls.Add(this.lblSinama);
            this.grpBaglanti.Controls.Add(this.btnSina);
            this.grpBaglanti.Controls.Add(this.txtCalismaAlani);
            this.grpBaglanti.Controls.Add(this.lblCalismaAlani);
            this.grpBaglanti.Controls.Add(this.lblKaynak);
            this.grpBaglanti.Controls.Add(this.chkGoster);
            this.grpBaglanti.Controls.Add(this.txtAnahtar);
            this.grpBaglanti.Controls.Add(this.lblAnahtar);
            this.grpBaglanti.Location = new System.Drawing.Point(12, 12);
            this.grpBaglanti.Name = "grpBaglanti";
            this.grpBaglanti.Size = new System.Drawing.Size(536, 272);
            this.grpBaglanti.TabIndex = 0;
            this.grpBaglanti.TabStop = false;
            this.grpBaglanti.Text = "Claude API bağlantısı";
            // 
            // lblAnahtar
            // 
            this.lblAnahtar.AutoSize = true;
            this.lblAnahtar.Location = new System.Drawing.Point(14, 26);
            this.lblAnahtar.Name = "lblAnahtar";
            this.lblAnahtar.TabIndex = 0;
            this.lblAnahtar.Text = "API &anahtarı:";
            // 
            // txtAnahtar
            // 
            this.txtAnahtar.Location = new System.Drawing.Point(16, 46);
            this.txtAnahtar.Name = "txtAnahtar";
            this.txtAnahtar.Size = new System.Drawing.Size(420, 23);
            this.txtAnahtar.TabIndex = 1;
            this.txtAnahtar.UseSystemPasswordChar = true;
            // 
            // chkGoster
            // 
            this.chkGoster.AutoSize = true;
            this.chkGoster.Location = new System.Drawing.Point(448, 48);
            this.chkGoster.Name = "chkGoster";
            this.chkGoster.Size = new System.Drawing.Size(62, 19);
            this.chkGoster.TabIndex = 2;
            this.chkGoster.Text = "&Göster";
            this.chkGoster.UseVisualStyleBackColor = true;
            this.chkGoster.CheckedChanged += new System.EventHandler(this.chkGoster_CheckedChanged);
            // 
            // lblKaynak
            // 
            this.lblKaynak.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblKaynak.AutoEllipsis = true;
            this.lblKaynak.Location = new System.Drawing.Point(16, 72);
            this.lblKaynak.Name = "lblKaynak";
            this.lblKaynak.Size = new System.Drawing.Size(504, 18);
            this.lblKaynak.TabIndex = 3;
            this.lblKaynak.Text = "";
            // 
            // lblCalismaAlani
            // 
            this.lblCalismaAlani.AutoSize = true;
            this.lblCalismaAlani.Location = new System.Drawing.Point(14, 98);
            this.lblCalismaAlani.Name = "lblCalismaAlani";
            this.lblCalismaAlani.TabIndex = 4;
            this.lblCalismaAlani.Text = "Çalışma alanı &kimliği (yalnızca kuruluş kapsamlı anahtarlar için, isteğe bağlı):";
            // 
            // txtCalismaAlani
            // 
            this.txtCalismaAlani.PlaceholderText = "wrkspc_…";
            this.txtCalismaAlani.Location = new System.Drawing.Point(16, 118);
            this.txtCalismaAlani.Name = "txtCalismaAlani";
            this.txtCalismaAlani.Size = new System.Drawing.Size(420, 23);
            this.txtCalismaAlani.TabIndex = 5;
            // 
            // btnSina
            // 
            this.btnSina.Location = new System.Drawing.Point(16, 154);
            this.btnSina.Name = "btnSina";
            this.btnSina.Size = new System.Drawing.Size(150, 30);
            this.btnSina.TabIndex = 6;
            this.btnSina.Text = "Bağlantıyı &Sına";
            this.btnSina.UseVisualStyleBackColor = true;
            this.btnSina.Click += new System.EventHandler(this.btnSina_Click);
            // 
            // lblSinama
            // 
            this.lblSinama.Location = new System.Drawing.Point(176, 154);
            this.lblSinama.Name = "lblSinama";
            this.lblSinama.Size = new System.Drawing.Size(344, 44);
            this.lblSinama.TabIndex = 7;
            this.lblSinama.Text = "";
            // 
            // lblGuvenlik
            // 
            this.lblGuvenlik.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblGuvenlik.Location = new System.Drawing.Point(16, 206);
            this.lblGuvenlik.Name = "lblGuvenlik";
            this.lblGuvenlik.Size = new System.Drawing.Size(504, 58);
            this.lblGuvenlik.TabIndex = 8;
            this.lblGuvenlik.Text = "Anahtar proje klasörüne yazılmaz: Windows veri koruma (DPAPI) ile şifrelenip yalnızca sizin kullanıcı hesabınızın açabileceği biçimde kullanıcı profilinizde saklanır. İsterseniz anahtarı ANTHROPIC_API_KEY ortam değişkeniyle de verebilirsiniz.";
            // 
            // grpYanit
            // 
            this.grpYanit.Controls.Add(this.lblBaglamBilgi);
            this.grpYanit.Controls.Add(this.lblBaglamAciklama);
            this.grpYanit.Controls.Add(this.nudBaglam);
            this.grpYanit.Controls.Add(this.lblBaglam);
            this.grpYanit.Controls.Add(this.lblMaksAciklama);
            this.grpYanit.Controls.Add(this.nudMaksToken);
            this.grpYanit.Controls.Add(this.lblMaksToken);
            this.grpYanit.Location = new System.Drawing.Point(12, 294);
            this.grpYanit.Name = "grpYanit";
            this.grpYanit.Size = new System.Drawing.Size(536, 130);
            this.grpYanit.TabIndex = 1;
            this.grpYanit.TabStop = false;
            this.grpYanit.Text = "Yanıt ve bağlam";
            // 
            // lblMaksToken
            // 
            this.lblMaksToken.AutoSize = true;
            this.lblMaksToken.Location = new System.Drawing.Point(14, 30);
            this.lblMaksToken.Name = "lblMaksToken";
            this.lblMaksToken.TabIndex = 0;
            this.lblMaksToken.Text = "En fazla yanıt &uzunluğu (token):";
            // 
            // nudMaksToken
            // 
            this.nudMaksToken.Increment = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.nudMaksToken.Location = new System.Drawing.Point(320, 27);
            this.nudMaksToken.Maximum = new decimal(new int[] {
            64000,
            0,
            0,
            0});
            this.nudMaksToken.Minimum = new decimal(new int[] {
            256,
            0,
            0,
            0});
            this.nudMaksToken.Name = "nudMaksToken";
            this.nudMaksToken.Size = new System.Drawing.Size(100, 23);
            this.nudMaksToken.TabIndex = 1;
            this.nudMaksToken.ThousandsSeparator = true;
            this.nudMaksToken.Value = new decimal(new int[] {
            8192,
            0,
            0,
            0});
            // 
            // lblMaksAciklama
            // 
            this.lblMaksAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblMaksAciklama.AutoSize = true;
            this.lblMaksAciklama.Location = new System.Drawing.Point(428, 30);
            this.lblMaksAciklama.Name = "lblMaksAciklama";
            this.lblMaksAciklama.TabIndex = 2;
            this.lblMaksAciklama.Text = "(düşünme dahil)";
            // 
            // lblBaglam
            // 
            this.lblBaglam.AutoSize = true;
            this.lblBaglam.Location = new System.Drawing.Point(14, 66);
            this.lblBaglam.Name = "lblBaglam";
            this.lblBaglam.TabIndex = 3;
            this.lblBaglam.Text = "Her istekte gönderilecek en fazla &mesaj:";
            // 
            // nudBaglam
            // 
            this.nudBaglam.Location = new System.Drawing.Point(320, 63);
            this.nudBaglam.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.nudBaglam.Name = "nudBaglam";
            this.nudBaglam.Size = new System.Drawing.Size(100, 23);
            this.nudBaglam.TabIndex = 4;
            // 
            // lblBaglamAciklama
            // 
            this.lblBaglamAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblBaglamAciklama.AutoSize = true;
            this.lblBaglamAciklama.Location = new System.Drawing.Point(428, 66);
            this.lblBaglamAciklama.Name = "lblBaglamAciklama";
            this.lblBaglamAciklama.TabIndex = 5;
            this.lblBaglamAciklama.Text = "(0 = tüm geçmiş)";
            // 
            // lblBaglamBilgi
            // 
            this.lblBaglamBilgi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblBaglamBilgi.Location = new System.Drawing.Point(14, 94);
            this.lblBaglamBilgi.Name = "lblBaglamBilgi";
            this.lblBaglamBilgi.Size = new System.Drawing.Size(506, 30);
            this.lblBaglamBilgi.TabIndex = 6;
            this.lblBaglamBilgi.Text = "Geçmiş ne kadar uzun gönderilirse Claude o kadar çok şey hatırlar; token kullanımı da o kadar artar.";
            // 
            // btnAnahtariSil
            // 
            this.btnAnahtariSil.Location = new System.Drawing.Point(12, 436);
            this.btnAnahtariSil.Name = "btnAnahtariSil";
            this.btnAnahtariSil.Size = new System.Drawing.Size(170, 30);
            this.btnAnahtariSil.TabIndex = 2;
            this.btnAnahtariSil.Text = "Kayıtlı Anahtarı Si&l";
            this.btnAnahtariSil.UseVisualStyleBackColor = true;
            this.btnAnahtariSil.Click += new System.EventHandler(this.btnAnahtariSil_Click);
            // 
            // btnTamam
            // 
            this.btnTamam.Location = new System.Drawing.Point(362, 436);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new System.Drawing.Size(90, 30);
            this.btnTamam.TabIndex = 3;
            this.btnTamam.Text = "Tamam";
            this.btnTamam.UseVisualStyleBackColor = true;
            this.btnTamam.Click += new System.EventHandler(this.btnTamam_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(458, 436);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 30);
            this.btnIptal.TabIndex = 4;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = true;
            // 
            // AyarlarFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 476);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnTamam);
            this.Controls.Add(this.btnAnahtariSil);
            this.Controls.Add(this.grpYanit);
            this.Controls.Add(this.grpBaglanti);
            this.AcceptButton = this.btnTamam;
            this.CancelButton = this.btnIptal;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AyarlarFormu";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bağlantı ve Ayarlar";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AyarlarFormu_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.nudBaglam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaksToken)).EndInit();
            this.grpBaglanti.ResumeLayout(false);
            this.grpBaglanti.PerformLayout();
            this.grpYanit.ResumeLayout(false);
            this.grpYanit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBaglanti;
        private System.Windows.Forms.Label lblAnahtar;
        private System.Windows.Forms.TextBox txtAnahtar;
        private System.Windows.Forms.CheckBox chkGoster;
        private System.Windows.Forms.Label lblKaynak;
        private System.Windows.Forms.Label lblCalismaAlani;
        private System.Windows.Forms.TextBox txtCalismaAlani;
        private System.Windows.Forms.Button btnSina;
        private System.Windows.Forms.Label lblSinama;
        private System.Windows.Forms.Label lblGuvenlik;
        private System.Windows.Forms.GroupBox grpYanit;
        private System.Windows.Forms.Label lblMaksToken;
        private System.Windows.Forms.NumericUpDown nudMaksToken;
        private System.Windows.Forms.Label lblMaksAciklama;
        private System.Windows.Forms.Label lblBaglam;
        private System.Windows.Forms.NumericUpDown nudBaglam;
        private System.Windows.Forms.Label lblBaglamAciklama;
        private System.Windows.Forms.Label lblBaglamBilgi;
        private System.Windows.Forms.Button btnAnahtariSil;
        private System.Windows.Forms.Button btnTamam;
        private System.Windows.Forms.Button btnIptal;
    }
}
