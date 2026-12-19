namespace YMH219_Chatbot.Arayuz
{
    partial class SistemTalimatiFormu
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
            this.lblSablon = new System.Windows.Forms.Label();
            this.cmbSablon = new System.Windows.Forms.ComboBox();
            this.lblTalimat = new System.Windows.Forms.Label();
            this.txtTalimat = new System.Windows.Forms.TextBox();
            this.lblKarakter = new System.Windows.Forms.Label();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.btnTamam = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSablon
            // 
            this.lblSablon.AutoSize = true;
            this.lblSablon.Location = new System.Drawing.Point(12, 16);
            this.lblSablon.Name = "lblSablon";
            this.lblSablon.TabIndex = 0;
            this.lblSablon.Text = "&Hazır rol:";
            // 
            // cmbSablon
            // 
            this.cmbSablon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSablon.FormattingEnabled = true;
            this.cmbSablon.Location = new System.Drawing.Point(84, 12);
            this.cmbSablon.Name = "cmbSablon";
            this.cmbSablon.Size = new System.Drawing.Size(300, 23);
            this.cmbSablon.TabIndex = 1;
            this.cmbSablon.SelectedIndexChanged += new System.EventHandler(this.cmbSablon_SelectedIndexChanged);
            // 
            // lblTalimat
            // 
            this.lblTalimat.AutoSize = true;
            this.lblTalimat.Location = new System.Drawing.Point(12, 48);
            this.lblTalimat.Name = "lblTalimat";
            this.lblTalimat.TabIndex = 2;
            this.lblTalimat.Text = "&Sistem talimatı (her istekte Claude'a \"system\" alanında gönderilir):";
            // 
            // txtTalimat
            // 
            this.txtTalimat.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTalimat.AcceptsReturn = true;
            this.txtTalimat.Location = new System.Drawing.Point(12, 68);
            this.txtTalimat.Multiline = true;
            this.txtTalimat.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTalimat.Name = "txtTalimat";
            this.txtTalimat.Size = new System.Drawing.Size(556, 288);
            this.txtTalimat.TabIndex = 3;
            this.txtTalimat.TextChanged += new System.EventHandler(this.txtTalimat_TextChanged);
            // 
            // lblKarakter
            // 
            this.lblKarakter.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblKarakter.Location = new System.Drawing.Point(12, 360);
            this.lblKarakter.Name = "lblKarakter";
            this.lblKarakter.Size = new System.Drawing.Size(200, 18);
            this.lblKarakter.TabIndex = 4;
            this.lblKarakter.Text = "0 karakter";
            // 
            // lblBilgi
            // 
            this.lblBilgi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblBilgi.Location = new System.Drawing.Point(12, 380);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(556, 18);
            this.lblBilgi.TabIndex = 5;
            this.lblBilgi.Text = "Yeni talimat sonraki mesajlardan itibaren geçerli olur; sohbet geçmişi silinmez.";
            // 
            // btnTamam
            // 
            this.btnTamam.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnTamam.Location = new System.Drawing.Point(382, 406);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new System.Drawing.Size(90, 28);
            this.btnTamam.TabIndex = 6;
            this.btnTamam.Text = "Tamam";
            this.btnTamam.UseVisualStyleBackColor = true;
            // 
            // btnIptal
            // 
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(478, 406);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(90, 28);
            this.btnIptal.TabIndex = 7;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = true;
            // 
            // SistemTalimatiFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 444);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnTamam);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.lblKarakter);
            this.Controls.Add(this.txtTalimat);
            this.Controls.Add(this.lblTalimat);
            this.Controls.Add(this.cmbSablon);
            this.Controls.Add(this.lblSablon);
            this.AcceptButton = this.btnTamam;
            this.CancelButton = this.btnIptal;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SistemTalimatiFormu";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Rol ve Sistem Talimatı";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSablon;
        private System.Windows.Forms.ComboBox cmbSablon;
        private System.Windows.Forms.Label lblTalimat;
        private System.Windows.Forms.TextBox txtTalimat;
        private System.Windows.Forms.Label lblKarakter;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Button btnTamam;
        private System.Windows.Forms.Button btnIptal;
    }
}
