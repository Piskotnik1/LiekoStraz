namespace LiekoStraz
{
    partial class Form1
    {
        /// <summary>
        /// Kontajner pre komponenty bez vizuálnej podoby (Timer, NotifyIcon, ErrorProvider...).
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvoľní všetky použité prostriedky pri zatvorení okna.
        /// </summary>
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
        /// Rozloženie okna – túto metódu upravuje návrhár vo Visual Studiu.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuSubor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTlac = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUkazkove = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOddelovac = new System.Windows.Forms.ToolStripSeparator();
            this.mnuKoniec = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPomoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOAplikacii = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlBocny = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblLogoPod = new System.Windows.Forms.Label();
            this.btnNavDnes = new System.Windows.Forms.Button();
            this.btnNavLieky = new System.Windows.Forms.Button();
            this.btnNavHistoria = new System.Windows.Forms.Button();
            this.btnNavPacient = new System.Windows.Forms.Button();
            this.pnlKruh = new System.Windows.Forms.Panel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDnes = new System.Windows.Forms.TabPage();
            this.kartaDnes = new LiekoStraz.Karta();
            this.lblPozdrav = new System.Windows.Forms.Label();
            this.lblDalsia = new System.Windows.Forms.Label();
            this.lblDnesPercent = new System.Windows.Forms.Label();
            this.lblDnesPercentPopis = new System.Windows.Forms.Label();
            this.kartaPlan = new LiekoStraz.Karta();
            this.lvDnes = new System.Windows.Forms.ListView();
            this.colCas = new System.Windows.Forms.ColumnHeader();
            this.colLiek = new System.Windows.Forms.ColumnHeader();
            this.colDavka = new System.Windows.Forms.ColumnHeader();
            this.colPokyn = new System.Windows.Forms.ColumnHeader();
            this.colStav = new System.Windows.Forms.ColumnHeader();
            this.lblDnesInfo = new System.Windows.Forms.Label();
            this.tabLieky = new System.Windows.Forms.TabPage();
            this.kartaLiek = new LiekoStraz.Karta();
            this.lblNazov = new System.Windows.Forms.Label();
            this.txtNazov = new System.Windows.Forms.TextBox();
            this.lblLatka = new System.Windows.Forms.Label();
            this.cmbLatka = new System.Windows.Forms.ComboBox();
            this.lblSila = new System.Windows.Forms.Label();
            this.numSila = new System.Windows.Forms.NumericUpDown();
            this.lblTablety = new System.Windows.Forms.Label();
            this.numTablety = new System.Windows.Forms.NumericUpDown();
            this.lblCasy = new System.Windows.Forms.Label();
            this.dtpCas = new System.Windows.Forms.DateTimePicker();
            this.btnPridatCas = new System.Windows.Forms.Button();
            this.btnOdobratCas = new System.Windows.Forms.Button();
            this.lstCasy = new System.Windows.Forms.ListBox();
            this.lblDni = new System.Windows.Forms.Label();
            this.clbDni = new System.Windows.Forms.CheckedListBox();
            this.lblJedlo = new System.Windows.Forms.Label();
            this.rbKedykolvek = new System.Windows.Forms.RadioButton();
            this.rbNalacno = new System.Windows.Forms.RadioButton();
            this.rbPredJedlom = new System.Windows.Forms.RadioButton();
            this.rbSJedlom = new System.Windows.Forms.RadioButton();
            this.lblZasoba = new System.Windows.Forms.Label();
            this.numZasoba = new System.Windows.Forms.NumericUpDown();
            this.lblFarba = new System.Windows.Forms.Label();
            this.picFarba = new System.Windows.Forms.PictureBox();
            this.btnFarba = new System.Windows.Forms.Button();
            this.btnUlozitLiek = new System.Windows.Forms.Button();
            this.btnZrusit = new System.Windows.Forms.Button();
            this.kartaZoznam = new LiekoStraz.Karta();
            this.lvLieky = new System.Windows.Forms.ListView();
            this.colLNazov = new System.Windows.Forms.ColumnHeader();
            this.colLLatka = new System.Windows.Forms.ColumnHeader();
            this.colLDavka = new System.Windows.Forms.ColumnHeader();
            this.colLCasy = new System.Windows.Forms.ColumnHeader();
            this.colLZasoba = new System.Windows.Forms.ColumnHeader();
            this.btnUpravit = new System.Windows.Forms.Button();
            this.btnOdstranit = new System.Windows.Forms.Button();
            this.kartaUpozornenia = new LiekoStraz.Karta();
            this.rtbUpozornenia = new System.Windows.Forms.RichTextBox();
            this.tabHistoria = new System.Windows.Forms.TabPage();
            this.kartaKalendar = new LiekoStraz.Karta();
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            this.lblKalendarInfo = new System.Windows.Forms.Label();
            this.kartaDen = new LiekoStraz.Karta();
            this.lblDen = new System.Windows.Forms.Label();
            this.lstDen = new System.Windows.Forms.ListBox();
            this.kartaDodrziavanie = new LiekoStraz.Karta();
            this.lblDodrziavanie = new System.Windows.Forms.Label();
            this.prgDodrziavanie = new System.Windows.Forms.ProgressBar();
            this.lblGraf = new System.Windows.Forms.Label();
            this.pnlGraf = new System.Windows.Forms.Panel();
            this.tabPacient = new System.Windows.Forms.TabPage();
            this.kartaPacient = new LiekoStraz.Karta();
            this.lblMeno = new System.Windows.Forms.Label();
            this.txtMeno = new System.Windows.Forms.TextBox();
            this.lblAlergie = new System.Windows.Forms.Label();
            this.txtAlergie = new System.Windows.Forms.TextBox();
            this.lblKontakt = new System.Windows.Forms.Label();
            this.txtKontakt = new System.Windows.Forms.TextBox();
            this.btnUlozitPacienta = new System.Windows.Forms.Button();
            this.kartaNastavenia = new LiekoStraz.Karta();
            this.chkZvuk = new System.Windows.Forms.CheckBox();
            this.lblTolerancia = new System.Windows.Forms.Label();
            this.numTolerancia = new System.Windows.Forms.NumericUpDown();
            this.lblMinut = new System.Windows.Forms.Label();
            this.btnTlac = new System.Windows.Forms.Button();
            this.kartaInfo = new LiekoStraz.Karta();
            this.lblVyhlasenie = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.tsslLieky = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslZasoby = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslSprava = new System.Windows.Forms.ToolStripStatusLabel();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.timerPripomienky = new System.Windows.Forms.Timer(this.components);
            this.imageListLieky = new System.Windows.Forms.ImageList(this.components);
            this.imageListRiadky = new System.Windows.Forms.ImageList(this.components);
            this.colorDialog = new System.Windows.Forms.ColorDialog();
            this.printDocument = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog = new System.Windows.Forms.PrintPreviewDialog();
            this.menuStrip.SuspendLayout();
            this.pnlBocny.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlKruh.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabDnes.SuspendLayout();
            this.kartaDnes.SuspendLayout();
            this.kartaPlan.SuspendLayout();
            this.tabLieky.SuspendLayout();
            this.kartaLiek.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSila)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTablety)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numZasoba)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFarba)).BeginInit();
            this.kartaZoznam.SuspendLayout();
            this.kartaUpozornenia.SuspendLayout();
            this.tabHistoria.SuspendLayout();
            this.kartaKalendar.SuspendLayout();
            this.kartaDen.SuspendLayout();
            this.kartaDodrziavanie.SuspendLayout();
            this.pnlGraf.SuspendLayout();
            this.tabPacient.SuspendLayout();
            this.kartaPacient.SuspendLayout();
            this.kartaNastavenia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTolerancia)).BeginInit();
            this.kartaInfo.SuspendLayout();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuSubor, this.mnuPomoc });
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Padding = new System.Windows.Forms.Padding(8, 3, 0, 3);
            this.menuStrip.Size = new System.Drawing.Size(1280, 27);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Name = "menuStrip";
            // 
            // mnuSubor
            // 
            this.mnuSubor.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuTlac, this.mnuUkazkove, this.mnuOddelovac, this.mnuKoniec });
            this.mnuSubor.Text = "&Súbor";
            this.mnuSubor.Name = "mnuSubor";
            // 
            // mnuTlac
            // 
            this.mnuTlac.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.mnuTlac.Text = "&Tlačiť kartu liekov...";
            this.mnuTlac.Name = "mnuTlac";
            this.mnuTlac.Click += new System.EventHandler(this.btnTlac_Click);
            // 
            // mnuUkazkove
            // 
            this.mnuUkazkove.Text = "Načítať &ukážkové dáta";
            this.mnuUkazkove.Name = "mnuUkazkove";
            this.mnuUkazkove.Click += new System.EventHandler(this.mnuUkazkove_Click);
            // 
            // mnuOddelovac
            // 
            this.mnuOddelovac.Name = "mnuOddelovac";
            // 
            // mnuKoniec
            // 
            this.mnuKoniec.Text = "&Koniec";
            this.mnuKoniec.Name = "mnuKoniec";
            this.mnuKoniec.Click += new System.EventHandler(this.mnuKoniec_Click);
            // 
            // mnuPomoc
            // 
            this.mnuPomoc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuOAplikacii });
            this.mnuPomoc.Text = "&Pomoc";
            this.mnuPomoc.Name = "mnuPomoc";
            // 
            // mnuOAplikacii
            // 
            this.mnuOAplikacii.Text = "&O aplikácii";
            this.mnuOAplikacii.Name = "mnuOAplikacii";
            this.mnuOAplikacii.Click += new System.EventHandler(this.mnuOAplikacii_Click);
            // 
            // pnlBocny
            // 
            this.pnlBocny.BackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.pnlBocny.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBocny.Location = new System.Drawing.Point(0, 27);
            this.pnlBocny.Size = new System.Drawing.Size(230, 699);
            this.pnlBocny.TabIndex = 1;
            this.pnlBocny.Controls.Add(this.picLogo);
            this.pnlBocny.Controls.Add(this.lblLogo);
            this.pnlBocny.Controls.Add(this.lblLogoPod);
            this.pnlBocny.Controls.Add(this.btnNavDnes);
            this.pnlBocny.Controls.Add(this.btnNavLieky);
            this.pnlBocny.Controls.Add(this.btnNavHistoria);
            this.pnlBocny.Controls.Add(this.btnNavPacient);
            this.pnlBocny.Controls.Add(this.pnlKruh);
            this.pnlBocny.Name = "pnlBocny";
            // 
            // picLogo
            // 
            this.picLogo.Location = new System.Drawing.Point(20, 24);
            this.picLogo.Size = new System.Drawing.Size(40, 40);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.TabIndex = 0;
            this.picLogo.Name = "picLogo";
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(66, 20);
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Text = "LiekoStráž";
            this.lblLogo.TabIndex = 1;
            this.lblLogo.Name = "lblLogo";
            // 
            // lblLogoPod
            // 
            this.lblLogoPod.AutoSize = true;
            this.lblLogoPod.Location = new System.Drawing.Point(69, 52);
            this.lblLogoPod.ForeColor = System.Drawing.Color.FromArgb(167, 215, 207);
            this.lblLogoPod.Text = "strážca vašich liekov";
            this.lblLogoPod.TabIndex = 2;
            this.lblLogoPod.Name = "lblLogoPod";
            // 
            // btnNavDnes
            // 
            this.btnNavDnes.BackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.btnNavDnes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDnes.FlatAppearance.BorderSize = 0;
            this.btnNavDnes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnNavDnes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 95, 84);
            this.btnNavDnes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDnes.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnNavDnes.ForeColor = System.Drawing.Color.White;
            this.btnNavDnes.Location = new System.Drawing.Point(0, 104);
            this.btnNavDnes.Padding = new System.Windows.Forms.Padding(56, 0, 0, 0);
            this.btnNavDnes.Size = new System.Drawing.Size(230, 50);
            this.btnNavDnes.TabStop = false;
            this.btnNavDnes.Tag = 0;
            this.btnNavDnes.Text = "Dnes";
            this.btnNavDnes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDnes.UseVisualStyleBackColor = false;
            this.btnNavDnes.TabIndex = 3;
            this.btnNavDnes.Click += new System.EventHandler(this.NavTlacidlo_Click);
            this.btnNavDnes.Paint += new System.Windows.Forms.PaintEventHandler(this.NavTlacidlo_Paint);
            this.btnNavDnes.Name = "btnNavDnes";
            // 
            // btnNavLieky
            // 
            this.btnNavLieky.BackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.btnNavLieky.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLieky.FlatAppearance.BorderSize = 0;
            this.btnNavLieky.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnNavLieky.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 95, 84);
            this.btnNavLieky.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavLieky.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnNavLieky.ForeColor = System.Drawing.Color.White;
            this.btnNavLieky.Location = new System.Drawing.Point(0, 158);
            this.btnNavLieky.Padding = new System.Windows.Forms.Padding(56, 0, 0, 0);
            this.btnNavLieky.Size = new System.Drawing.Size(230, 50);
            this.btnNavLieky.TabStop = false;
            this.btnNavLieky.Tag = 1;
            this.btnNavLieky.Text = "Moje lieky";
            this.btnNavLieky.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavLieky.UseVisualStyleBackColor = false;
            this.btnNavLieky.TabIndex = 4;
            this.btnNavLieky.Click += new System.EventHandler(this.NavTlacidlo_Click);
            this.btnNavLieky.Paint += new System.Windows.Forms.PaintEventHandler(this.NavTlacidlo_Paint);
            this.btnNavLieky.Name = "btnNavLieky";
            // 
            // btnNavHistoria
            // 
            this.btnNavHistoria.BackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.btnNavHistoria.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHistoria.FlatAppearance.BorderSize = 0;
            this.btnNavHistoria.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnNavHistoria.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 95, 84);
            this.btnNavHistoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHistoria.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnNavHistoria.ForeColor = System.Drawing.Color.White;
            this.btnNavHistoria.Location = new System.Drawing.Point(0, 212);
            this.btnNavHistoria.Padding = new System.Windows.Forms.Padding(56, 0, 0, 0);
            this.btnNavHistoria.Size = new System.Drawing.Size(230, 50);
            this.btnNavHistoria.TabStop = false;
            this.btnNavHistoria.Tag = 2;
            this.btnNavHistoria.Text = "História";
            this.btnNavHistoria.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHistoria.UseVisualStyleBackColor = false;
            this.btnNavHistoria.TabIndex = 5;
            this.btnNavHistoria.Click += new System.EventHandler(this.NavTlacidlo_Click);
            this.btnNavHistoria.Paint += new System.Windows.Forms.PaintEventHandler(this.NavTlacidlo_Paint);
            this.btnNavHistoria.Name = "btnNavHistoria";
            // 
            // btnNavPacient
            // 
            this.btnNavPacient.BackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.btnNavPacient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPacient.FlatAppearance.BorderSize = 0;
            this.btnNavPacient.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnNavPacient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 95, 84);
            this.btnNavPacient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPacient.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnNavPacient.ForeColor = System.Drawing.Color.White;
            this.btnNavPacient.Location = new System.Drawing.Point(0, 266);
            this.btnNavPacient.Padding = new System.Windows.Forms.Padding(56, 0, 0, 0);
            this.btnNavPacient.Size = new System.Drawing.Size(230, 50);
            this.btnNavPacient.TabStop = false;
            this.btnNavPacient.Tag = 3;
            this.btnNavPacient.Text = "Pacient a tlač";
            this.btnNavPacient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPacient.UseVisualStyleBackColor = false;
            this.btnNavPacient.TabIndex = 6;
            this.btnNavPacient.Click += new System.EventHandler(this.NavTlacidlo_Click);
            this.btnNavPacient.Paint += new System.Windows.Forms.PaintEventHandler(this.NavTlacidlo_Paint);
            this.btnNavPacient.Name = "btnNavPacient";
            // 
            // pnlKruh
            // 
            this.pnlKruh.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.pnlKruh.BackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.pnlKruh.Location = new System.Drawing.Point(25, 466);
            this.pnlKruh.Size = new System.Drawing.Size(180, 190);
            this.pnlKruh.TabIndex = 7;
            this.pnlKruh.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKruh_Paint);
            this.pnlKruh.Name = "pnlKruh";
            // 
            // tabControl
            // 
            this.tabControl.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.ItemSize = new System.Drawing.Size(0, 1);
            this.tabControl.Location = new System.Drawing.Point(230, 27);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1050, 699);
            this.tabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl.TabIndex = 2;
            this.tabControl.Controls.Add(this.tabDnes);
            this.tabControl.Controls.Add(this.tabLieky);
            this.tabControl.Controls.Add(this.tabHistoria);
            this.tabControl.Controls.Add(this.tabPacient);
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            this.tabControl.Name = "tabControl";
            // 
            // tabDnes
            // 
            this.tabDnes.BackColor = System.Drawing.Color.FromArgb(238, 243, 242);
            this.tabDnes.Location = new System.Drawing.Point(4, 5);
            this.tabDnes.Padding = new System.Windows.Forms.Padding(0);
            this.tabDnes.Size = new System.Drawing.Size(1042, 690);
            this.tabDnes.Text = "Dnes";
            this.tabDnes.UseVisualStyleBackColor = false;
            this.tabDnes.Controls.Add(this.kartaDnes);
            this.tabDnes.Controls.Add(this.kartaPlan);
            this.tabDnes.Controls.Add(this.lblDnesInfo);
            this.tabDnes.Name = "tabDnes";
            // 
            // kartaDnes
            // 
            this.kartaDnes.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.kartaDnes.Location = new System.Drawing.Point(24, 20);
            this.kartaDnes.Nadpis = "";
            this.kartaDnes.Size = new System.Drawing.Size(994, 150);
            this.kartaDnes.TabIndex = 0;
            this.kartaDnes.Controls.Add(this.lblPozdrav);
            this.kartaDnes.Controls.Add(this.lblDalsia);
            this.kartaDnes.Controls.Add(this.lblDnesPercent);
            this.kartaDnes.Controls.Add(this.lblDnesPercentPopis);
            this.kartaDnes.Name = "kartaDnes";
            // 
            // lblPozdrav
            // 
            this.lblPozdrav.Location = new System.Drawing.Point(24, 22);
            this.lblPozdrav.Size = new System.Drawing.Size(720, 40);
            this.lblPozdrav.Font = new System.Drawing.Font("Segoe UI", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblPozdrav.ForeColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.lblPozdrav.Text = "Dobrý deň!";
            this.lblPozdrav.TabIndex = 0;
            this.lblPozdrav.Name = "lblPozdrav";
            // 
            // lblDalsia
            // 
            this.lblDalsia.Location = new System.Drawing.Point(24, 68);
            this.lblDalsia.Size = new System.Drawing.Size(720, 66);
            this.lblDalsia.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDalsia.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.lblDalsia.Text = "Ďalšia dávka:";
            this.lblDalsia.TabIndex = 1;
            this.lblDalsia.Name = "lblDalsia";
            // 
            // lblDnesPercent
            // 
            this.lblDnesPercent.Location = new System.Drawing.Point(760, 22);
            this.lblDnesPercent.Size = new System.Drawing.Size(210, 56);
            this.lblDnesPercent.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblDnesPercent.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDnesPercent.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.lblDnesPercent.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblDnesPercent.Text = "0 / 0";
            this.lblDnesPercent.TabIndex = 2;
            this.lblDnesPercent.Name = "lblDnesPercent";
            // 
            // lblDnesPercentPopis
            // 
            this.lblDnesPercentPopis.Location = new System.Drawing.Point(760, 84);
            this.lblDnesPercentPopis.Size = new System.Drawing.Size(210, 44);
            this.lblDnesPercentPopis.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblDnesPercentPopis.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblDnesPercentPopis.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblDnesPercentPopis.Text = "dávok užitých dnes";
            this.lblDnesPercentPopis.TabIndex = 3;
            this.lblDnesPercentPopis.Name = "lblDnesPercentPopis";
            // 
            // kartaPlan
            // 
            this.kartaPlan.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.kartaPlan.Location = new System.Drawing.Point(24, 186);
            this.kartaPlan.Nadpis = "Dnešný plán – zaškrtnite liek, keď ho užijete";
            this.kartaPlan.Size = new System.Drawing.Size(994, 410);
            this.kartaPlan.TabIndex = 1;
            this.kartaPlan.Controls.Add(this.lvDnes);
            this.kartaPlan.Name = "kartaPlan";
            // 
            // lvDnes
            // 
            this.lvDnes.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lvDnes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvDnes.CheckBoxes = true;
            this.lvDnes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colCas, this.colLiek, this.colDavka, this.colPokyn, this.colStav });
            this.lvDnes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lvDnes.FullRowSelect = true;
            this.lvDnes.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvDnes.HideSelection = false;
            this.lvDnes.Location = new System.Drawing.Point(16, 48);
            this.lvDnes.MultiSelect = false;
            this.lvDnes.Size = new System.Drawing.Size(962, 346);
            this.lvDnes.SmallImageList = this.imageListRiadky;
            this.lvDnes.UseCompatibleStateImageBehavior = false;
            this.lvDnes.View = System.Windows.Forms.View.Details;
            this.lvDnes.TabIndex = 0;
            this.toolTip.SetToolTip(this.lvDnes, "Zaškrtnite liek, keď ho užijete. Zrušením zaškrtnutia záznam opravíte.");
            this.lvDnes.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lvDnes_ItemChecked);
            this.lvDnes.Name = "lvDnes";
            // 
            // colCas
            // 
            this.colCas.Text = "Čas";
            this.colCas.Width = 90;
            // 
            // colLiek
            // 
            this.colLiek.Text = "Liek";
            this.colLiek.Width = 280;
            // 
            // colDavka
            // 
            this.colDavka.Text = "Dávka";
            this.colDavka.Width = 180;
            // 
            // colPokyn
            // 
            this.colPokyn.Text = "Ako užiť";
            this.colPokyn.Width = 150;
            // 
            // colStav
            // 
            this.colStav.Text = "Stav";
            this.colStav.Width = 250;
            // 
            // lblDnesInfo
            // 
            this.lblDnesInfo.Location = new System.Drawing.Point(24, 606);
            this.lblDnesInfo.Size = new System.Drawing.Size(994, 60);
            this.lblDnesInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblDnesInfo.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblDnesInfo.Text = "Keď liek užijete, zaškrtnite ho v zozname – aplikácia zapíše čas a odpočíta tabletky zo zásoby. Ak sa pomýlite, zaškrtnutie zrušte. Kým je aplikácia spustená (aj skrytá v lište pri hodinách), v čase dávky vám liek pripomenie.";
            this.lblDnesInfo.TabIndex = 2;
            this.lblDnesInfo.Name = "lblDnesInfo";
            // 
            // tabLieky
            // 
            this.tabLieky.BackColor = System.Drawing.Color.FromArgb(238, 243, 242);
            this.tabLieky.Location = new System.Drawing.Point(4, 5);
            this.tabLieky.Padding = new System.Windows.Forms.Padding(0);
            this.tabLieky.Size = new System.Drawing.Size(1042, 690);
            this.tabLieky.Text = "Moje lieky";
            this.tabLieky.UseVisualStyleBackColor = false;
            this.tabLieky.Controls.Add(this.kartaLiek);
            this.tabLieky.Controls.Add(this.kartaZoznam);
            this.tabLieky.Controls.Add(this.kartaUpozornenia);
            this.tabLieky.Name = "tabLieky";
            // 
            // kartaLiek
            // 
            this.kartaLiek.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.kartaLiek.Location = new System.Drawing.Point(24, 20);
            this.kartaLiek.Nadpis = "Pridať liek";
            this.kartaLiek.Size = new System.Drawing.Size(360, 626);
            this.kartaLiek.TabIndex = 0;
            this.kartaLiek.Controls.Add(this.lblNazov);
            this.kartaLiek.Controls.Add(this.txtNazov);
            this.kartaLiek.Controls.Add(this.lblLatka);
            this.kartaLiek.Controls.Add(this.cmbLatka);
            this.kartaLiek.Controls.Add(this.lblSila);
            this.kartaLiek.Controls.Add(this.numSila);
            this.kartaLiek.Controls.Add(this.lblTablety);
            this.kartaLiek.Controls.Add(this.numTablety);
            this.kartaLiek.Controls.Add(this.lblCasy);
            this.kartaLiek.Controls.Add(this.dtpCas);
            this.kartaLiek.Controls.Add(this.btnPridatCas);
            this.kartaLiek.Controls.Add(this.btnOdobratCas);
            this.kartaLiek.Controls.Add(this.lstCasy);
            this.kartaLiek.Controls.Add(this.lblDni);
            this.kartaLiek.Controls.Add(this.clbDni);
            this.kartaLiek.Controls.Add(this.lblJedlo);
            this.kartaLiek.Controls.Add(this.rbKedykolvek);
            this.kartaLiek.Controls.Add(this.rbNalacno);
            this.kartaLiek.Controls.Add(this.rbPredJedlom);
            this.kartaLiek.Controls.Add(this.rbSJedlom);
            this.kartaLiek.Controls.Add(this.lblZasoba);
            this.kartaLiek.Controls.Add(this.numZasoba);
            this.kartaLiek.Controls.Add(this.lblFarba);
            this.kartaLiek.Controls.Add(this.picFarba);
            this.kartaLiek.Controls.Add(this.btnFarba);
            this.kartaLiek.Controls.Add(this.btnUlozitLiek);
            this.kartaLiek.Controls.Add(this.btnZrusit);
            this.kartaLiek.Name = "kartaLiek";
            // 
            // lblNazov
            // 
            this.lblNazov.AutoSize = true;
            this.lblNazov.Location = new System.Drawing.Point(15, 45);
            this.lblNazov.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblNazov.Text = "Názov lieku (z krabičky):";
            this.lblNazov.TabIndex = 0;
            this.lblNazov.Name = "lblNazov";
            // 
            // txtNazov
            // 
            this.txtNazov.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNazov.Location = new System.Drawing.Point(15, 68);
            this.txtNazov.MaxLength = 40;
            this.txtNazov.Size = new System.Drawing.Size(330, 25);
            this.txtNazov.TabIndex = 1;
            this.toolTip.SetToolTip(this.txtNazov, "Napr. Ibalgin 400. Pri známych liekoch aplikácia sama doplní účinnú látku.");
            this.txtNazov.TextChanged += new System.EventHandler(this.txtNazov_TextChanged);
            this.txtNazov.Name = "txtNazov";
            // 
            // lblLatka
            // 
            this.lblLatka.AutoSize = true;
            this.lblLatka.Location = new System.Drawing.Point(15, 97);
            this.lblLatka.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblLatka.Text = "Účinná látka (podľa nej sa hľadajú interakcie):";
            this.lblLatka.TabIndex = 2;
            this.lblLatka.Name = "lblLatka";
            // 
            // cmbLatka
            // 
            this.cmbLatka.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLatka.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLatka.FormattingEnabled = true;
            this.cmbLatka.Location = new System.Drawing.Point(15, 120);
            this.cmbLatka.MaxLength = 40;
            this.cmbLatka.Size = new System.Drawing.Size(330, 25);
            this.cmbLatka.TabIndex = 3;
            this.toolTip.SetToolTip(this.cmbLatka, "Nájdete ju na krabičke pod názvom lieku. Môžete vybrať zo zoznamu alebo napísať.");
            this.cmbLatka.TextChanged += new System.EventHandler(this.cmbLatka_TextChanged);
            this.cmbLatka.Name = "cmbLatka";
            // 
            // lblSila
            // 
            this.lblSila.AutoSize = true;
            this.lblSila.Location = new System.Drawing.Point(15, 149);
            this.lblSila.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblSila.Text = "Sila 1 tablety (mg):";
            this.lblSila.TabIndex = 4;
            this.lblSila.Name = "lblSila";
            // 
            // numSila
            // 
            this.numSila.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numSila.DecimalPlaces = 1;
            this.numSila.Location = new System.Drawing.Point(15, 172);
            this.numSila.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numSila.Size = new System.Drawing.Size(150, 25);
            this.numSila.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSila.TabIndex = 5;
            this.toolTip.SetToolTip(this.numSila, "Nepovinné (0 = neuvedené). Slúži na kontrolu maximálnej dennej dávky.");
            this.numSila.Name = "numSila";
            // 
            // lblTablety
            // 
            this.lblTablety.AutoSize = true;
            this.lblTablety.Location = new System.Drawing.Point(180, 149);
            this.lblTablety.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblTablety.Text = "Tabliet na dávku:";
            this.lblTablety.TabIndex = 6;
            this.lblTablety.Name = "lblTablety";
            // 
            // numTablety
            // 
            this.numTablety.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numTablety.DecimalPlaces = 1;
            this.numTablety.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numTablety.Location = new System.Drawing.Point(180, 172);
            this.numTablety.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numTablety.Size = new System.Drawing.Size(165, 25);
            this.numTablety.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numTablety.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTablety.TabIndex = 7;
            this.numTablety.ValueChanged += new System.EventHandler(this.VstupZmeneny);
            this.numTablety.Name = "numTablety";
            // 
            // lblCasy
            // 
            this.lblCasy.AutoSize = true;
            this.lblCasy.Location = new System.Drawing.Point(15, 201);
            this.lblCasy.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblCasy.Text = "Časy užívania:";
            this.lblCasy.TabIndex = 8;
            this.lblCasy.Name = "lblCasy";
            // 
            // dtpCas
            // 
            this.dtpCas.CustomFormat = "HH:mm";
            this.dtpCas.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCas.Location = new System.Drawing.Point(15, 224);
            this.dtpCas.ShowUpDown = true;
            this.dtpCas.Size = new System.Drawing.Size(110, 25);
            this.dtpCas.TabIndex = 9;
            this.toolTip.SetToolTip(this.dtpCas, "Nastavte čas a kliknite na „Pridať čas“. Liek môže mať viac časov.");
            this.dtpCas.Name = "dtpCas";
            // 
            // btnPridatCas
            // 
            this.btnPridatCas.Location = new System.Drawing.Point(132, 222);
            this.btnPridatCas.Size = new System.Drawing.Size(105, 29);
            this.btnPridatCas.BackColor = System.Drawing.Color.White;
            this.btnPridatCas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPridatCas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(178, 223, 219);
            this.btnPridatCas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 242, 241);
            this.btnPridatCas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPridatCas.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnPridatCas.UseVisualStyleBackColor = false;
            this.btnPridatCas.Text = "Pridať čas";
            this.btnPridatCas.TabIndex = 10;
            this.btnPridatCas.Click += new System.EventHandler(this.btnPridatCas_Click);
            this.btnPridatCas.Name = "btnPridatCas";
            // 
            // btnOdobratCas
            // 
            this.btnOdobratCas.Location = new System.Drawing.Point(242, 222);
            this.btnOdobratCas.Size = new System.Drawing.Size(103, 29);
            this.btnOdobratCas.BackColor = System.Drawing.Color.White;
            this.btnOdobratCas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdobratCas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(178, 223, 219);
            this.btnOdobratCas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 242, 241);
            this.btnOdobratCas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdobratCas.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnOdobratCas.UseVisualStyleBackColor = false;
            this.btnOdobratCas.Text = "Odobrať";
            this.btnOdobratCas.TabIndex = 11;
            this.btnOdobratCas.Click += new System.EventHandler(this.btnOdobratCas_Click);
            this.btnOdobratCas.Name = "btnOdobratCas";
            // 
            // lstCasy
            // 
            this.lstCasy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstCasy.ColumnWidth = 80;
            this.lstCasy.FormattingEnabled = true;
            this.lstCasy.ItemHeight = 17;
            this.lstCasy.Location = new System.Drawing.Point(15, 256);
            this.lstCasy.MultiColumn = true;
            this.lstCasy.Size = new System.Drawing.Size(330, 55);
            this.lstCasy.TabIndex = 12;
            this.toolTip.SetToolTip(this.lstCasy, "Pridané časy. Kliknite na čas a potom na „Odobrať“, ak ho chcete zmazať.");
            this.lstCasy.Name = "lstCasy";
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.Location = new System.Drawing.Point(15, 317);
            this.lblDni.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblDni.Text = "Dni:";
            this.lblDni.TabIndex = 13;
            this.lblDni.Name = "lblDni";
            // 
            // clbDni
            // 
            this.clbDni.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbDni.CheckOnClick = true;
            this.clbDni.FormattingEnabled = true;
            this.clbDni.Items.AddRange(new object[] { "pondelok", "utorok", "streda", "štvrtok", "piatok", "sobota", "nedeľa" });
            this.clbDni.ColumnWidth = 94;
            this.clbDni.Location = new System.Drawing.Point(15, 340);
            this.clbDni.MultiColumn = true;
            this.clbDni.Size = new System.Drawing.Size(190, 106);
            this.clbDni.TabIndex = 14;
            this.toolTip.SetToolTip(this.clbDni, "Dni, kedy sa liek užíva. Väčšina liekov sa užíva každý deň.");
            this.clbDni.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbDni_ItemCheck);
            this.clbDni.Name = "clbDni";
            // 
            // lblJedlo
            // 
            this.lblJedlo.AutoSize = true;
            this.lblJedlo.Location = new System.Drawing.Point(216, 317);
            this.lblJedlo.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblJedlo.Text = "Užívať:";
            this.lblJedlo.TabIndex = 15;
            this.lblJedlo.Name = "lblJedlo";
            // 
            // rbKedykolvek
            // 
            this.rbKedykolvek.AutoSize = true;
            this.rbKedykolvek.Checked = true;
            this.rbKedykolvek.TabStop = true;
            this.rbKedykolvek.Location = new System.Drawing.Point(216, 342);
            this.rbKedykolvek.Text = "kedykoľvek";
            this.rbKedykolvek.UseVisualStyleBackColor = true;
            this.rbKedykolvek.TabIndex = 16;
            this.rbKedykolvek.Name = "rbKedykolvek";
            // 
            // rbNalacno
            // 
            this.rbNalacno.AutoSize = true;
            this.rbNalacno.Location = new System.Drawing.Point(216, 368);
            this.rbNalacno.Text = "nalačno";
            this.rbNalacno.UseVisualStyleBackColor = true;
            this.rbNalacno.TabIndex = 17;
            this.toolTip.SetToolTip(this.rbNalacno, "Napr. lieky na štítnu žľazu – ráno, aspoň 30 minút pred raňajkami.");
            this.rbNalacno.Name = "rbNalacno";
            // 
            // rbPredJedlom
            // 
            this.rbPredJedlom.AutoSize = true;
            this.rbPredJedlom.Location = new System.Drawing.Point(216, 394);
            this.rbPredJedlom.Text = "pred jedlom";
            this.rbPredJedlom.UseVisualStyleBackColor = true;
            this.rbPredJedlom.TabIndex = 18;
            this.rbPredJedlom.Name = "rbPredJedlom";
            // 
            // rbSJedlom
            // 
            this.rbSJedlom.AutoSize = true;
            this.rbSJedlom.Location = new System.Drawing.Point(216, 420);
            this.rbSJedlom.Text = "s jedlom";
            this.rbSJedlom.UseVisualStyleBackColor = true;
            this.rbSJedlom.TabIndex = 19;
            this.toolTip.SetToolTip(this.rbSJedlom, "Napr. lieky proti bolesti – jedlo chráni žalúdok.");
            this.rbSJedlom.Name = "rbSJedlom";
            // 
            // lblZasoba
            // 
            this.lblZasoba.AutoSize = true;
            this.lblZasoba.Location = new System.Drawing.Point(15, 461);
            this.lblZasoba.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblZasoba.Text = "Zásoba doma (tbl):";
            this.lblZasoba.TabIndex = 20;
            this.lblZasoba.Name = "lblZasoba";
            // 
            // numZasoba
            // 
            this.numZasoba.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numZasoba.DecimalPlaces = 1;
            this.numZasoba.Location = new System.Drawing.Point(15, 484);
            this.numZasoba.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numZasoba.Size = new System.Drawing.Size(150, 25);
            this.numZasoba.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numZasoba.TabIndex = 21;
            this.toolTip.SetToolTip(this.numZasoba, "Koľko tabliet máte doma. Aplikácia upozorní, keď začnú dochádzať.");
            this.numZasoba.Name = "numZasoba";
            // 
            // lblFarba
            // 
            this.lblFarba.AutoSize = true;
            this.lblFarba.Location = new System.Drawing.Point(190, 461);
            this.lblFarba.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblFarba.Text = "Farba tabletky:";
            this.lblFarba.TabIndex = 22;
            this.lblFarba.Name = "lblFarba";
            // 
            // picFarba
            // 
            this.picFarba.BackColor = System.Drawing.Color.White;
            this.picFarba.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFarba.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picFarba.Location = new System.Drawing.Point(190, 483);
            this.picFarba.Size = new System.Drawing.Size(40, 27);
            this.picFarba.TabStop = false;
            this.picFarba.TabIndex = 23;
            this.toolTip.SetToolTip(this.picFarba, "Farba pomáha rozoznať tabletky. Kliknutím ju zmeníte.");
            this.picFarba.Click += new System.EventHandler(this.btnFarba_Click);
            this.picFarba.Name = "picFarba";
            // 
            // btnFarba
            // 
            this.btnFarba.Location = new System.Drawing.Point(236, 482);
            this.btnFarba.Size = new System.Drawing.Size(109, 29);
            this.btnFarba.BackColor = System.Drawing.Color.White;
            this.btnFarba.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFarba.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(178, 223, 219);
            this.btnFarba.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 242, 241);
            this.btnFarba.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFarba.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnFarba.UseVisualStyleBackColor = false;
            this.btnFarba.Text = "Vybrať...";
            this.btnFarba.TabIndex = 24;
            this.btnFarba.Click += new System.EventHandler(this.btnFarba_Click);
            this.btnFarba.Name = "btnFarba";
            // 
            // btnUlozitLiek
            // 
            this.btnUlozitLiek.Location = new System.Drawing.Point(15, 528);
            this.btnUlozitLiek.Size = new System.Drawing.Size(330, 42);
            this.btnUlozitLiek.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnUlozitLiek.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUlozitLiek.FlatAppearance.BorderSize = 0;
            this.btnUlozitLiek.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.btnUlozitLiek.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 137, 123);
            this.btnUlozitLiek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUlozitLiek.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnUlozitLiek.ForeColor = System.Drawing.Color.White;
            this.btnUlozitLiek.UseVisualStyleBackColor = false;
            this.btnUlozitLiek.Text = "Pridať liek";
            this.btnUlozitLiek.TabIndex = 25;
            this.btnUlozitLiek.Click += new System.EventHandler(this.btnUlozitLiek_Click);
            this.btnUlozitLiek.Name = "btnUlozitLiek";
            // 
            // btnZrusit
            // 
            this.btnZrusit.Location = new System.Drawing.Point(15, 576);
            this.btnZrusit.Size = new System.Drawing.Size(330, 32);
            this.btnZrusit.BackColor = System.Drawing.Color.White;
            this.btnZrusit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZrusit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(178, 223, 219);
            this.btnZrusit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 242, 241);
            this.btnZrusit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZrusit.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnZrusit.UseVisualStyleBackColor = false;
            this.btnZrusit.Visible = false;
            this.btnZrusit.Text = "Zrušiť úpravu";
            this.btnZrusit.TabIndex = 26;
            this.btnZrusit.Click += new System.EventHandler(this.btnZrusit_Click);
            this.btnZrusit.Name = "btnZrusit";
            // 
            // kartaZoznam
            // 
            this.kartaZoznam.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.kartaZoznam.Location = new System.Drawing.Point(400, 20);
            this.kartaZoznam.Nadpis = "Moje lieky";
            this.kartaZoznam.Size = new System.Drawing.Size(618, 410);
            this.kartaZoznam.TabIndex = 1;
            this.kartaZoznam.Controls.Add(this.lvLieky);
            this.kartaZoznam.Controls.Add(this.btnUpravit);
            this.kartaZoznam.Controls.Add(this.btnOdstranit);
            this.kartaZoznam.Name = "kartaZoznam";
            // 
            // lvLieky
            // 
            this.lvLieky.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lvLieky.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvLieky.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colLNazov, this.colLLatka, this.colLDavka, this.colLCasy, this.colLZasoba });
            this.lvLieky.FullRowSelect = true;
            this.lvLieky.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvLieky.HideSelection = false;
            this.lvLieky.Location = new System.Drawing.Point(16, 48);
            this.lvLieky.MultiSelect = false;
            this.lvLieky.Size = new System.Drawing.Size(586, 302);
            this.lvLieky.SmallImageList = this.imageListLieky;
            this.lvLieky.UseCompatibleStateImageBehavior = false;
            this.lvLieky.View = System.Windows.Forms.View.Details;
            this.lvLieky.TabIndex = 0;
            this.toolTip.SetToolTip(this.lvLieky, "Dvojklik = upraviť, Delete = odstrániť.");
            this.lvLieky.SelectedIndexChanged += new System.EventHandler(this.lvLieky_SelectedIndexChanged);
            this.lvLieky.DoubleClick += new System.EventHandler(this.btnUpravit_Click);
            this.lvLieky.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvLieky_KeyDown);
            this.lvLieky.Name = "lvLieky";
            // 
            // colLNazov
            // 
            this.colLNazov.Text = "Liek";
            this.colLNazov.Width = 150;
            // 
            // colLLatka
            // 
            this.colLLatka.Text = "Účinná látka";
            this.colLLatka.Width = 130;
            // 
            // colLDavka
            // 
            this.colLDavka.Text = "Dávka";
            this.colLDavka.Width = 115;
            // 
            // colLCasy
            // 
            this.colLCasy.Text = "Kedy";
            this.colLCasy.Width = 105;
            // 
            // colLZasoba
            // 
            this.colLZasoba.Text = "Zásoba";
            this.colLZasoba.Width = 70;
            // 
            // btnUpravit
            // 
            this.btnUpravit.Location = new System.Drawing.Point(16, 360);
            this.btnUpravit.Size = new System.Drawing.Size(130, 36);
            this.btnUpravit.BackColor = System.Drawing.Color.White;
            this.btnUpravit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpravit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(178, 223, 219);
            this.btnUpravit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 242, 241);
            this.btnUpravit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpravit.ForeColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnUpravit.UseVisualStyleBackColor = false;
            this.btnUpravit.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnUpravit.Enabled = false;
            this.btnUpravit.Text = "Upraviť";
            this.btnUpravit.TabIndex = 1;
            this.btnUpravit.Click += new System.EventHandler(this.btnUpravit_Click);
            this.btnUpravit.Name = "btnUpravit";
            // 
            // btnOdstranit
            // 
            this.btnOdstranit.Location = new System.Drawing.Point(154, 360);
            this.btnOdstranit.Size = new System.Drawing.Size(130, 36);
            this.btnOdstranit.BackColor = System.Drawing.Color.White;
            this.btnOdstranit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdstranit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(239, 154, 154);
            this.btnOdstranit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 235, 238);
            this.btnOdstranit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdstranit.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnOdstranit.UseVisualStyleBackColor = false;
            this.btnOdstranit.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnOdstranit.Enabled = false;
            this.btnOdstranit.Text = "Odstrániť";
            this.btnOdstranit.TabIndex = 2;
            this.toolTip.SetToolTip(this.btnOdstranit, "Liek, ktorý už neužívate. História jeho dávok zostane zachovaná.");
            this.btnOdstranit.Click += new System.EventHandler(this.btnOdstranit_Click);
            this.btnOdstranit.Name = "btnOdstranit";
            // 
            // kartaUpozornenia
            // 
            this.kartaUpozornenia.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.kartaUpozornenia.Location = new System.Drawing.Point(400, 446);
            this.kartaUpozornenia.Nadpis = "Kontrola interakcií a denných dávok";
            this.kartaUpozornenia.Size = new System.Drawing.Size(618, 224);
            this.kartaUpozornenia.TabIndex = 2;
            this.kartaUpozornenia.Controls.Add(this.rtbUpozornenia);
            this.kartaUpozornenia.Name = "kartaUpozornenia";
            // 
            // rtbUpozornenia
            // 
            this.rtbUpozornenia.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.rtbUpozornenia.BackColor = System.Drawing.Color.White;
            this.rtbUpozornenia.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbUpozornenia.Location = new System.Drawing.Point(16, 48);
            this.rtbUpozornenia.ReadOnly = true;
            this.rtbUpozornenia.Size = new System.Drawing.Size(586, 162);
            this.rtbUpozornenia.Text = "";
            this.rtbUpozornenia.TabIndex = 0;
            this.rtbUpozornenia.Name = "rtbUpozornenia";
            // 
            // tabHistoria
            // 
            this.tabHistoria.BackColor = System.Drawing.Color.FromArgb(238, 243, 242);
            this.tabHistoria.Location = new System.Drawing.Point(4, 5);
            this.tabHistoria.Padding = new System.Windows.Forms.Padding(0);
            this.tabHistoria.Size = new System.Drawing.Size(1042, 690);
            this.tabHistoria.Text = "História";
            this.tabHistoria.UseVisualStyleBackColor = false;
            this.tabHistoria.Controls.Add(this.kartaKalendar);
            this.tabHistoria.Controls.Add(this.kartaDen);
            this.tabHistoria.Controls.Add(this.kartaDodrziavanie);
            this.tabHistoria.Name = "tabHistoria";
            // 
            // kartaKalendar
            // 
            this.kartaKalendar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.kartaKalendar.Location = new System.Drawing.Point(24, 20);
            this.kartaKalendar.Nadpis = "Kalendár";
            this.kartaKalendar.Size = new System.Drawing.Size(520, 262);
            this.kartaKalendar.TabIndex = 0;
            this.kartaKalendar.Controls.Add(this.monthCalendar);
            this.kartaKalendar.Controls.Add(this.lblKalendarInfo);
            this.kartaKalendar.Name = "kartaKalendar";
            // 
            // monthCalendar
            // 
            this.monthCalendar.CalendarDimensions = new System.Drawing.Size(2, 1);
            this.monthCalendar.Location = new System.Drawing.Point(16, 48);
            this.monthCalendar.MaxSelectionCount = 1;
            this.monthCalendar.TabIndex = 0;
            this.monthCalendar.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar_DateChanged);
            this.monthCalendar.Name = "monthCalendar";
            // 
            // lblKalendarInfo
            // 
            this.lblKalendarInfo.AutoSize = true;
            this.lblKalendarInfo.Location = new System.Drawing.Point(16, 232);
            this.lblKalendarInfo.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblKalendarInfo.Text = "Tučné dni = deň, keď ste niektorú dávku vynechali.";
            this.lblKalendarInfo.TabIndex = 1;
            this.lblKalendarInfo.Name = "lblKalendarInfo";
            // 
            // kartaDen
            // 
            this.kartaDen.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.kartaDen.Location = new System.Drawing.Point(560, 20);
            this.kartaDen.Nadpis = "Vybraný deň";
            this.kartaDen.Size = new System.Drawing.Size(458, 262);
            this.kartaDen.TabIndex = 1;
            this.kartaDen.Controls.Add(this.lblDen);
            this.kartaDen.Controls.Add(this.lstDen);
            this.kartaDen.Name = "kartaDen";
            // 
            // lblDen
            // 
            this.lblDen.AutoSize = true;
            this.lblDen.Location = new System.Drawing.Point(16, 48);
            this.lblDen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDen.ForeColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.lblDen.Text = "deň";
            this.lblDen.TabIndex = 0;
            this.lblDen.Name = "lblDen";
            // 
            // lstDen
            // 
            this.lstDen.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lstDen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstDen.FormattingEnabled = true;
            this.lstDen.IntegralHeight = false;
            this.lstDen.ItemHeight = 17;
            this.lstDen.Location = new System.Drawing.Point(16, 74);
            this.lstDen.Size = new System.Drawing.Size(426, 172);
            this.lstDen.TabIndex = 1;
            this.lstDen.Name = "lstDen";
            // 
            // kartaDodrziavanie
            // 
            this.kartaDodrziavanie.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.kartaDodrziavanie.Location = new System.Drawing.Point(24, 298);
            this.kartaDodrziavanie.Nadpis = "Dodržiavanie liečby";
            this.kartaDodrziavanie.Size = new System.Drawing.Size(994, 372);
            this.kartaDodrziavanie.TabIndex = 2;
            this.kartaDodrziavanie.Controls.Add(this.lblDodrziavanie);
            this.kartaDodrziavanie.Controls.Add(this.prgDodrziavanie);
            this.kartaDodrziavanie.Controls.Add(this.lblGraf);
            this.kartaDodrziavanie.Controls.Add(this.pnlGraf);
            this.kartaDodrziavanie.Name = "kartaDodrziavanie";
            // 
            // lblDodrziavanie
            // 
            this.lblDodrziavanie.Location = new System.Drawing.Point(16, 48);
            this.lblDodrziavanie.Size = new System.Drawing.Size(962, 24);
            this.lblDodrziavanie.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblDodrziavanie.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDodrziavanie.Text = "Dodržiavanie liečby za posledných 30 dní:";
            this.lblDodrziavanie.TabIndex = 0;
            this.lblDodrziavanie.Name = "lblDodrziavanie";
            // 
            // prgDodrziavanie
            // 
            this.prgDodrziavanie.Location = new System.Drawing.Point(16, 78);
            this.prgDodrziavanie.Size = new System.Drawing.Size(420, 18);
            this.prgDodrziavanie.TabIndex = 1;
            this.toolTip.SetToolTip(this.prgDodrziavanie, "Podiel užitých dávok zo všetkých naplánovaných.");
            this.prgDodrziavanie.Name = "prgDodrziavanie";
            // 
            // lblGraf
            // 
            this.lblGraf.AutoSize = true;
            this.lblGraf.Location = new System.Drawing.Point(16, 108);
            this.lblGraf.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblGraf.Text = "Užité dávky v jednotlivých dňoch (posledných 14 dní):";
            this.lblGraf.TabIndex = 2;
            this.lblGraf.Name = "lblGraf";
            // 
            // pnlGraf
            // 
            this.pnlGraf.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlGraf.BackColor = System.Drawing.Color.White;
            this.pnlGraf.Location = new System.Drawing.Point(16, 132);
            this.pnlGraf.Size = new System.Drawing.Size(962, 226);
            this.pnlGraf.TabIndex = 3;
            this.pnlGraf.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGraf_Paint);
            this.pnlGraf.Resize += new System.EventHandler(this.pnlGraf_Resize);
            this.pnlGraf.Name = "pnlGraf";
            // 
            // tabPacient
            // 
            this.tabPacient.BackColor = System.Drawing.Color.FromArgb(238, 243, 242);
            this.tabPacient.Location = new System.Drawing.Point(4, 5);
            this.tabPacient.Padding = new System.Windows.Forms.Padding(0);
            this.tabPacient.Size = new System.Drawing.Size(1042, 690);
            this.tabPacient.Text = "Pacient a tlač";
            this.tabPacient.UseVisualStyleBackColor = false;
            this.tabPacient.Controls.Add(this.kartaPacient);
            this.tabPacient.Controls.Add(this.kartaNastavenia);
            this.tabPacient.Controls.Add(this.btnTlac);
            this.tabPacient.Controls.Add(this.kartaInfo);
            this.tabPacient.Name = "tabPacient";
            // 
            // kartaPacient
            // 
            this.kartaPacient.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.kartaPacient.Location = new System.Drawing.Point(24, 20);
            this.kartaPacient.Nadpis = "Údaje na kartu liekov";
            this.kartaPacient.Size = new System.Drawing.Size(520, 368);
            this.kartaPacient.TabIndex = 0;
            this.kartaPacient.Controls.Add(this.lblMeno);
            this.kartaPacient.Controls.Add(this.txtMeno);
            this.kartaPacient.Controls.Add(this.lblAlergie);
            this.kartaPacient.Controls.Add(this.txtAlergie);
            this.kartaPacient.Controls.Add(this.lblKontakt);
            this.kartaPacient.Controls.Add(this.txtKontakt);
            this.kartaPacient.Controls.Add(this.btnUlozitPacienta);
            this.kartaPacient.Name = "kartaPacient";
            // 
            // lblMeno
            // 
            this.lblMeno.AutoSize = true;
            this.lblMeno.Location = new System.Drawing.Point(16, 45);
            this.lblMeno.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblMeno.Text = "Meno pacienta:";
            this.lblMeno.TabIndex = 0;
            this.lblMeno.Name = "lblMeno";
            // 
            // txtMeno
            // 
            this.txtMeno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMeno.Location = new System.Drawing.Point(16, 68);
            this.txtMeno.MaxLength = 60;
            this.txtMeno.Size = new System.Drawing.Size(488, 25);
            this.txtMeno.TabIndex = 1;
            this.txtMeno.TextChanged += new System.EventHandler(this.VstupZmeneny);
            this.txtMeno.Name = "txtMeno";
            // 
            // lblAlergie
            // 
            this.lblAlergie.AutoSize = true;
            this.lblAlergie.Location = new System.Drawing.Point(16, 99);
            this.lblAlergie.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblAlergie.Text = "Alergie (napr. na penicilín, orechy):";
            this.lblAlergie.TabIndex = 2;
            this.lblAlergie.Name = "lblAlergie";
            // 
            // txtAlergie
            // 
            this.txtAlergie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAlergie.Location = new System.Drawing.Point(16, 122);
            this.txtAlergie.MaxLength = 300;
            this.txtAlergie.Multiline = true;
            this.txtAlergie.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAlergie.Size = new System.Drawing.Size(488, 80);
            this.txtAlergie.TabIndex = 3;
            this.txtAlergie.Name = "txtAlergie";
            // 
            // lblKontakt
            // 
            this.lblKontakt.AutoSize = true;
            this.lblKontakt.Location = new System.Drawing.Point(16, 209);
            this.lblKontakt.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblKontakt.Text = "Kontakt v núdzi (lekár, rodina, telefón):";
            this.lblKontakt.TabIndex = 4;
            this.lblKontakt.Name = "lblKontakt";
            // 
            // txtKontakt
            // 
            this.txtKontakt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKontakt.Location = new System.Drawing.Point(16, 232);
            this.txtKontakt.MaxLength = 200;
            this.txtKontakt.Multiline = true;
            this.txtKontakt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKontakt.Size = new System.Drawing.Size(488, 64);
            this.txtKontakt.TabIndex = 5;
            this.txtKontakt.Name = "txtKontakt";
            // 
            // btnUlozitPacienta
            // 
            this.btnUlozitPacienta.Location = new System.Drawing.Point(16, 312);
            this.btnUlozitPacienta.Size = new System.Drawing.Size(200, 38);
            this.btnUlozitPacienta.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnUlozitPacienta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUlozitPacienta.FlatAppearance.BorderSize = 0;
            this.btnUlozitPacienta.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.btnUlozitPacienta.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 137, 123);
            this.btnUlozitPacienta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUlozitPacienta.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnUlozitPacienta.ForeColor = System.Drawing.Color.White;
            this.btnUlozitPacienta.UseVisualStyleBackColor = false;
            this.btnUlozitPacienta.Text = "Uložiť údaje";
            this.btnUlozitPacienta.TabIndex = 6;
            this.btnUlozitPacienta.Click += new System.EventHandler(this.btnUlozitPacienta_Click);
            this.btnUlozitPacienta.Name = "btnUlozitPacienta";
            // 
            // kartaNastavenia
            // 
            this.kartaNastavenia.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.kartaNastavenia.Location = new System.Drawing.Point(564, 20);
            this.kartaNastavenia.Nadpis = "Pripomienky";
            this.kartaNastavenia.Size = new System.Drawing.Size(454, 180);
            this.kartaNastavenia.TabIndex = 1;
            this.kartaNastavenia.Controls.Add(this.chkZvuk);
            this.kartaNastavenia.Controls.Add(this.lblTolerancia);
            this.kartaNastavenia.Controls.Add(this.numTolerancia);
            this.kartaNastavenia.Controls.Add(this.lblMinut);
            this.kartaNastavenia.Name = "kartaNastavenia";
            // 
            // chkZvuk
            // 
            this.chkZvuk.AutoSize = true;
            this.chkZvuk.Checked = true;
            this.chkZvuk.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkZvuk.Location = new System.Drawing.Point(16, 50);
            this.chkZvuk.Text = "Pri pripomienke prehrať zvuk";
            this.chkZvuk.UseVisualStyleBackColor = true;
            this.chkZvuk.TabIndex = 0;
            this.chkZvuk.CheckedChanged += new System.EventHandler(this.chkZvuk_CheckedChanged);
            this.chkZvuk.Name = "chkZvuk";
            // 
            // lblTolerancia
            // 
            this.lblTolerancia.Location = new System.Drawing.Point(16, 84);
            this.lblTolerancia.Size = new System.Drawing.Size(420, 22);
            this.lblTolerancia.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblTolerancia.Text = "Dávku považovať za vynechanú, ak ju neužijete do:";
            this.lblTolerancia.TabIndex = 1;
            this.lblTolerancia.Name = "lblTolerancia";
            // 
            // numTolerancia
            // 
            this.numTolerancia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numTolerancia.Increment = new decimal(new int[] { 15, 0, 0, 0 });
            this.numTolerancia.Location = new System.Drawing.Point(16, 110);
            this.numTolerancia.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            this.numTolerancia.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            this.numTolerancia.Size = new System.Drawing.Size(90, 25);
            this.numTolerancia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numTolerancia.Value = new decimal(new int[] { 60, 0, 0, 0 });
            this.numTolerancia.TabIndex = 2;
            this.toolTip.SetToolTip(this.numTolerancia, "Do tohto času vám aplikácia pripomína dávku každých 15 minút.");
            this.numTolerancia.ValueChanged += new System.EventHandler(this.numTolerancia_ValueChanged);
            this.numTolerancia.Name = "numTolerancia";
            // 
            // lblMinut
            // 
            this.lblMinut.AutoSize = true;
            this.lblMinut.Location = new System.Drawing.Point(114, 113);
            this.lblMinut.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblMinut.Text = "minút po plánovanom čase";
            this.lblMinut.TabIndex = 3;
            this.lblMinut.Name = "lblMinut";
            // 
            // btnTlac
            // 
            this.btnTlac.Location = new System.Drawing.Point(564, 216);
            this.btnTlac.Size = new System.Drawing.Size(454, 58);
            this.btnTlac.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnTlac.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTlac.FlatAppearance.BorderSize = 0;
            this.btnTlac.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 71, 63);
            this.btnTlac.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 137, 123);
            this.btnTlac.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTlac.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnTlac.ForeColor = System.Drawing.Color.White;
            this.btnTlac.UseVisualStyleBackColor = false;
            this.btnTlac.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnTlac.Text = "Tlačiť kartu liekov (pre lekára alebo záchranku)...";
            this.btnTlac.TabIndex = 2;
            this.toolTip.SetToolTip(this.btnTlac, "Zobrazí náhľad karty so všetkými liekmi, alergiami a kontaktom. Z náhľadu ju môžete vytlačiť.");
            this.btnTlac.Click += new System.EventHandler(this.btnTlac_Click);
            this.btnTlac.Name = "btnTlac";
            // 
            // kartaInfo
            // 
            this.kartaInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.kartaInfo.Location = new System.Drawing.Point(24, 404);
            this.kartaInfo.Nadpis = "Dôležité upozornenie";
            this.kartaInfo.Size = new System.Drawing.Size(994, 176);
            this.kartaInfo.TabIndex = 3;
            this.kartaInfo.Controls.Add(this.lblVyhlasenie);
            this.kartaInfo.Name = "kartaInfo";
            // 
            // lblVyhlasenie
            // 
            this.lblVyhlasenie.Location = new System.Drawing.Point(16, 48);
            this.lblVyhlasenie.Size = new System.Drawing.Size(962, 116);
            this.lblVyhlasenie.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblVyhlasenie.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblVyhlasenie.Text = "LiekoStráž je pomôcka na pripomínanie a prehľad liekov. Kontrola interakcií pokrýva len vybrané, všeobecne známe kombinácie a NENAHRÁDZA lekára ani lekárnika. Dávkovanie lieku nikdy nemeňte bez porady s lekárom.\r\n\r\nTip: kartu liekov vytlačte a noste ju v peňaženke – záchranári tak v núdzi hneď vidia, aké lieky užívate a na čo ste alergický/á.";
            this.lblVyhlasenie.TabIndex = 0;
            this.lblVyhlasenie.Name = "lblVyhlasenie";
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsslLieky, this.tsslZasoby, this.tsslSprava });
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Location = new System.Drawing.Point(0, 726);
            this.statusStrip.Size = new System.Drawing.Size(1280, 24);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 3;
            this.statusStrip.Name = "statusStrip";
            // 
            // tsslLieky
            // 
            this.tsslLieky.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.tsslLieky.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.tsslLieky.Text = "Liekov: 0";
            this.tsslLieky.Name = "tsslLieky";
            // 
            // tsslZasoby
            // 
            this.tsslZasoby.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.tsslZasoby.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.tsslZasoby.Text = "Zásoby v poriadku";
            this.tsslZasoby.Name = "tsslZasoby";
            // 
            // tsslSprava
            // 
            this.tsslSprava.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.tsslSprava.Spring = true;
            this.tsslSprava.Text = "Pripravené.";
            this.tsslSprava.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tsslSprava.Name = "tsslSprava";
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // toolTip
            // 
            this.toolTip.AutoPopDelay = 8000;
            this.toolTip.InitialDelay = 400;
            this.toolTip.ReshowDelay = 100;
            // 
            // notifyIcon
            // 
            this.notifyIcon.Text = "LiekoStráž – strážca liekov";
            this.notifyIcon.Visible = true;
            this.notifyIcon.BalloonTipClicked += new System.EventHandler(this.notifyIcon_DoubleClick);
            this.notifyIcon.DoubleClick += new System.EventHandler(this.notifyIcon_DoubleClick);
            // 
            // timerPripomienky
            // 
            this.timerPripomienky.Interval = 15000;
            this.timerPripomienky.Tick += new System.EventHandler(this.timerPripomienky_Tick);
            // 
            // imageListLieky
            // 
            this.imageListLieky.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListLieky.ImageSize = new System.Drawing.Size(28, 28);
            this.imageListLieky.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageListRiadky
            // 
            this.imageListRiadky.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListRiadky.ImageSize = new System.Drawing.Size(1, 40);
            this.imageListRiadky.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // colorDialog
            // 
            this.colorDialog.FullOpen = true;
            // 
            // printDocument
            // 
            this.printDocument.DocumentName = "Karta liekov";
            this.printDocument.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.printDocument_BeginPrint);
            this.printDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument_PrintPage);
            // 
            // printPreviewDialog
            // 
            this.printPreviewDialog.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog.ClientSize = new System.Drawing.Size(800, 700);
            this.printPreviewDialog.Document = this.printDocument;
            this.printPreviewDialog.Enabled = true;
            this.printPreviewDialog.Name = "printPreviewDialog";
            this.printPreviewDialog.Text = "Náhľad karty liekov";
            this.printPreviewDialog.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(238, 243, 242);
            this.ClientSize = new System.Drawing.Size(1280, 750);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlBocny);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1296, 789);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LiekoStráž – strážca liekov";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlBocny.ResumeLayout(false);
            this.pnlBocny.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlKruh.ResumeLayout(false);
            this.pnlKruh.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabDnes.ResumeLayout(false);
            this.tabDnes.PerformLayout();
            this.kartaDnes.ResumeLayout(false);
            this.kartaDnes.PerformLayout();
            this.kartaPlan.ResumeLayout(false);
            this.kartaPlan.PerformLayout();
            this.tabLieky.ResumeLayout(false);
            this.tabLieky.PerformLayout();
            this.kartaLiek.ResumeLayout(false);
            this.kartaLiek.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSila)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTablety)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numZasoba)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFarba)).EndInit();
            this.kartaZoznam.ResumeLayout(false);
            this.kartaZoznam.PerformLayout();
            this.kartaUpozornenia.ResumeLayout(false);
            this.kartaUpozornenia.PerformLayout();
            this.tabHistoria.ResumeLayout(false);
            this.tabHistoria.PerformLayout();
            this.kartaKalendar.ResumeLayout(false);
            this.kartaKalendar.PerformLayout();
            this.kartaDen.ResumeLayout(false);
            this.kartaDen.PerformLayout();
            this.kartaDodrziavanie.ResumeLayout(false);
            this.kartaDodrziavanie.PerformLayout();
            this.pnlGraf.ResumeLayout(false);
            this.pnlGraf.PerformLayout();
            this.tabPacient.ResumeLayout(false);
            this.tabPacient.PerformLayout();
            this.kartaPacient.ResumeLayout(false);
            this.kartaPacient.PerformLayout();
            this.kartaNastavenia.ResumeLayout(false);
            this.kartaNastavenia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTolerancia)).EndInit();
            this.kartaInfo.ResumeLayout(false);
            this.kartaInfo.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuSubor;
        private System.Windows.Forms.ToolStripMenuItem mnuTlac;
        private System.Windows.Forms.ToolStripMenuItem mnuUkazkove;
        private System.Windows.Forms.ToolStripSeparator mnuOddelovac;
        private System.Windows.Forms.ToolStripMenuItem mnuKoniec;
        private System.Windows.Forms.ToolStripMenuItem mnuPomoc;
        private System.Windows.Forms.ToolStripMenuItem mnuOAplikacii;
        private System.Windows.Forms.Panel pnlBocny;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblLogoPod;
        private System.Windows.Forms.Button btnNavDnes;
        private System.Windows.Forms.Button btnNavLieky;
        private System.Windows.Forms.Button btnNavHistoria;
        private System.Windows.Forms.Button btnNavPacient;
        private System.Windows.Forms.Panel pnlKruh;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDnes;
        private LiekoStraz.Karta kartaDnes;
        private System.Windows.Forms.Label lblPozdrav;
        private System.Windows.Forms.Label lblDalsia;
        private System.Windows.Forms.Label lblDnesPercent;
        private System.Windows.Forms.Label lblDnesPercentPopis;
        private LiekoStraz.Karta kartaPlan;
        private System.Windows.Forms.ListView lvDnes;
        private System.Windows.Forms.ColumnHeader colCas;
        private System.Windows.Forms.ColumnHeader colLiek;
        private System.Windows.Forms.ColumnHeader colDavka;
        private System.Windows.Forms.ColumnHeader colPokyn;
        private System.Windows.Forms.ColumnHeader colStav;
        private System.Windows.Forms.Label lblDnesInfo;
        private System.Windows.Forms.TabPage tabLieky;
        private LiekoStraz.Karta kartaLiek;
        private System.Windows.Forms.Label lblNazov;
        private System.Windows.Forms.TextBox txtNazov;
        private System.Windows.Forms.Label lblLatka;
        private System.Windows.Forms.ComboBox cmbLatka;
        private System.Windows.Forms.Label lblSila;
        private System.Windows.Forms.NumericUpDown numSila;
        private System.Windows.Forms.Label lblTablety;
        private System.Windows.Forms.NumericUpDown numTablety;
        private System.Windows.Forms.Label lblCasy;
        private System.Windows.Forms.DateTimePicker dtpCas;
        private System.Windows.Forms.Button btnPridatCas;
        private System.Windows.Forms.Button btnOdobratCas;
        private System.Windows.Forms.ListBox lstCasy;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.CheckedListBox clbDni;
        private System.Windows.Forms.Label lblJedlo;
        private System.Windows.Forms.RadioButton rbKedykolvek;
        private System.Windows.Forms.RadioButton rbNalacno;
        private System.Windows.Forms.RadioButton rbPredJedlom;
        private System.Windows.Forms.RadioButton rbSJedlom;
        private System.Windows.Forms.Label lblZasoba;
        private System.Windows.Forms.NumericUpDown numZasoba;
        private System.Windows.Forms.Label lblFarba;
        private System.Windows.Forms.PictureBox picFarba;
        private System.Windows.Forms.Button btnFarba;
        private System.Windows.Forms.Button btnUlozitLiek;
        private System.Windows.Forms.Button btnZrusit;
        private LiekoStraz.Karta kartaZoznam;
        private System.Windows.Forms.ListView lvLieky;
        private System.Windows.Forms.ColumnHeader colLNazov;
        private System.Windows.Forms.ColumnHeader colLLatka;
        private System.Windows.Forms.ColumnHeader colLDavka;
        private System.Windows.Forms.ColumnHeader colLCasy;
        private System.Windows.Forms.ColumnHeader colLZasoba;
        private System.Windows.Forms.Button btnUpravit;
        private System.Windows.Forms.Button btnOdstranit;
        private LiekoStraz.Karta kartaUpozornenia;
        private System.Windows.Forms.RichTextBox rtbUpozornenia;
        private System.Windows.Forms.TabPage tabHistoria;
        private LiekoStraz.Karta kartaKalendar;
        private System.Windows.Forms.MonthCalendar monthCalendar;
        private System.Windows.Forms.Label lblKalendarInfo;
        private LiekoStraz.Karta kartaDen;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.ListBox lstDen;
        private LiekoStraz.Karta kartaDodrziavanie;
        private System.Windows.Forms.Label lblDodrziavanie;
        private System.Windows.Forms.ProgressBar prgDodrziavanie;
        private System.Windows.Forms.Label lblGraf;
        private System.Windows.Forms.Panel pnlGraf;
        private System.Windows.Forms.TabPage tabPacient;
        private LiekoStraz.Karta kartaPacient;
        private System.Windows.Forms.Label lblMeno;
        private System.Windows.Forms.TextBox txtMeno;
        private System.Windows.Forms.Label lblAlergie;
        private System.Windows.Forms.TextBox txtAlergie;
        private System.Windows.Forms.Label lblKontakt;
        private System.Windows.Forms.TextBox txtKontakt;
        private System.Windows.Forms.Button btnUlozitPacienta;
        private LiekoStraz.Karta kartaNastavenia;
        private System.Windows.Forms.CheckBox chkZvuk;
        private System.Windows.Forms.Label lblTolerancia;
        private System.Windows.Forms.NumericUpDown numTolerancia;
        private System.Windows.Forms.Label lblMinut;
        private System.Windows.Forms.Button btnTlac;
        private LiekoStraz.Karta kartaInfo;
        private System.Windows.Forms.Label lblVyhlasenie;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslLieky;
        private System.Windows.Forms.ToolStripStatusLabel tsslZasoby;
        private System.Windows.Forms.ToolStripStatusLabel tsslSprava;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.Timer timerPripomienky;
        private System.Windows.Forms.ImageList imageListLieky;
        private System.Windows.Forms.ImageList imageListRiadky;
        private System.Windows.Forms.ColorDialog colorDialog;
        private System.Drawing.Printing.PrintDocument printDocument;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog;
    }
}
