namespace YMH219_Chatbot.Arayuz
{
    partial class AnaForm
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
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYeniSohbet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAc = new System.Windows.Forms.ToolStripMenuItem();
            this.ayrac1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFarkliKaydet = new System.Windows.Forms.ToolStripMenuItem();
            this.ayrac2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSohbet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGonder = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDurdur = new System.Windows.Forms.ToolStripMenuItem();
            this.ayrac3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuGecmisiTemizle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAyarlar = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaglantiAyarlari = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRol = new System.Windows.Forms.ToolStripMenuItem();
            this.ayrac4 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuModelleriYenile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKomutlar = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHakkinda = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsbYeni = new System.Windows.Forms.ToolStripButton();
            this.tsbAc = new System.Windows.Forms.ToolStripButton();
            this.tsbKaydet = new System.Windows.Forms.ToolStripButton();
            this.tsAyrac1 = new System.Windows.Forms.ToolStripSeparator();
            this.tslModel = new System.Windows.Forms.ToolStripLabel();
            this.tscModel = new System.Windows.Forms.ToolStripComboBox();
            this.tsAyrac2 = new System.Windows.Forms.ToolStripSeparator();
            this.tslRol = new System.Windows.Forms.ToolStripLabel();
            this.tscRol = new System.Windows.Forms.ToolStripComboBox();
            this.tsAyrac3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbTemizle = new System.Windows.Forms.ToolStripButton();
            this.tsbDurdur = new System.Windows.Forms.ToolStripButton();
            this.splitAna = new System.Windows.Forms.SplitContainer();
            this.splitSohbet = new System.Windows.Forms.SplitContainer();
            this.grpSohbet = new System.Windows.Forms.GroupBox();
            this.sohbetGorunumu = new YMH219_Chatbot.Arayuz.Denetimler.SohbetGorunumu();
            this.grpMesaj = new System.Windows.Forms.GroupBox();
            this.txtMesaj = new YMH219_Chatbot.Arayuz.Denetimler.MesajKutusu();
            this.pnlDugmeler = new System.Windows.Forms.Panel();
            this.btnGonder = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.grpOturum = new System.Windows.Forms.GroupBox();
            this.lvOturum = new System.Windows.Forms.ListView();
            this.colBilgi = new System.Windows.Forms.ColumnHeader();
            this.colDeger = new System.Windows.Forms.ColumnHeader();
            this.grpTalimat = new System.Windows.Forms.GroupBox();
            this.txtTalimat = new System.Windows.Forms.TextBox();
            this.pnlTalimatAlt = new System.Windows.Forms.Panel();
            this.btnTalimatDuzenle = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.pbIlerleme = new System.Windows.Forms.ToolStripProgressBar();
            this.lblToken = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblAnahtar = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAna)).BeginInit();
            this.splitAna.Panel1.SuspendLayout();
            this.splitAna.Panel2.SuspendLayout();
            this.splitAna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitSohbet)).BeginInit();
            this.splitSohbet.Panel1.SuspendLayout();
            this.splitSohbet.Panel2.SuspendLayout();
            this.splitSohbet.SuspendLayout();
            this.grpSohbet.SuspendLayout();
            this.grpMesaj.SuspendLayout();
            this.pnlDugmeler.SuspendLayout();
            this.grpOturum.SuspendLayout();
            this.grpTalimat.SuspendLayout();
            this.pnlTalimatAlt.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDosya,
            this.mnuSohbet,
            this.mnuAyarlar,
            this.mnuYardim});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1100, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // mnuDosya
            // 
            this.mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuYeniSohbet,
            this.mnuAc,
            this.ayrac1,
            this.mnuKaydet,
            this.mnuFarkliKaydet,
            this.ayrac2,
            this.mnuCikis});
            this.mnuDosya.Name = "mnuDosya";
            this.mnuDosya.Size = new System.Drawing.Size(240, 22);
            this.mnuDosya.Text = "&Dosya";
            // 
            // mnuYeniSohbet
            // 
            this.mnuYeniSohbet.Name = "mnuYeniSohbet";
            this.mnuYeniSohbet.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N));
            this.mnuYeniSohbet.Size = new System.Drawing.Size(240, 22);
            this.mnuYeniSohbet.Text = "&Yeni Sohbet";
            this.mnuYeniSohbet.Click += new System.EventHandler(this.mnuYeniSohbet_Click);
            // 
            // mnuAc
            // 
            this.mnuAc.Name = "mnuAc";
            this.mnuAc.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O));
            this.mnuAc.Size = new System.Drawing.Size(240, 22);
            this.mnuAc.Text = "Sohbet &Aç…";
            this.mnuAc.Click += new System.EventHandler(this.mnuAc_Click);
            // 
            // ayrac1
            // 
            this.ayrac1.Name = "ayrac1";
            this.ayrac1.Size = new System.Drawing.Size(237, 6);
            // 
            // mnuKaydet
            // 
            this.mnuKaydet.Name = "mnuKaydet";
            this.mnuKaydet.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S));
            this.mnuKaydet.Size = new System.Drawing.Size(240, 22);
            this.mnuKaydet.Text = "&Kaydet";
            this.mnuKaydet.Enabled = false;
            this.mnuKaydet.Click += new System.EventHandler(this.mnuKaydet_Click);
            // 
            // mnuFarkliKaydet
            // 
            this.mnuFarkliKaydet.Name = "mnuFarkliKaydet";
            this.mnuFarkliKaydet.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.S));
            this.mnuFarkliKaydet.Size = new System.Drawing.Size(240, 22);
            this.mnuFarkliKaydet.Text = "&Farklı Kaydet…";
            this.mnuFarkliKaydet.Enabled = false;
            this.mnuFarkliKaydet.Click += new System.EventHandler(this.mnuFarkliKaydet_Click);
            // 
            // ayrac2
            // 
            this.ayrac2.Name = "ayrac2";
            this.ayrac2.Size = new System.Drawing.Size(237, 6);
            // 
            // mnuCikis
            // 
            this.mnuCikis.Name = "mnuCikis";
            this.mnuCikis.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4));
            this.mnuCikis.Size = new System.Drawing.Size(240, 22);
            this.mnuCikis.Text = "Çı&kış";
            this.mnuCikis.Click += new System.EventHandler(this.mnuCikis_Click);
            // 
            // mnuSohbet
            // 
            this.mnuSohbet.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGonder,
            this.mnuDurdur,
            this.ayrac3,
            this.mnuGecmisiTemizle});
            this.mnuSohbet.Name = "mnuSohbet";
            this.mnuSohbet.Size = new System.Drawing.Size(240, 22);
            this.mnuSohbet.Text = "&Sohbet";
            // 
            // mnuGonder
            // 
            this.mnuGonder.Name = "mnuGonder";
            this.mnuGonder.Size = new System.Drawing.Size(240, 22);
            this.mnuGonder.Text = "&Gönder";
            this.mnuGonder.ShortcutKeyDisplayString = "Enter";
            this.mnuGonder.Click += new System.EventHandler(this.Gonder_Click);
            // 
            // mnuDurdur
            // 
            this.mnuDurdur.Name = "mnuDurdur";
            this.mnuDurdur.Size = new System.Drawing.Size(240, 22);
            this.mnuDurdur.Text = "&Durdur";
            this.mnuDurdur.Enabled = false;
            this.mnuDurdur.ShortcutKeyDisplayString = "Esc";
            this.mnuDurdur.Click += new System.EventHandler(this.Durdur_Click);
            // 
            // ayrac3
            // 
            this.ayrac3.Name = "ayrac3";
            this.ayrac3.Size = new System.Drawing.Size(237, 6);
            // 
            // mnuGecmisiTemizle
            // 
            this.mnuGecmisiTemizle.Name = "mnuGecmisiTemizle";
            this.mnuGecmisiTemizle.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L));
            this.mnuGecmisiTemizle.Size = new System.Drawing.Size(240, 22);
            this.mnuGecmisiTemizle.Text = "Geçmişi &Temizle";
            this.mnuGecmisiTemizle.Enabled = false;
            this.mnuGecmisiTemizle.Click += new System.EventHandler(this.GecmisiTemizle_Click);
            // 
            // mnuAyarlar
            // 
            this.mnuAyarlar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBaglantiAyarlari,
            this.mnuRol,
            this.ayrac4,
            this.mnuModelleriYenile});
            this.mnuAyarlar.Name = "mnuAyarlar";
            this.mnuAyarlar.Size = new System.Drawing.Size(240, 22);
            this.mnuAyarlar.Text = "&Ayarlar";
            // 
            // mnuBaglantiAyarlari
            // 
            this.mnuBaglantiAyarlari.Name = "mnuBaglantiAyarlari";
            this.mnuBaglantiAyarlari.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.F2));
            this.mnuBaglantiAyarlari.Size = new System.Drawing.Size(240, 22);
            this.mnuBaglantiAyarlari.Text = "&Bağlantı ve Ayarlar…";
            this.mnuBaglantiAyarlari.Click += new System.EventHandler(this.Ayarlar_Click);
            // 
            // mnuRol
            // 
            this.mnuRol.Name = "mnuRol";
            this.mnuRol.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R));
            this.mnuRol.Size = new System.Drawing.Size(240, 22);
            this.mnuRol.Text = "&Rol ve Sistem Talimatı…";
            this.mnuRol.Click += new System.EventHandler(this.RolDuzenle_Click);
            // 
            // ayrac4
            // 
            this.ayrac4.Name = "ayrac4";
            this.ayrac4.Size = new System.Drawing.Size(237, 6);
            // 
            // mnuModelleriYenile
            // 
            this.mnuModelleriYenile.Name = "mnuModelleriYenile";
            this.mnuModelleriYenile.Size = new System.Drawing.Size(240, 22);
            this.mnuModelleriYenile.Text = "&Model Listesini Yenile";
            this.mnuModelleriYenile.Click += new System.EventHandler(this.mnuModelleriYenile_Click);
            // 
            // mnuYardim
            // 
            this.mnuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKomutlar,
            this.mnuHakkinda});
            this.mnuYardim.Name = "mnuYardim";
            this.mnuYardim.Size = new System.Drawing.Size(240, 22);
            this.mnuYardim.Text = "&Yardım";
            // 
            // mnuKomutlar
            // 
            this.mnuKomutlar.Name = "mnuKomutlar";
            this.mnuKomutlar.Size = new System.Drawing.Size(240, 22);
            this.mnuKomutlar.Text = "&Komutlar ve Kısayollar";
            this.mnuKomutlar.Click += new System.EventHandler(this.mnuKomutlar_Click);
            // 
            // mnuHakkinda
            // 
            this.mnuHakkinda.Name = "mnuHakkinda";
            this.mnuHakkinda.ShortcutKeys = ((System.Windows.Forms.Keys)(System.Windows.Forms.Keys.F1));
            this.mnuHakkinda.Size = new System.Drawing.Size(240, 22);
            this.mnuHakkinda.Text = "&Hakkında…";
            this.mnuHakkinda.Click += new System.EventHandler(this.mnuHakkinda_Click);
            // 
            // toolStrip
            // 
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbYeni,
            this.tsbAc,
            this.tsbKaydet,
            this.tsAyrac1,
            this.tslModel,
            this.tscModel,
            this.tsAyrac2,
            this.tslRol,
            this.tscRol,
            this.tsAyrac3,
            this.tsbTemizle,
            this.tsbDurdur});
            this.toolStrip.Location = new System.Drawing.Point(0, 24);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1100, 25);
            this.toolStrip.TabIndex = 1;
            this.toolStrip.Text = "toolStrip";
            // 
            // tsbYeni
            // 
            this.tsbYeni.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbYeni.Name = "tsbYeni";
            this.tsbYeni.Size = new System.Drawing.Size(80, 22);
            this.tsbYeni.Text = "Yeni Sohbet";
            this.tsbYeni.ToolTipText = "Yeni bir sohbet başlatır (Ctrl+N)";
            this.tsbYeni.Click += new System.EventHandler(this.mnuYeniSohbet_Click);
            // 
            // tsbAc
            // 
            this.tsbAc.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAc.Name = "tsbAc";
            this.tsbAc.Size = new System.Drawing.Size(80, 22);
            this.tsbAc.Text = "Aç";
            this.tsbAc.ToolTipText = "Kaydedilmiş bir sohbeti açar (Ctrl+O)";
            this.tsbAc.Click += new System.EventHandler(this.mnuAc_Click);
            // 
            // tsbKaydet
            // 
            this.tsbKaydet.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbKaydet.Name = "tsbKaydet";
            this.tsbKaydet.Size = new System.Drawing.Size(80, 22);
            this.tsbKaydet.Text = "Kaydet";
            this.tsbKaydet.Enabled = false;
            this.tsbKaydet.ToolTipText = "Sohbeti JSON dosyasına kaydeder (Ctrl+S)";
            this.tsbKaydet.Click += new System.EventHandler(this.mnuKaydet_Click);
            // 
            // tsAyrac1
            // 
            this.tsAyrac1.Name = "tsAyrac1";
            this.tsAyrac1.Size = new System.Drawing.Size(6, 25);
            // 
            // tslModel
            // 
            this.tslModel.Name = "tslModel";
            this.tslModel.Size = new System.Drawing.Size(44, 22);
            this.tslModel.Text = "Model:";
            // 
            // tscModel
            // 
            this.tscModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscModel.DropDownWidth = 310;
            this.tscModel.Name = "tscModel";
            this.tscModel.Size = new System.Drawing.Size(270, 25);
            this.tscModel.ToolTipText = "Yanıtları üretecek Claude modeli";
            this.tscModel.SelectedIndexChanged += new System.EventHandler(this.tscModel_SelectedIndexChanged);
            // 
            // tsAyrac2
            // 
            this.tsAyrac2.Name = "tsAyrac2";
            this.tsAyrac2.Size = new System.Drawing.Size(6, 25);
            // 
            // tslRol
            // 
            this.tslRol.Name = "tslRol";
            this.tslRol.Size = new System.Drawing.Size(44, 22);
            this.tslRol.Text = "Rol:";
            // 
            // tscRol
            // 
            this.tscRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscRol.DropDownWidth = 230;
            this.tscRol.Name = "tscRol";
            this.tscRol.Size = new System.Drawing.Size(190, 25);
            this.tscRol.ToolTipText = "Botun rolü (sistem talimatı)";
            this.tscRol.SelectedIndexChanged += new System.EventHandler(this.tscRol_SelectedIndexChanged);
            // 
            // tsAyrac3
            // 
            this.tsAyrac3.Name = "tsAyrac3";
            this.tsAyrac3.Size = new System.Drawing.Size(6, 25);
            // 
            // tsbTemizle
            // 
            this.tsbTemizle.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbTemizle.Name = "tsbTemizle";
            this.tsbTemizle.Size = new System.Drawing.Size(80, 22);
            this.tsbTemizle.Text = "Geçmişi Temizle";
            this.tsbTemizle.Enabled = false;
            this.tsbTemizle.ToolTipText = "Geçmişi siler; Claude önceki mesajları unutur (Ctrl+L)";
            this.tsbTemizle.Click += new System.EventHandler(this.GecmisiTemizle_Click);
            // 
            // tsbDurdur
            // 
            this.tsbDurdur.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDurdur.Name = "tsbDurdur";
            this.tsbDurdur.Size = new System.Drawing.Size(80, 22);
            this.tsbDurdur.Text = "Durdur";
            this.tsbDurdur.Enabled = false;
            this.tsbDurdur.ToolTipText = "Gelmekte olan yanıtı durdurur (Esc)";
            this.tsbDurdur.Click += new System.EventHandler(this.Durdur_Click);
            // 
            // splitAna
            // 
            this.splitAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitAna.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitAna.Location = new System.Drawing.Point(0, 49);
            this.splitAna.Name = "splitAna";
            // 
            // splitAna.Panel1
            // 
            this.splitAna.Panel1.Controls.Add(this.splitSohbet);
            this.splitAna.Panel1MinSize = 420;
            // 
            // splitAna.Panel2
            // 
            this.splitAna.Panel2.Controls.Add(this.grpTalimat);
            this.splitAna.Panel2.Controls.Add(this.grpOturum);
            this.splitAna.Panel2MinSize = 240;
            this.splitAna.Size = new System.Drawing.Size(1100, 649);
            this.splitAna.SplitterDistance = 768;
            this.splitAna.TabIndex = 2;
            // 
            // splitSohbet
            // 
            this.splitSohbet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitSohbet.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitSohbet.Location = new System.Drawing.Point(0, 0);
            this.splitSohbet.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitSohbet.Name = "splitSohbet";
            // 
            // splitSohbet.Panel1
            // 
            this.splitSohbet.Panel1.Controls.Add(this.grpSohbet);
            // 
            // splitSohbet.Panel2
            // 
            this.splitSohbet.Panel2.Controls.Add(this.grpMesaj);
            this.splitSohbet.Panel2MinSize = 110;
            this.splitSohbet.Size = new System.Drawing.Size(768, 649);
            this.splitSohbet.SplitterDistance = 497;
            this.splitSohbet.TabIndex = 0;
            // 
            // grpSohbet
            // 
            this.grpSohbet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSohbet.Controls.Add(this.sohbetGorunumu);
            this.grpSohbet.Location = new System.Drawing.Point(0, 0);
            this.grpSohbet.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.grpSohbet.Name = "grpSohbet";
            this.grpSohbet.Size = new System.Drawing.Size(768, 497);
            this.grpSohbet.TabIndex = 0;
            this.grpSohbet.TabStop = false;
            this.grpSohbet.Text = "Sohbet";
            // 
            // sohbetGorunumu
            // 
            this.sohbetGorunumu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sohbetGorunumu.Location = new System.Drawing.Point(8, 20);
            this.sohbetGorunumu.Name = "sohbetGorunumu";
            this.sohbetGorunumu.Size = new System.Drawing.Size(752, 469);
            this.sohbetGorunumu.TabIndex = 0;
            this.sohbetGorunumu.Text = "";
            // 
            // grpMesaj
            // 
            this.grpMesaj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMesaj.Controls.Add(this.txtMesaj);
            this.grpMesaj.Controls.Add(this.pnlDugmeler);
            this.grpMesaj.Controls.Add(this.lblIpucu);
            this.grpMesaj.Location = new System.Drawing.Point(0, 0);
            this.grpMesaj.Padding = new System.Windows.Forms.Padding(8, 4, 8, 6);
            this.grpMesaj.Name = "grpMesaj";
            this.grpMesaj.Size = new System.Drawing.Size(768, 148);
            this.grpMesaj.TabIndex = 0;
            this.grpMesaj.TabStop = false;
            this.grpMesaj.Text = "Mesajınız";
            // 
            // txtMesaj
            // 
            this.txtMesaj.PlaceholderText = "Mesajınızı yazın… (Enter: gönder, Shift+Enter: yeni satır)";
            this.txtMesaj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMesaj.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMesaj.Location = new System.Drawing.Point(8, 20);
            this.txtMesaj.Name = "txtMesaj";
            this.txtMesaj.Size = new System.Drawing.Size(634, 102);
            this.txtMesaj.TabIndex = 0;
            // 
            // pnlDugmeler
            // 
            this.pnlDugmeler.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDugmeler.Controls.Add(this.btnDurdur);
            this.pnlDugmeler.Controls.Add(this.btnGonder);
            this.pnlDugmeler.Location = new System.Drawing.Point(642, 20);
            this.pnlDugmeler.Name = "pnlDugmeler";
            this.pnlDugmeler.Size = new System.Drawing.Size(118, 102);
            this.pnlDugmeler.TabIndex = 1;
            // 
            // btnGonder
            // 
            this.btnGonder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGonder.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnGonder.Location = new System.Drawing.Point(8, 0);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(110, 40);
            this.btnGonder.TabIndex = 0;
            this.btnGonder.Text = "&Gönder";
            this.btnGonder.UseVisualStyleBackColor = true;
            this.btnGonder.Click += new System.EventHandler(this.Gonder_Click);
            // 
            // btnDurdur
            // 
            this.btnDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDurdur.Location = new System.Drawing.Point(8, 46);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(110, 30);
            this.btnDurdur.TabIndex = 1;
            this.btnDurdur.Text = "&Durdur";
            this.btnDurdur.UseVisualStyleBackColor = true;
            this.btnDurdur.Enabled = false;
            this.btnDurdur.Click += new System.EventHandler(this.Durdur_Click);
            // 
            // lblIpucu
            // 
            this.lblIpucu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblIpucu.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblIpucu.Location = new System.Drawing.Point(8, 122);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(752, 20);
            this.lblIpucu.TabIndex = 2;
            this.lblIpucu.Text = "Enter: gönder · Shift+Enter: yeni satır · Esc: durdur · /yardim: komutlar";
            this.lblIpucu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpOturum
            // 
            this.grpOturum.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpOturum.Controls.Add(this.lvOturum);
            this.grpOturum.Location = new System.Drawing.Point(0, 0);
            this.grpOturum.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.grpOturum.Name = "grpOturum";
            this.grpOturum.Size = new System.Drawing.Size(328, 268);
            this.grpOturum.TabIndex = 0;
            this.grpOturum.TabStop = false;
            this.grpOturum.Text = "Oturum";
            // 
            // lvOturum
            // 
            this.lvOturum.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colBilgi,
            this.colDeger});
            this.lvOturum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvOturum.FullRowSelect = true;
            this.lvOturum.GridLines = true;
            this.lvOturum.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvOturum.Location = new System.Drawing.Point(8, 20);
            this.lvOturum.MultiSelect = false;
            this.lvOturum.Name = "lvOturum";
            this.lvOturum.Size = new System.Drawing.Size(312, 240);
            this.lvOturum.TabIndex = 0;
            this.lvOturum.TabStop = false;
            this.lvOturum.UseCompatibleStateImageBehavior = false;
            this.lvOturum.View = System.Windows.Forms.View.Details;
            // 
            // colBilgi
            // 
            this.colBilgi.Text = "Bilgi";
            this.colBilgi.Width = 118;
            // 
            // colDeger
            // 
            this.colDeger.Text = "Değer";
            this.colDeger.Width = 186;
            // 
            // grpTalimat
            // 
            this.grpTalimat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTalimat.Controls.Add(this.txtTalimat);
            this.grpTalimat.Controls.Add(this.pnlTalimatAlt);
            this.grpTalimat.Location = new System.Drawing.Point(0, 268);
            this.grpTalimat.Padding = new System.Windows.Forms.Padding(8, 4, 8, 6);
            this.grpTalimat.Name = "grpTalimat";
            this.grpTalimat.Size = new System.Drawing.Size(328, 381);
            this.grpTalimat.TabIndex = 1;
            this.grpTalimat.TabStop = false;
            this.grpTalimat.Text = "Sistem talimatı";
            // 
            // txtTalimat
            // 
            this.txtTalimat.BackColor = System.Drawing.SystemColors.Window;
            this.txtTalimat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTalimat.Location = new System.Drawing.Point(8, 20);
            this.txtTalimat.Multiline = true;
            this.txtTalimat.ReadOnly = true;
            this.txtTalimat.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTalimat.Name = "txtTalimat";
            this.txtTalimat.Size = new System.Drawing.Size(312, 317);
            this.txtTalimat.TabIndex = 0;
            this.txtTalimat.TabStop = false;
            // 
            // pnlTalimatAlt
            // 
            this.pnlTalimatAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTalimatAlt.Controls.Add(this.btnTalimatDuzenle);
            this.pnlTalimatAlt.Location = new System.Drawing.Point(8, 337);
            this.pnlTalimatAlt.Name = "pnlTalimatAlt";
            this.pnlTalimatAlt.Size = new System.Drawing.Size(312, 38);
            this.pnlTalimatAlt.TabIndex = 1;
            // 
            // btnTalimatDuzenle
            // 
            this.btnTalimatDuzenle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTalimatDuzenle.Location = new System.Drawing.Point(162, 8);
            this.btnTalimatDuzenle.Name = "btnTalimatDuzenle";
            this.btnTalimatDuzenle.Size = new System.Drawing.Size(150, 28);
            this.btnTalimatDuzenle.TabIndex = 0;
            this.btnTalimatDuzenle.Text = "Rolü De&ğiştir…";
            this.btnTalimatDuzenle.UseVisualStyleBackColor = true;
            this.btnTalimatDuzenle.Click += new System.EventHandler(this.RolDuzenle_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum,
            this.pbIlerleme,
            this.lblToken,
            this.lblAnahtar});
            this.statusStrip.Location = new System.Drawing.Point(0, 698);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1100, 22);
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Text = "statusStrip";
            // 
            // lblDurum
            // 
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(700, 17);
            this.lblDurum.Spring = true;
            this.lblDurum.Text = "Hazır";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pbIlerleme
            // 
            this.pbIlerleme.MarqueeAnimationSpeed = 30;
            this.pbIlerleme.Name = "pbIlerleme";
            this.pbIlerleme.Size = new System.Drawing.Size(110, 16);
            this.pbIlerleme.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pbIlerleme.Visible = false;
            // 
            // lblToken
            // 
            this.lblToken.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblToken.Name = "lblToken";
            this.lblToken.Size = new System.Drawing.Size(130, 17);
            this.lblToken.Text = "Toplam: 0 token";
            // 
            // lblAnahtar
            // 
            this.lblAnahtar.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblAnahtar.Name = "lblAnahtar";
            this.lblAnahtar.Size = new System.Drawing.Size(150, 17);
            this.lblAnahtar.Text = "API anahtarı: —";
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 720);
            this.Controls.Add(this.splitAna);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(860, 600);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 Chatbot";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AnaForm_FormClosing);
            this.Shown += new System.EventHandler(this.AnaForm_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AnaForm_KeyDown);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.splitAna.Panel1.ResumeLayout(false);
            this.splitAna.Panel1.PerformLayout();
            this.splitAna.Panel2.ResumeLayout(false);
            this.splitAna.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAna)).EndInit();
            this.splitAna.ResumeLayout(false);
            this.splitSohbet.Panel1.ResumeLayout(false);
            this.splitSohbet.Panel1.PerformLayout();
            this.splitSohbet.Panel2.ResumeLayout(false);
            this.splitSohbet.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitSohbet)).EndInit();
            this.splitSohbet.ResumeLayout(false);
            this.grpSohbet.ResumeLayout(false);
            this.grpSohbet.PerformLayout();
            this.grpMesaj.ResumeLayout(false);
            this.grpMesaj.PerformLayout();
            this.pnlDugmeler.ResumeLayout(false);
            this.pnlDugmeler.PerformLayout();
            this.grpOturum.ResumeLayout(false);
            this.grpOturum.PerformLayout();
            this.grpTalimat.ResumeLayout(false);
            this.grpTalimat.PerformLayout();
            this.pnlTalimatAlt.ResumeLayout(false);
            this.pnlTalimatAlt.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuDosya;
        private System.Windows.Forms.ToolStripMenuItem mnuYeniSohbet;
        private System.Windows.Forms.ToolStripMenuItem mnuAc;
        private System.Windows.Forms.ToolStripSeparator ayrac1;
        private System.Windows.Forms.ToolStripMenuItem mnuKaydet;
        private System.Windows.Forms.ToolStripMenuItem mnuFarkliKaydet;
        private System.Windows.Forms.ToolStripSeparator ayrac2;
        private System.Windows.Forms.ToolStripMenuItem mnuCikis;
        private System.Windows.Forms.ToolStripMenuItem mnuSohbet;
        private System.Windows.Forms.ToolStripMenuItem mnuGonder;
        private System.Windows.Forms.ToolStripMenuItem mnuDurdur;
        private System.Windows.Forms.ToolStripSeparator ayrac3;
        private System.Windows.Forms.ToolStripMenuItem mnuGecmisiTemizle;
        private System.Windows.Forms.ToolStripMenuItem mnuAyarlar;
        private System.Windows.Forms.ToolStripMenuItem mnuBaglantiAyarlari;
        private System.Windows.Forms.ToolStripMenuItem mnuRol;
        private System.Windows.Forms.ToolStripSeparator ayrac4;
        private System.Windows.Forms.ToolStripMenuItem mnuModelleriYenile;
        private System.Windows.Forms.ToolStripMenuItem mnuYardim;
        private System.Windows.Forms.ToolStripMenuItem mnuKomutlar;
        private System.Windows.Forms.ToolStripMenuItem mnuHakkinda;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton tsbYeni;
        private System.Windows.Forms.ToolStripButton tsbAc;
        private System.Windows.Forms.ToolStripButton tsbKaydet;
        private System.Windows.Forms.ToolStripSeparator tsAyrac1;
        private System.Windows.Forms.ToolStripLabel tslModel;
        private System.Windows.Forms.ToolStripComboBox tscModel;
        private System.Windows.Forms.ToolStripSeparator tsAyrac2;
        private System.Windows.Forms.ToolStripLabel tslRol;
        private System.Windows.Forms.ToolStripComboBox tscRol;
        private System.Windows.Forms.ToolStripSeparator tsAyrac3;
        private System.Windows.Forms.ToolStripButton tsbTemizle;
        private System.Windows.Forms.ToolStripButton tsbDurdur;
        private System.Windows.Forms.SplitContainer splitAna;
        private System.Windows.Forms.SplitContainer splitSohbet;
        private System.Windows.Forms.GroupBox grpSohbet;
        private YMH219_Chatbot.Arayuz.Denetimler.SohbetGorunumu sohbetGorunumu;
        private System.Windows.Forms.GroupBox grpMesaj;
        private YMH219_Chatbot.Arayuz.Denetimler.MesajKutusu txtMesaj;
        private System.Windows.Forms.Panel pnlDugmeler;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Label lblIpucu;
        private System.Windows.Forms.GroupBox grpOturum;
        private System.Windows.Forms.ListView lvOturum;
        private System.Windows.Forms.ColumnHeader colBilgi;
        private System.Windows.Forms.ColumnHeader colDeger;
        private System.Windows.Forms.GroupBox grpTalimat;
        private System.Windows.Forms.TextBox txtTalimat;
        private System.Windows.Forms.Panel pnlTalimatAlt;
        private System.Windows.Forms.Button btnTalimatDuzenle;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
        private System.Windows.Forms.ToolStripProgressBar pbIlerleme;
        private System.Windows.Forms.ToolStripStatusLabel lblToken;
        private System.Windows.Forms.ToolStripStatusLabel lblAnahtar;
    }
}
