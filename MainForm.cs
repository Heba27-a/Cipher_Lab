using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace CipherLab
{
    public partial class MainForm : Form
    {
        private readonly Color bg = Color.FromArgb(8, 12, 27);
        private readonly Color sidebarColor = Color.FromArgb(13, 19, 38);
        private readonly Color surface = Color.FromArgb(18, 27, 50);
        private readonly Color surface2 = Color.FromArgb(23, 34, 61);
        private readonly Color purple = Color.FromArgb(139, 92, 246);
        private readonly Color cyan = Color.FromArgb(34, 211, 238);
        private readonly Color white = Color.FromArgb(238, 243, 255);
        private readonly Color muted = Color.FromArgb(143, 157, 187);
        private Label titleLabel;
        private Label subtitleLabel;
        private Panel pageContent;
        private Button activeButton;
        private TableLayoutPanel dashboardLayout;

        public MainForm()
        {
            InitializeComponent();
            SuspendLayout();
            Controls.Clear();

            Text = "CIPHERLAB | Cryptography Laboratory";
            // Use the custom lock icon when Windows can create it; keep the form
            // launchable even if icon creation is unavailable on a particular PC.
            try { Icon = CyberIconFactory.CreateLockIcon(); }
            catch { Icon = SystemIcons.Application; }
            Size = new Size(1280, 800);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = true;
            WindowState = FormWindowState.Normal;
            BackColor = bg;
            ForeColor = white;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            DoubleBuffered = true;

            BuildMainLayout();
            ResumeLayout(true);

            // Build the first page after the form is actually shown. This avoids
            // creating a zero-sized dashboard before WinForms finishes layout.
            Shown += delegate
            {
                BeginInvoke((Action)delegate
                {
                    if (!IsDisposed && pageContent != null)
                        ShowDashboard();
                });
            };
        }

        private void BuildMainLayout()
        {
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 2;
            root.RowCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 255));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.BackColor = bg;
            Controls.Add(root);

            root.Controls.Add(BuildSidebar(), 0, 0);

            TableLayoutPanel main = new TableLayoutPanel();
            main.Dock = DockStyle.Fill;
            main.RowCount = 2;
            main.ColumnCount = 1;
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.BackColor = bg;
            root.Controls.Add(main, 1, 0);

            main.Controls.Add(BuildHeader(), 0, 0);

            pageContent = new CyberBackgroundPanel();
            pageContent.Dock = DockStyle.Fill;
            pageContent.AutoScroll = true;
            pageContent.BackColor = bg;
            pageContent.Padding = new Padding(30, 18, 30, 30);
            pageContent.SizeChanged += PageContent_SizeChanged;
            main.Controls.Add(pageContent, 0, 1);
        }

        private Panel BuildSidebar()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = sidebarColor;
            panel.Padding = new Padding(16, 20, 16, 18);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            panel.Controls.Add(layout);

            Panel brand = new Panel();
            brand.Dock = DockStyle.Fill;

            LockLogoControl mark = new LockLogoControl();
            mark.Location = new Point(2, 10);
            mark.Size = new Size(38, 48);
            brand.Controls.Add(mark);

            Label logo = new Label();
            logo.Text = "CIPHERLAB";
            logo.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            logo.ForeColor = white;
            logo.AutoSize = true;
            logo.Location = new Point(43, 21);
            brand.Controls.Add(logo);

            Label sub = new Label();
            sub.Text = "CRYPTOGRAPHY LAB";
            sub.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            sub.ForeColor = cyan;
            sub.AutoSize = true;
            sub.Location = new Point(47, 57);
            brand.Controls.Add(sub);

            Panel line = new Panel();
            line.BackColor = Color.FromArgb(42, 56, 87);
            line.Height = 1;
            line.Dock = DockStyle.Bottom;
            brand.Controls.Add(line);

            layout.Controls.Add(brand, 0, 0);

            FlowLayoutPanel nav = new FlowLayoutPanel();
            nav.Dock = DockStyle.Fill;
            nav.FlowDirection = FlowDirection.TopDown;
            nav.WrapContents = false;
            nav.AutoScroll = true;
            nav.Padding = new Padding(0, 18, 0, 0);
            nav.BackColor = sidebarColor;
            layout.Controls.Add(nav, 0, 1);

            AddNavigation(nav, "⌂", "Dashboard", ShowDashboard);
            AddNavigation(nav, "⌘", "Encryption Studio", ShowEncryption);
            AddNavigation(nav, "▤", "Algorithm Guide", ShowAlgorithms);

            Panel footer = new Panel();
            footer.Dock = DockStyle.Fill;

            Label statusDot = new Label();
            statusDot.Text = "●";
            statusDot.ForeColor = Color.FromArgb(74, 222, 128);
            statusDot.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            statusDot.AutoSize = true;
            statusDot.Location = new Point(2, 24);
            footer.Controls.Add(statusDot);

            Label status = new Label();
            status.Text = "SYSTEM READY";
            status.ForeColor = Color.FromArgb(74, 222, 128);
            status.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            status.AutoSize = true;
            status.Location = new Point(20, 26);
            footer.Controls.Add(status);

            Label version = new Label();
            version.Text = "CIPHERLAB  •  VERSION 2.0";
            version.ForeColor = muted;
            version.Font = new Font("Segoe UI", 7.5F);
            version.AutoSize = true;
            version.Location = new Point(2, 51);
            footer.Controls.Add(version);

            layout.Controls.Add(footer, 0, 2);
            return panel;
        }

        private void AddNavigation(FlowLayoutPanel nav, string glyph, string caption, Action action)
        {
            SidebarNavButton btn = new SidebarNavButton();
            btn.Caption = caption;
            btn.IconKind = caption == "Dashboard" ? "DASH" : caption == "Encryption Studio" ? "CIPHER" : "GUIDE";
            btn.Size = new Size(219, 52);
            btn.Margin = new Padding(0, 5, 0, 6);
            btn.BackColor = sidebarColor;
            btn.ForeColor = muted;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Click += delegate
            {
                if (activeButton != null)
                {
                    activeButton.BackColor = sidebarColor;
                    activeButton.ForeColor = muted;
                    SidebarNavButton old = activeButton as SidebarNavButton;
                    if (old != null) old.Active = false;
                }
                activeButton = btn;
                btn.Active = true;
                btn.BackColor = Color.FromArgb(28, 45, 83);
                btn.ForeColor = cyan;
                action();
            };
            btn.MouseEnter += delegate { if (btn != activeButton) { btn.Hovered = true; btn.Invalidate(); } };
            btn.MouseLeave += delegate { btn.Hovered = false; btn.Invalidate(); };
            nav.Controls.Add(btn);
            if (activeButton == null)
            {
                activeButton = btn;
                btn.Active = true;
                btn.BackColor = Color.FromArgb(28, 45, 83);
                btn.ForeColor = cyan;
            }
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = bg;
            header.Padding = new Padding(32, 20, 30, 10);

            titleLabel = new Label();
            titleLabel.Text = "Dashboard";
            titleLabel.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            titleLabel.ForeColor = white;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(32, 17);
            header.Controls.Add(titleLabel);

            subtitleLabel = new Label();
            subtitleLabel.Text = "Your secure space to explore classical cryptography.";
            subtitleLabel.Font = new Font("Segoe UI", 9.5F);
            subtitleLabel.ForeColor = muted;
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(35, 61);
            header.Controls.Add(subtitleLabel);

            Label tag = new Label();
            tag.Text = "●  CRYPTO LAB";
            tag.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            tag.ForeColor = cyan;
            tag.AutoSize = true;
            tag.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tag.Location = new Point(Width - 390, 31);
            header.Controls.Add(tag);

            return header;
        }

        private void SetPage(string title, string subtitle)
        {
            titleLabel.Text = title;
            subtitleLabel.Text = subtitle;
            pageContent.SuspendLayout();
            pageContent.AutoScrollPosition = Point.Empty;
            pageContent.Controls.Clear();
            dashboardLayout = null;
            pageContent.ResumeLayout(false);
        }

        private void PageContent_SizeChanged(object sender, EventArgs e)
        {
            ResizeDashboardLayout();
        }

        private void ResizeDashboardLayout()
        {
            if (pageContent == null || dashboardLayout == null || dashboardLayout.IsDisposed) return;
            int available = pageContent.ClientSize.Width - pageContent.Padding.Horizontal;
            if (pageContent.VerticalScroll.Visible)
                available -= SystemInformation.VerticalScrollBarWidth;
            if (available > 300 && dashboardLayout.Width != available)
                dashboardLayout.Width = available;
        }

        private Label MakeLabel(string text, float size, Color color, bool bold)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            label.ForeColor = color;
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            return label;
        }

        private Panel MakeCard(int height)
        {
            GlowPanel card = new GlowPanel();
            card.Height = height;
            card.BackColor = surface;
            card.BorderColor = Color.FromArgb(54, 72, 111);
            card.Radius = 14;
            card.Margin = new Padding(0, 0, 0, 18);
            card.Padding = new Padding(22);
            return card;
        }

        private Button MakeButton(string text, Color color)
        {
            GradientButton button = new GradientButton();
            button.Text = text;
            button.Height = 44;
            button.Width = 142;
            button.StartColor = color;
            button.EndColor = ControlPaint.Dark(color, 0.25F);
            button.ForeColor = white;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Margin = new Padding(0, 0, 10, 0);
            return button;
        }

        private TextBox MakeTextBox(bool multiline, bool readOnly)
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.Multiline = multiline;
            box.ReadOnly = readOnly;
            box.BackColor = Color.FromArgb(9, 15, 31);
            box.ForeColor = readOnly ? cyan : white;
            box.Font = new Font(multiline ? "Consolas" : "Segoe UI", multiline ? 11 : 10.5F);
            box.BorderStyle = BorderStyle.FixedSingle;
            box.ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None;
            return box;
        }

        private void ShowDashboard()
        {
            SetPage("Dashboard", "Your secure space to explore classical cryptography.");
            pageContent.SuspendLayout();

            TableLayoutPanel dashboard = new TableLayoutPanel();
            dashboard.Name = "dashboardLayout";
            dashboardLayout = dashboard;
            dashboard.Dock = DockStyle.Top;
            dashboard.AutoSize = true;
            dashboard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            dashboard.ColumnCount = 1;
            dashboard.RowCount = 5;
            dashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 260F));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 124F));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 188F));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            dashboard.BackColor = Color.Transparent;
            dashboard.Margin = new Padding(0);
            dashboard.SuspendLayout();
            pageContent.Controls.Add(dashboard);

            // 1) Welcome always stays at the top of the page.
            Panel welcomeBlock = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(0) };
            Label welcome = MakeLabel("Welcome to CIPHERLAB", 23, white, true);
            welcome.Location = new Point(2, 1);
            welcome.AutoSize = true;
            welcomeBlock.Controls.Add(welcome);
            Label intro = MakeLabel("Explore the art of secret messages in your own cryptography lab.", 9.5F, muted, false);
            intro.Location = new Point(5, 39);
            intro.AutoSize = true;
            welcomeBlock.Controls.Add(intro);
            dashboard.Controls.Add(welcomeBlock, 0, 0);

            // 2) Hero and illustration are separate opaque cards. The illustration
            // owns its whole column, so the old black/empty strip cannot cover it.
            TableLayoutPanel heroRow = new TableLayoutPanel();
            heroRow.Dock = DockStyle.Fill;
            heroRow.Margin = new Padding(0, 2, 0, 8);
            heroRow.ColumnCount = 2;
            heroRow.RowCount = 1;
            heroRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            heroRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            heroRow.BackColor = Color.Transparent;
            heroRow.SuspendLayout();
            dashboard.Controls.Add(heroRow, 0, 1);

            GlowPanel hero = new GlowPanel();
            hero.Dock = DockStyle.Fill;
            hero.Margin = new Padding(0, 0, 10, 0);
            hero.BackColor = Color.FromArgb(18, 31, 65);
            hero.BorderColor = Color.FromArgb(90, 112, 205);
            hero.Radius = 17;
            hero.Padding = new Padding(20);
            hero.SuspendLayout();
            heroRow.Controls.Add(hero, 0, 0);

            CyberIconBadge heroBadge = new CyberIconBadge("SHIELD", cyan);
            heroBadge.Size = new Size(42, 42);
            heroBadge.Location = new Point(21, 17);
            hero.Controls.Add(heroBadge);
            Label badge = MakeLabel("CIPHERLAB  /  CRYPTOGRAPHY WORKSPACE", 8.5F, cyan, true);
            badge.Location = new Point(75, 29);
            hero.Controls.Add(badge);
            Label heroTitle = MakeLabel("Turn plain text into\r\nsecret messages.", 18F, white, true);
            heroTitle.Location = new Point(23, 69);
            heroTitle.AutoSize = false;
            heroTitle.Size = new Size(300, 70);
            heroTitle.MaximumSize = new Size(1000, 70);
            heroTitle.TextAlign = ContentAlignment.MiddleLeft;
            heroTitle.UseMnemonic = false;
            hero.Controls.Add(heroTitle);

            Label heroText = MakeLabel("Choose a cipher, provide your key, and watch information transform.", 8.8F, muted, false);
            heroText.Location = new Point(25, 143);
            heroText.AutoSize = false;
            heroText.Size = new Size(300, 42);
            heroText.MaximumSize = new Size(1000, 42);
            heroText.TextAlign = ContentAlignment.TopLeft;
            heroText.UseMnemonic = false;
            hero.Controls.Add(heroText);

            GradientButton launch = (GradientButton)MakeButton("OPEN ENCRYPTION STUDIO   →", purple);
            launch.Size = new Size(230, 36);
            launch.Location = new Point(23, 194);
            launch.Click += delegate { ShowEncryption(); };
            hero.Controls.Add(launch);

            // Keep the headline fully visible at every supported window width.
            // The text area is measured from the actual card client area rather
            // than relying on a fixed 300px width that can clip on smaller screens.
            float appliedHeroFontSize = 0F;
            Action resizeHero = delegate
            {
                int textWidth = Math.Max(190, hero.ClientSize.Width - 48);
                heroTitle.Width = textWidth;
                heroTitle.Height = 70;
                float desiredFontSize = textWidth < 285 ? 16F : 18F;
                if (Math.Abs(appliedHeroFontSize - desiredFontSize) > 0.1F)
                {
                    Font oldHeroFont = heroTitle.Font;
                    heroTitle.Font = new Font("Segoe UI", desiredFontSize, FontStyle.Bold);
                    appliedHeroFontSize = desiredFontSize;
                    if (oldHeroFont != null) oldHeroFont.Dispose();
                }
                heroText.Width = textWidth;
                heroText.Height = 42;
                launch.Width = Math.Max(170, Math.Min(230, hero.ClientSize.Width - 46));
                launch.Left = 23;
                heroTitle.BringToFront();
                heroText.BringToFront();
                launch.BringToFront();
            };
            hero.Resize += delegate { resizeHero(); };
            resizeHero();

            CyberFeaturePanel artwork = new CyberFeaturePanel();
            artwork.Dock = DockStyle.Fill;
            artwork.Margin = new Padding(0);
            heroRow.Controls.Add(artwork, 1, 0);

            // 3) Three compact metric tiles.
            FlowLayoutPanel stats = new FlowLayoutPanel();
            stats.Dock = DockStyle.Fill;
            stats.WrapContents = false;
            stats.AutoScroll = false;
            stats.BackColor = Color.Transparent;
            stats.Padding = new Padding(0, 5, 0, 2);
            stats.Margin = new Padding(0);
            stats.SuspendLayout();
            dashboard.Controls.Add(stats, 0, 2);
            AddDashboardCard(stats, "02", "AVAILABLE ALGORITHMS", cyan, "NODES");
            AddDashboardCard(stats, "02", "CIPHER CATEGORIES", purple, "SHIELD");
            AddDashboardCard(stats, "READY", "WORKSPACE STATUS", Color.FromArgb(74, 222, 128), "LOCK");

            // 4) Algorithm preview cards, in the requested order.
            FlowLayoutPanel algorithms = new FlowLayoutPanel();
            algorithms.Dock = DockStyle.Fill;
            algorithms.WrapContents = false;
            algorithms.AutoScroll = false;
            algorithms.BackColor = Color.Transparent;
            algorithms.Padding = new Padding(0, 4, 0, 4);
            algorithms.Margin = new Padding(0);
            algorithms.SuspendLayout();
            dashboard.Controls.Add(algorithms, 0, 3);
            AddDashboardInfoCard(algorithms, "01  /  SUBSTITUTION", "Vigenere Cipher",
                "Uses a repeating keyword to shift letters in the original message.",
                "KEY  •  A-Z LETTERS", cyan, "KEY");
            AddDashboardInfoCard(algorithms, "02  /  TRANSPOSITION", "Rail Fence Cipher",
                "Rearranges characters through a zigzag pattern across rails.",
                "KEY  •  NUMBER OF RAILS", purple, "RAILS");

            GlowPanel disclaimer = new GlowPanel();
            disclaimer.Dock = DockStyle.Fill;
            disclaimer.Margin = new Padding(0, 4, 0, 5);
            disclaimer.BackColor = Color.FromArgb(17, 25, 46);
            disclaimer.BorderColor = Color.FromArgb(48, 68, 110);
            disclaimer.Radius = 10;
            CyberIconBadge infoIcon = new CyberIconBadge("INFO", cyan);
            infoIcon.Size = new Size(30, 30);
            infoIcon.Location = new Point(14, 14);
            disclaimer.Controls.Add(infoIcon);
            Label note = MakeLabel("LEARNING NOTE   Classical ciphers are for learning and should not protect real sensitive data.", 8.5F, muted, false);
            note.Location = new Point(55, 20);
            note.MaximumSize = new Size(900, 32);
            note.AutoSize = true;
            disclaimer.Controls.Add(note);
            dashboard.Controls.Add(disclaimer, 0, 4);

            // Finish one batched layout pass. Suspending nested containers prevents
            // repeated measure/arrange passes while the dashboard controls are added.
            hero.ResumeLayout(true);
            heroRow.ResumeLayout(true);
            stats.ResumeLayout(true);
            algorithms.ResumeLayout(true);
            dashboard.ResumeLayout(true);
            pageContent.ResumeLayout(true);
            ResizeDashboardLayout();
        }

        private void AddDashboardInfoCard(FlowLayoutPanel parent, string category, string name,
            string description, string keyText, Color accent, string iconKind)
        {
            GlowPanel card = new GlowPanel();
            card.Size = new Size(365, 178);
            card.BackColor = Color.FromArgb(17, 27, 51);
            card.BorderColor = Color.FromArgb(56, 78, 125);
            card.Radius = 14;
            card.Margin = new Padding(0, 0, 14, 4);

            CyberIconBadge icon = new CyberIconBadge(iconKind, accent);
            icon.Size = new Size(48, 48);
            icon.Location = new Point(292, 16);
            card.Controls.Add(icon);
            Label type = MakeLabel(category, 8.2F, accent, true);
            type.Location = new Point(19, 18);
            card.Controls.Add(type);
            Label heading = MakeLabel(name, 15.5F, white, true);
            heading.Location = new Point(19, 52);
            card.Controls.Add(heading);
            Label details = MakeLabel(description, 9.2F, muted, false);
            details.Location = new Point(21, 88);
            details.MaximumSize = new Size(300, 38);
            details.AutoSize = true;
            card.Controls.Add(details);
            Label key = MakeLabel(keyText, 8, accent, true);
            key.Location = new Point(21, 145);
            card.Controls.Add(key);
            parent.Controls.Add(card);
            Action resizeCard = delegate
            {
                if (parent.ClientSize.Width > 0)
                {
                    card.Width = Math.Max(250, (parent.ClientSize.Width - 22) / 2);
                    icon.Left = card.Width - 70;
                    details.MaximumSize = new Size(Math.Max(190, card.Width - 88), 42);
                }
            };
            parent.SizeChanged += delegate { resizeCard(); };
            resizeCard();
        }

        private void AddDashboardCard(FlowLayoutPanel parent, string value, string caption, Color accent, string iconKind)
        {
            GlowPanel card = new GlowPanel();
            card.Size = new Size(235, 112);
            card.BackColor = Color.FromArgb(17, 27, 51);
            card.BorderColor = Color.FromArgb(56, 78, 125);
            card.Radius = 13;
            card.Margin = new Padding(0, 0, 14, 5);

            CyberIconBadge icon = new CyberIconBadge(iconKind, accent);
            icon.Size = new Size(42, 42);
            icon.Location = new Point(174, 16);
            card.Controls.Add(icon);
            Label number = MakeLabel(value, 22, accent, true);
            number.Location = new Point(18, 18);
            card.Controls.Add(number);
            Label title = MakeLabel(caption, 8, muted, true);
            title.Location = new Point(20, 76);
            card.Controls.Add(title);
            parent.Controls.Add(card);
            Action resizeCard = delegate
            {
                if (parent.ClientSize.Width > 0)
                {
                    card.Width = Math.Max(185, (parent.ClientSize.Width - 36) / 3);
                    icon.Left = card.Width - 61;
                    title.MaximumSize = new Size(Math.Max(120, card.Width - 30), 28);
                }
            };
            parent.SizeChanged += delegate { resizeCard(); };
            resizeCard();
        }

        private void ShowEncryption()
        {
            SetPage("Encryption Studio", "Configure your cipher, provide a key and process your message.");

            GlowPanel workspace = new GlowPanel();
            workspace.Dock = DockStyle.Top;
            workspace.Height = 590;
            workspace.BackColor = surface;
            workspace.BorderColor = Color.FromArgb(61, 79, 122);
            workspace.Radius = 15;
            workspace.Padding = new Padding(24);
            pageContent.Controls.Add(workspace);

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Fill;
            form.ColumnCount = 1;
            form.RowCount = 10;
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            form.BackColor = surface;
            workspace.Controls.Add(form);

            Label algorithmLabel = MakeLabel("01   SELECT ALGORITHM", 9, cyan, true);
            form.Controls.Add(algorithmLabel, 0, 0);

            ComboBox algorithm = new ComboBox();
            algorithm.Dock = DockStyle.Fill;
            algorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            algorithm.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            algorithm.BackColor = Color.FromArgb(9, 15, 31);
            algorithm.ForeColor = white;
            algorithm.Items.Add("Vigenere Cipher");
            algorithm.Items.Add("Rail Fence Cipher");
            algorithm.SelectedIndex = 0;
            form.Controls.Add(algorithm, 0, 1);

            Label inputLabel = MakeLabel("02   INPUT MESSAGE", 9, white, true);
            form.Controls.Add(inputLabel, 0, 2);

            TextBox plaintext = MakeTextBox(true, false);
            form.Controls.Add(plaintext, 0, 3);

            Label keyLabel = MakeLabel("03   ENCRYPTION KEY  •  A-Z", 9, white, true);
            form.Controls.Add(keyLabel, 0, 4);

            TextBox key = MakeTextBox(false, false);
            form.Controls.Add(key, 0, 5);

            Label keyHint = MakeLabel("Enter an English keyword, for example: LEMON", 8.5F, muted, false);
            form.Controls.Add(keyHint, 0, 6);

            Label outputLabel = MakeLabel("04   RESULT", 9, cyan, true);
            form.Controls.Add(outputLabel, 0, 7);

            TextBox output = MakeTextBox(true, true);
            form.Controls.Add(output, 0, 8);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.LeftToRight;
            buttons.WrapContents = false;
            buttons.Padding = new Padding(0, 12, 0, 0);
            buttons.BackColor = surface;

            Button encrypt = MakeButton("⚡  ENCRYPT", purple);
            Button decrypt = MakeButton("↻  DECRYPT", Color.FromArgb(12, 145, 166));
            Button copy = MakeButton("▣  COPY", Color.FromArgb(61, 79, 112));
            Button clear = MakeButton("✕  CLEAR", Color.FromArgb(76, 88, 113));
            buttons.Controls.Add(encrypt);
            buttons.Controls.Add(decrypt);
            buttons.Controls.Add(copy);
            buttons.Controls.Add(clear);
            form.Controls.Add(buttons, 0, 9);

            algorithm.SelectedIndexChanged += delegate
            {
                key.Clear();
                output.Clear();
                if (algorithm.SelectedIndex == 0)
                {
                    keyLabel.Text = "03   ENCRYPTION KEY  •  A-Z";
                    keyHint.Text = "Enter an English keyword, for example: LEMON";
                }
                else
                {
                    keyLabel.Text = "03   NUMBER OF RAILS";
                    keyHint.Text = "Enter a number between 2 and the message length, for example: 3";
                }
            };

            encrypt.Click += delegate
            {
                try
                {
                    if (algorithm.SelectedIndex == 0)
                        output.Text = CipherLab.Algorithms.VigenereCipher.Encrypt(plaintext.Text, key.Text);
                    else
                    {
                        int rails;
                        if (!int.TryParse(key.Text, out rails))
                            throw new ArgumentException("Rail Fence key must be a valid number.");
                        output.Text = CipherLab.Algorithms.RailFenceCipher.Encrypt(plaintext.Text, rails);
                    }
                    outputLabel.Text = "04   CIPHERTEXT OUTPUT";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Encryption Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            decrypt.Click += delegate
            {
                try
                {
                    if (algorithm.SelectedIndex == 0)
                        output.Text = CipherLab.Algorithms.VigenereCipher.Decrypt(plaintext.Text, key.Text);
                    else
                    {
                        int rails;
                        if (!int.TryParse(key.Text, out rails))
                            throw new ArgumentException("Rail Fence key must be a valid number.");
                        output.Text = CipherLab.Algorithms.RailFenceCipher.Decrypt(plaintext.Text, rails);
                    }
                    outputLabel.Text = "04   DECRYPTED OUTPUT";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Decryption Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            copy.Click += delegate
            {
                if (!string.IsNullOrEmpty(output.Text))
                {
                    Clipboard.SetText(output.Text);
                    MessageBox.Show("Result copied successfully!", "CIPHERLAB", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else MessageBox.Show("There is no result to copy.", "CIPHERLAB", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            clear.Click += delegate
            {
                plaintext.Clear();
                key.Clear();
                output.Clear();
                outputLabel.Text = "04   RESULT";
                plaintext.Focus();
            };
        }

        private void ShowAlgorithms()
        {
            SetPage("Algorithm Guide", "Understand the ideas behind the ciphers included in this lab.");

            TableLayoutPanel guide = new TableLayoutPanel();
            guide.Dock = DockStyle.Top;
            guide.AutoSize = true;
            guide.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            guide.ColumnCount = 1;
            guide.RowCount = 3;
            guide.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            guide.RowStyles.Add(new RowStyle(SizeType.Absolute, 245F));
            guide.RowStyles.Add(new RowStyle(SizeType.Absolute, 245F));
            guide.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
            guide.BackColor = Color.Transparent;
            pageContent.Controls.Add(guide);

            Panel vigenere = CreateAlgorithmGuideCard("01  /  SUBSTITUTION CIPHER", "Vigenere Cipher",
                "A polyalphabetic substitution cipher that uses a repeating keyword to determine the shift applied to each alphabetic character.\n\nKEY FORMAT     English letters A-Z\nEXAMPLE KEY    LEMON", cyan, "KEY");
            Panel rail = CreateAlgorithmGuideCard("02  /  TRANSPOSITION CIPHER", "Rail Fence Cipher",
                "A transposition cipher that rearranges characters by writing the message in a zigzag pattern across a selected number of rails.\n\nKEY FORMAT     Integer number of rails\nEXAMPLE KEY    3", purple, "RAILS");
            GlowPanel note = new GlowPanel();
            note.Dock = DockStyle.Fill;
            note.Margin = new Padding(0, 5, 0, 12);
            note.BackColor = Color.FromArgb(20, 27, 48);
            note.BorderColor = Color.FromArgb(49, 66, 105);
            note.Radius = 12;
            CyberIconBadge infoIcon = new CyberIconBadge("INFO", cyan);
            infoIcon.Location = new Point(18, 20);
            infoIcon.Size = new Size(42, 42);
            note.Controls.Add(infoIcon);
            Label noteTitle = MakeLabel("WHY TWO DIFFERENT CIPHER TYPES?", 9, cyan, true);
            noteTitle.Location = new Point(75, 19);
            note.Controls.Add(noteTitle);
            Label noteText = MakeLabel("Vigenere changes the letters, while Rail Fence changes their positions. Together, they demonstrate two fundamental approaches in classical cryptography.", 9.2F, muted, false);
            noteText.Location = new Point(77, 47);
            noteText.MaximumSize = new Size(850, 38);
            noteText.AutoSize = true;
            note.Controls.Add(noteText);
            guide.Controls.Add(vigenere, 0, 0);
            guide.Controls.Add(rail, 0, 1);
            guide.Controls.Add(note, 0, 2);
        }

        private Panel CreateAlgorithmGuideCard(string category, string name, string description, Color accent, string iconKind)
        {
            GlowPanel card = new GlowPanel();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 0, 12);
            card.Padding = new Padding(24);
            card.BackColor = Color.FromArgb(17, 27, 51);
            card.BorderColor = Color.FromArgb(65, 91, 145);
            card.Radius = 15;
            CyberIconBadge icon = new CyberIconBadge(iconKind, accent);
            icon.Size = new Size(58, 58);
            icon.Location = new Point(25, 26);
            card.Controls.Add(icon);
            Label type = MakeLabel(category, 9, accent, true);
            type.Location = new Point(105, 26);
            card.Controls.Add(type);
            Label heading = MakeLabel(name, 20, white, true);
            heading.Location = new Point(105, 58);
            card.Controls.Add(heading);
            Label details = MakeLabel(description, 9.4F, muted, false);
            details.Location = new Point(107, 101);
            details.MaximumSize = new Size(900, 125);
            details.AutoSize = true;
            card.Controls.Add(details);
            return card;
        }

        private void AddAlgorithmCard(string category, string name, string description, Color accent)
        {
            Panel card = MakeCard(245);
            card.Dock = DockStyle.Top;
            card.Padding = new Padding(24);

            CyberIconBadge icon = new CyberIconBadge(name.StartsWith("Vigenere") ? "KEY" : "RAILS", accent);
            icon.Size = new Size(54, 54);
            icon.Location = new Point(24, 22);
            card.Controls.Add(icon);

            Label type = MakeLabel(category, 9, accent, true);
            type.Location = new Point(94, 24);
            card.Controls.Add(type);

            Label heading = MakeLabel(name, 19, white, true);
            heading.Location = new Point(94, 55);
            card.Controls.Add(heading);

            Label details = MakeLabel(description, 9.2F, muted, false);
            details.Location = new Point(96, 98);
            details.MaximumSize = new Size(900, 115);
            details.AutoSize = true;
            card.Controls.Add(details);

            pageContent.Controls.Add(card);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }


    // Rich decorative cyber artwork. Background contains shapes only, never text.
    internal class CyberBackgroundPanel : Panel
    {
        private Bitmap cachedBackground;
        private readonly Timer cacheRefreshTimer;

        public CyberBackgroundPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            // Rebuild expensive decorative artwork only after resizing has settled.
            cacheRefreshTimer = new Timer();
            cacheRefreshTimer.Interval = 180;
            cacheRefreshTimer.Tick += delegate
            {
                cacheRefreshTimer.Stop();
                if (cachedBackground != null) { cachedBackground.Dispose(); cachedBackground = null; }
                Invalidate();
            };
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (cachedBackground != null && cacheRefreshTimer != null)
            {
                cacheRefreshTimer.Stop();
                cacheRefreshTimer.Start();
            }
            else if (cachedBackground == null) Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (cacheRefreshTimer != null) { cacheRefreshTimer.Stop(); cacheRefreshTimer.Dispose(); }
                if (cachedBackground != null) { cachedBackground.Dispose(); cachedBackground = null; }
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;
            if (cachedBackground == null)
            {
                // A 75% cache is visually crisp for background decoration and
                // substantially cheaper to render and move than a full-size bitmap.
                int cacheWidth = Math.Max(1, (int)(Width * 0.75f));
                int cacheHeight = Math.Max(1, (int)(Height * 0.75f));
                cachedBackground = new Bitmap(cacheWidth, cacheHeight, PixelFormat.Format32bppPArgb);
                using (Graphics cacheGraphics = Graphics.FromImage(cachedBackground))
                {
                    cacheGraphics.ScaleTransform(cacheWidth / (float)Width, cacheHeight / (float)Height);
                    RenderBackground(cacheGraphics);
                }
            }
            e.Graphics.DrawImage(cachedBackground, ClientRectangle);
        }

        private void RenderBackground(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Default;

            // Soft cyan and violet light blooms behind the content.
            DrawGlow(g, new Rectangle(Math.Max(Width - 520, 0), 15, 470, 470), Color.FromArgb(38, 34, 211, 238));
            DrawGlow(g, new Rectangle(5, Math.Max(Height - 390, 0), 350, 350), Color.FromArgb(34, 139, 92, 246));
            DrawGlow(g, new Rectangle(Math.Max(Width / 2 - 160, 0), Math.Max(Height - 270, 0), 300, 300), Color.FromArgb(18, 34, 211, 238));

            // Prominent geometric cyber artwork in the open right-hand area.
            // Shapes only: no labels, numbers or decorative text in the background.
            int shieldX = Math.Max(Width - 365, 30);
            int shieldY = 105;
            DrawGlow(g, new Rectangle(Math.Max(Width - 440, 0), 75, 390, 390), Color.FromArgb(64, 34, 211, 238));
            DrawShield(g, shieldX, shieldY, 255, Color.FromArgb(155, 34, 211, 238));
            DrawHexagon(g, Math.Max(Width - 315, 15), 405, 92, Color.FromArgb(125, 139, 92, 246));
            DrawHexagon(g, Math.Max(Width - 175, 15), 520, 50, Color.FromArgb(115, 34, 211, 238));
            DrawHexagon(g, 35, Math.Max(Height - 220, 20), 54, Color.FromArgb(92, 34, 211, 238));
            DrawHexagon(g, 115, Math.Max(Height - 145, 20), 27, Color.FromArgb(90, 139, 92, 246));

            // Orbit rings and a second floating lock motif make the empty side feel designed.
            int orbitX = Math.Max(Width - 430, 8);
            using (Pen orbitA = new Pen(Color.FromArgb(105, 34, 211, 238), 2.0F))
            using (Pen orbitB = new Pen(Color.FromArgb(95, 139, 92, 246), 1.5F))
            using (Pen orbitC = new Pen(Color.FromArgb(65, 238, 243, 255), 1.0F))
            {
                g.DrawEllipse(orbitA, orbitX + 10, 52, 330, 330);
                g.DrawEllipse(orbitB, orbitX + 42, 84, 266, 266);
                g.DrawArc(orbitC, orbitX - 8, 115, 365, 205, 205, 135);
                g.DrawArc(orbitA, orbitX + 72, 18, 190, 390, 35, 285);
            }
            using (Brush nodeGlow = new SolidBrush(Color.FromArgb(90, 34, 211, 238)))
            using (Brush node = new SolidBrush(Color.FromArgb(220, 34, 211, 238)))
            {
                Point[] nodes = new Point[] { new Point(orbitX + 28, 190), new Point(orbitX + 324, 125), new Point(orbitX + 280, 370), new Point(orbitX + 82, 420) };
                foreach (Point pt in nodes)
                {
                    g.FillEllipse(nodeGlow, pt.X - 10, pt.Y - 10, 20, 20);
                    g.FillEllipse(node, pt.X - 3, pt.Y - 3, 6, 6);
                }
            }
            // Larger floating hexagons around the shield, with varied scale and opacity.
            DrawHexagon(g, Math.Max(Width - 120, 10), 72, 30, Color.FromArgb(130, 34, 211, 238));
            DrawHexagon(g, Math.Max(Width - 85, 10), 245, 22, Color.FromArgb(110, 139, 92, 246));
            DrawHexagon(g, Math.Max(Width - 395, 10), 455, 34, Color.FromArgb(105, 34, 211, 238));

            // Decorative circuit traces, nodes and glowing connection points.
            using (Pen cyan = new Pen(Color.FromArgb(135, 34, 211, 238), 2.0F))
            using (Pen violet = new Pen(Color.FromArgb(125, 139, 92, 246), 1.8F))
            {
                Point[][] paths = new Point[][]
                {
                    new Point[] { new Point(0, 92), new Point(48, 92), new Point(78, 122), new Point(78, 205), new Point(132, 259) },
                    new Point[] { new Point(0, 300), new Point(38, 300), new Point(68, 330), new Point(68, 390) },
                    new Point[] { new Point(Width - 1, 125), new Point(Width - 72, 125), new Point(Width - 105, 158), new Point(Width - 105, 245) },
                    new Point[] { new Point(Width - 1, 350), new Point(Width - 65, 350), new Point(Width - 98, 383), new Point(Width - 98, 460) },
                    new Point[] { new Point(155, Height - 1), new Point(155, Height - 65), new Point(205, Height - 115), new Point(300, Height - 115) }
                };
                for (int i = 0; i < paths.Length; i++)
                {
                    Pen pen = i % 2 == 0 ? cyan : violet;
                    g.DrawLines(pen, paths[i]);
                    Point node = paths[i][paths[i].Length - 1];
                    using (Brush halo = new SolidBrush(Color.FromArgb(42, pen.Color)))
                        g.FillEllipse(halo, node.X - 10, node.Y - 10, 20, 20);
                    using (Brush dot = new SolidBrush(Color.FromArgb(205, pen.Color)))
                        g.FillEllipse(dot, node.X - 3, node.Y - 3, 6, 6);
                }
            }

            // Hexagonal mesh on the far right and small floating geometric marks.
            for (int row = 0; row < 5; row++)
                for (int col = 0; col < 4; col++)
                    DrawHexagon(g, Math.Max(Width - 210 + col * 48, 4), 28 + row * 52, 18,
                        Color.FromArgb((row + col) % 2 == 0 ? 78 : 58, 34, 211, 238));

            using (Pen ring = new Pen(Color.FromArgb(62, 139, 92, 246), 1.5F))
            using (Pen ring2 = new Pen(Color.FromArgb(52, 34, 211, 238), 1.2F))
            {
                g.DrawEllipse(ring, Math.Max(Width - 455, 8), 330, 46, 46);
                g.DrawEllipse(ring2, Math.Max(Width - 470, 8), 345, 16, 16);
                g.DrawArc(ring2, Math.Max(Width - 365, 8), 30, 82, 82, 205, 245);
                g.DrawArc(ring, 24, Math.Max(Height - 315, 8), 100, 100, 30, 285);
            }

            // Corner framing and dotted texture.
            using (Pen frame = new Pen(Color.FromArgb(76, 34, 211, 238), 1.3F))
            {
                int k = 34;
                g.DrawLine(frame, 8, 8, 8 + k, 8); g.DrawLine(frame, 8, 8, 8, 8 + k);
                g.DrawLine(frame, Width - 8 - k, 8, Width - 8, 8); g.DrawLine(frame, Width - 8, 8, Width - 8, 8 + k);
                g.DrawLine(frame, 8, Height - 8, 8 + k, Height - 8); g.DrawLine(frame, 8, Height - 8 - k, 8, Height - 8);
                g.DrawLine(frame, Width - 8 - k, Height - 8, Width - 8, Height - 8);
                g.DrawLine(frame, Width - 8, Height - 8 - k, Width - 8, Height - 8);
            }
            using (Brush dots = new SolidBrush(Color.FromArgb(54, 143, 157, 187)))
            {
                for (int x = 12; x < 125; x += 14)
                    for (int y = 70; y < 170; y += 14)
                        g.FillEllipse(dots, x, y, 2, 2);
                for (int x = Math.Max(Width - 125, 10); x < Width - 12; x += 14)
                    for (int y = Math.Max(Height - 125, 10); y < Height - 12; y += 14)
                        g.FillEllipse(dots, x, y, 2, 2);
            }
        }

        private void DrawGlow(Graphics g, Rectangle bounds, Color center)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(bounds);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = center;
                    brush.SurroundColors = new Color[] { Color.FromArgb(0, center.R, center.G, center.B) };
                    g.FillPath(brush, path);
                }
            }
        }

        private void DrawShield(Graphics g, int x, int y, int size, Color color)
        {
            Point[] shield = new Point[]
            {
                new Point(x + size / 2, y), new Point(x + size - 12, y + 25),
                new Point(x + size - 20, y + (int)(size * 0.63)),
                new Point(x + size / 2, y + size), new Point(x + 20, y + (int)(size * 0.63)),
                new Point(x + 12, y + 25)
            };
            using (Pen outerGlow = new Pen(Color.FromArgb(24, color), 8F))
                g.DrawPolygon(outerGlow, shield);
            using (Pen pen = new Pen(color, 2.5F))
            {
                g.DrawPolygon(pen, shield);
                g.DrawLine(pen, x + size / 2, y + 42, x + size / 2, y + size - 38);
                g.DrawLine(pen, x + 45, y + size / 2, x + size - 45, y + size / 2);
            }
            // Lock symbol inside the shield.
            Rectangle body = new Rectangle(x + size / 2 - 31, y + size / 2 - 2, 62, 48);
            using (Pen lockPen = new Pen(Color.FromArgb(100, 139, 92, 246), 4F))
                g.DrawArc(lockPen, body.X + 10, body.Y - 38, 42, 54, 180, 180);
            using (Pen lockOutline = new Pen(Color.FromArgb(115, 34, 211, 238), 2F))
            using (SolidBrush lockFill = new SolidBrush(Color.FromArgb(18, 34, 211, 238)))
            using (GraphicsPath lockPath = RoundedRect(body, 9))
            {
                g.FillPath(lockFill, lockPath);
                g.DrawPath(lockOutline, lockPath);
            }
            using (Brush key = new SolidBrush(Color.FromArgb(145, 34, 211, 238)))
            {
                g.FillEllipse(key, x + size / 2 - 5, y + size / 2 + 12, 10, 10);
                g.FillRectangle(key, x + size / 2 - 2, y + size / 2 + 20, 4, 12);
            }
        }

        private void DrawHexagon(Graphics g, int x, int y, int radius, Color color)
        {
            PointF[] points = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                double angle = Math.PI / 3 * i - Math.PI / 6;
                points[i] = new PointF(x + radius + (float)(radius * Math.Cos(angle)), y + radius + (float)(radius * Math.Sin(angle)));
            }
            using (Pen pen = new Pen(color, 1.6F)) g.DrawPolygon(pen, points);
        }

        private GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // Creates a real Windows title-bar icon (not just an icon inside the form).
    internal static class CyberIconFactory
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        public static Icon CreateLockIcon()
        {
            using (Bitmap bitmap = new Bitmap(64, 64))
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(10, 17, 38));
                using (Pen halo = new Pen(Color.FromArgb(90, 34, 211, 238), 4))
                    g.DrawEllipse(halo, 5, 5, 54, 54);
                using (Pen shackle = new Pen(Color.FromArgb(255, 34, 211, 238), 6))
                    g.DrawArc(shackle, 19, 10, 26, 32, 180, 180);
                using (GraphicsPath body = new GraphicsPath())
                {
                    body.AddArc(13, 27, 12, 12, 180, 90);
                    body.AddArc(39, 27, 12, 12, 270, 90);
                    body.AddArc(39, 48, 12, 12, 0, 90);
                    body.AddArc(13, 48, 12, 12, 90, 90);
                    body.CloseFigure();
                    using (SolidBrush fill = new SolidBrush(Color.FromArgb(255, 139, 92, 246)))
                        g.FillPath(fill, body);
                    using (Pen edge = new Pen(Color.FromArgb(255, 238, 243, 255), 2))
                        g.DrawPath(edge, body);
                }
                using (SolidBrush key = new SolidBrush(Color.White))
                {
                    g.FillEllipse(key, 29, 34, 7, 7);
                    g.FillRectangle(key, 31, 40, 3, 8);
                }
                IntPtr handle = bitmap.GetHicon();
                try { return (Icon)Icon.FromHandle(handle).Clone(); }
                finally { DestroyIcon(handle); }
            }
        }
    }

    // Crisp vector badges: lock, shield, key, rails, nodes and info symbols.
    internal class CyberIconBadge : Control
    {
        public string Kind { get; private set; }
        public Color Accent { get; private set; }
        public CyberIconBadge(string kind, Color accent)
        {
            Kind = kind; Accent = accent;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(2, 2, Width - 5, Height - 5);
            using (GraphicsPath p = Round(r, 10))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(28, Accent))) g.FillPath(b, p);
            using (GraphicsPath p = Round(r, 10))
            using (Pen edge = new Pen(Color.FromArgb(125, Accent), 1.2f)) g.DrawPath(edge, p);
            float cx = Width / 2f, cy = Height / 2f;
            using (Pen pen = new Pen(Accent, Math.Max(1.8f, Width / 22f)))
            using (Pen pale = new Pen(Color.FromArgb(225, 238, 243, 255), Math.Max(1.5f, Width / 26f)))
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(55, Accent)))
            {
                pen.LineJoin = LineJoin.Round; pale.LineJoin = LineJoin.Round;
                if (Kind == "LOCK")
                {
                    g.DrawArc(pen, cx - 9, cy - 14, 18, 22, 180, 180);
                    using (GraphicsPath body = Round(new RectangleF(cx - 13, cy - 3, 26, 20), 4)) { g.FillPath(fill, body); g.DrawPath(pen, body); }
                    using (SolidBrush keyDot = new SolidBrush(Color.FromArgb(225, 238, 243, 255))) g.FillEllipse(keyDot, cx - 2, cy + 3, 4, 4); g.DrawLine(pale, cx, cy + 7, cx, cy + 11);
                }
                else if (Kind == "SHIELD")
                {
                    PointF[] pts = { new PointF(cx, cy - 15), new PointF(cx + 13, cy - 9), new PointF(cx + 11, cy + 6), new PointF(cx, cy + 16), new PointF(cx - 11, cy + 6), new PointF(cx - 13, cy - 9) };
                    g.DrawPolygon(pen, pts); g.DrawLine(pale, cx - 6, cy, cx - 1, cy + 5); g.DrawLine(pale, cx - 1, cy + 5, cx + 8, cy - 6);
                }
                else if (Kind == "KEY")
                {
                    g.DrawEllipse(pen, cx - 14, cy - 8, 16, 16); g.DrawLine(pen, cx + 1, cy, cx + 15, cy); g.DrawLine(pen, cx + 9, cy, cx + 9, cy + 6); g.DrawLine(pen, cx + 14, cy, cx + 14, cy + 4);
                }
                else if (Kind == "RAILS")
                {
                    for (int i = 0; i < 3; i++) { float y = cy - 10 + i * 10; g.DrawLine(pen, cx - 14, y, cx + 14, y); }
                    g.DrawLine(pale, cx - 9, cy - 10, cx + 8, cy + 10); g.DrawLine(pale, cx + 8, cy - 10, cx - 9, cy + 10);
                }
                else if (Kind == "NODES")
                {
                    PointF[] pts = { new PointF(cx, cy - 13), new PointF(cx - 12, cy + 9), new PointF(cx + 12, cy + 9) };
                    g.DrawLine(pen, pts[0], pts[1]); g.DrawLine(pen, pts[1], pts[2]); g.DrawLine(pen, pts[2], pts[0]);
                    foreach (PointF pt in pts) { g.FillEllipse(fill, pt.X - 4, pt.Y - 4, 8, 8); g.DrawEllipse(pen, pt.X - 4, pt.Y - 4, 8, 8); }
                }
                else
                {
                    g.DrawEllipse(pen, cx - 11, cy - 11, 22, 22); g.DrawLine(pen, cx, cy - 5, cx, cy + 2); using (SolidBrush infoDot = new SolidBrush(Accent)) g.FillEllipse(infoDot, cx - 1.5f, cy + 6, 3, 3);
                }
            }
        }
        private GraphicsPath Round(Rectangle r, int radius) { return Round(new RectangleF(r.X, r.Y, r.Width, r.Height), radius); }
        private GraphicsPath Round(RectangleF r, int radius)
        {
            float d = radius * 2; GraphicsPath p = new GraphicsPath(); p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90); p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
        }
    }

    // A dedicated illustration column keeps the right side intentional and visible.
    internal class CyberFeaturePanel : Panel
    {
        private Bitmap cachedArtwork;
        private readonly Timer cacheRefreshTimer;

        public CyberFeaturePanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.FromArgb(10, 18, 39);
            cacheRefreshTimer = new Timer();
            cacheRefreshTimer.Interval = 180;
            cacheRefreshTimer.Tick += delegate
            {
                cacheRefreshTimer.Stop();
                if (cachedArtwork != null) { cachedArtwork.Dispose(); cachedArtwork = null; }
                Invalidate();
            };
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (cachedArtwork != null && cacheRefreshTimer != null)
            {
                cacheRefreshTimer.Stop();
                cacheRefreshTimer.Start();
            }
            else if (cachedArtwork == null) Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (cacheRefreshTimer != null) { cacheRefreshTimer.Stop(); cacheRefreshTimer.Dispose(); }
                if (cachedArtwork != null) { cachedArtwork.Dispose(); cachedArtwork = null; }
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 30 || Height < 30) return;
            if (cachedArtwork == null)
            {
                int cacheWidth = Math.Max(1, (int)(Width * 0.75f));
                int cacheHeight = Math.Max(1, (int)(Height * 0.75f));
                cachedArtwork = new Bitmap(cacheWidth, cacheHeight, PixelFormat.Format32bppPArgb);
                using (Graphics cacheGraphics = Graphics.FromImage(cachedArtwork))
                {
                    cacheGraphics.ScaleTransform(cacheWidth / (float)Width, cacheHeight / (float)Height);
                    RenderArtwork(cacheGraphics);
                }
            }
            e.Graphics.DrawImage(cachedArtwork, ClientRectangle);
        }

        private void RenderArtwork(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Default;
            int w = Width, h = Height;
            if (w < 30 || h < 30) return;

            using (GraphicsPath card = Rounded(new Rectangle(1, 1, w - 3, h - 3), 17))
            using (LinearGradientBrush bg = new LinearGradientBrush(new Rectangle(0, 0, w, h), Color.FromArgb(18, 34, 72), Color.FromArgb(12, 18, 43), 35F))
            using (Pen edge = new Pen(Color.FromArgb(155, 48, 210, 235), 1.5F))
            {
                g.FillPath(bg, card);
                g.DrawPath(edge, card);
            }

            // soft radial lighting behind the main emblem
            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(w * .16f, h * .08f, w * .68f, h * .82f);
                using (PathGradientBrush glow = new PathGradientBrush(glowPath))
                {
                    glow.CenterColor = Color.FromArgb(95, 34, 211, 238);
                    glow.SurroundColors = new Color[] { Color.FromArgb(0, 34, 211, 238) };
                    g.FillPath(glow, glowPath);
                }
            }

            float cx = w * .52f, cy = h * .48f;
            float scale = Math.Min(w / 270f, h / 235f);
            float r1 = 82 * scale, r2 = 66 * scale;
            using (Pen orbitC = new Pen(Color.FromArgb(145, 34, 211, 238), 1.8F))
            using (Pen orbitP = new Pen(Color.FromArgb(125, 139, 92, 246), 1.6F))
            using (Pen orbitW = new Pen(Color.FromArgb(65, 220, 235, 255), 1F))
            {
                g.DrawEllipse(orbitC, cx - r1, cy - r1, 2 * r1, 2 * r1);
                g.DrawEllipse(orbitP, cx - r2, cy - r2, 2 * r2, 2 * r2);
                g.DrawArc(orbitW, cx - r1 - 12 * scale, cy - r1 * .64f, 2 * r1 + 24 * scale, 1.28f * r1, 198, 145);
                g.DrawArc(orbitC, cx - r1 * .72f, cy - r1 - 15 * scale, 1.44f * r1, 2 * r1 + 30 * scale, 28, 295);
            }

            // outer shield silhouette and inner shield fill
            PointF[] shield = {
                new PointF(cx, cy-77*scale), new PointF(cx+57*scale, cy-55*scale),
                new PointF(cx+50*scale, cy+19*scale), new PointF(cx, cy+82*scale),
                new PointF(cx-50*scale, cy+19*scale), new PointF(cx-57*scale, cy-55*scale)
            };
            using (GraphicsPath shieldPath = new GraphicsPath())
            {
                shieldPath.AddPolygon(shield);
                using (PathGradientBrush fill = new PathGradientBrush(shieldPath))
                {
                    fill.CenterColor = Color.FromArgb(95, 34, 211, 238);
                    fill.SurroundColors = new Color[] { Color.FromArgb(28, 139, 92, 246) };
                    g.FillPath(fill, shieldPath);
                }
                using (Pen halo = new Pen(Color.FromArgb(42, 34, 211, 238), 11 * scale)) g.DrawPath(halo, shieldPath);
                using (Pen outline = new Pen(Color.FromArgb(235, 54, 220, 245), 2.6F * scale)) g.DrawPath(outline, shieldPath);
                using (Pen inner = new Pen(Color.FromArgb(135, 165, 130, 255), 1.2F * scale))
                {
                    PointF[] innerPts = { new PointF(cx, cy - 59 * scale), new PointF(cx + 42 * scale, cy - 42 * scale), new PointF(cx + 36 * scale, cy + 14 * scale), new PointF(cx, cy + 63 * scale), new PointF(cx - 36 * scale, cy + 14 * scale), new PointF(cx - 42 * scale, cy - 42 * scale) };
                    g.DrawPolygon(inner, innerPts);
                }
            }

            // prominent padlock in the middle of the shield
            float lockW = 58 * scale, lockH = 48 * scale;
            using (Pen shackleGlow = new Pen(Color.FromArgb(65, 178, 112, 255), 10 * scale))
            using (Pen shackle = new Pen(Color.FromArgb(255, 170, 124, 255), 4 * scale))
            {
                RectangleF arc = new RectangleF(cx - lockW * .28f, cy - 33 * scale, lockW * .56f, 49 * scale);
                g.DrawArc(shackleGlow, arc, 180, 180);
                g.DrawArc(shackle, arc, 180, 180);
            }
            RectangleF body = new RectangleF(cx - lockW / 2, cy - 5 * scale, lockW, lockH);
            using (GraphicsPath lockPath = Rounded(body, 8 * scale))
            using (LinearGradientBrush lockFill = new LinearGradientBrush(body, Color.FromArgb(80, 54, 220, 245), Color.FromArgb(100, 112, 72, 220), 0F))
            using (Pen lockEdge = new Pen(Color.FromArgb(250, 100, 235, 255), 2.2F * scale))
            {
                g.FillPath(lockFill, lockPath);
                g.DrawPath(lockEdge, lockPath);
            }
            using (SolidBrush key = new SolidBrush(Color.FromArgb(255, 238, 246, 255)))
            using (Pen stem = new Pen(Color.FromArgb(255, 238, 246, 255), 3 * scale))
            {
                g.FillEllipse(key, cx - 4 * scale, cy + 8 * scale, 8 * scale, 8 * scale);
                g.DrawLine(stem, cx, cy + 16 * scale, cx, cy + 26 * scale);
            }

            // Decorative circuit paths, connection nodes and hexagons.
            using (Pen trace = new Pen(Color.FromArgb(145, 34, 211, 238), 1.6F))
            using (Pen violet = new Pen(Color.FromArgb(135, 139, 92, 246), 1.5F))
            {
                g.DrawLines(trace, new PointF[] { new PointF(0, h * .22f), new PointF(w * .16f, h * .22f), new PointF(w * .25f, h * .34f), new PointF(w * .34f, h * .34f) });
                g.DrawLines(violet, new PointF[] { new PointF(w, h * .28f), new PointF(w * .83f, h * .28f), new PointF(w * .75f, h * .39f), new PointF(w * .69f, h * .39f) });
                g.DrawLines(trace, new PointF[] { new PointF(0, h * .78f), new PointF(w * .17f, h * .78f), new PointF(w * .25f, h * .67f), new PointF(w * .32f, h * .67f) });
                g.DrawLines(violet, new PointF[] { new PointF(w, h * .76f), new PointF(w * .84f, h * .76f), new PointF(w * .76f, h * .65f), new PointF(w * .69f, h * .65f) });
            }
            DrawHex(g, 13, 15, 15, Color.FromArgb(190, 139, 92, 246));
            DrawHex(g, w - 43, 18, 17, Color.FromArgb(205, 34, 211, 238));
            DrawHex(g, 17, h - 43, 14, Color.FromArgb(175, 34, 211, 238));
            DrawHex(g, w - 48, h - 46, 18, Color.FromArgb(185, 139, 92, 246));
            DrawHex(g, w * .17f, h * .48f, 9, Color.FromArgb(115, 34, 211, 238));
            DrawHex(g, w * .79f, h * .52f, 10, Color.FromArgb(125, 139, 92, 246));

            using (SolidBrush nodeGlow = new SolidBrush(Color.FromArgb(60, 34, 211, 238)))
            using (SolidBrush node = new SolidBrush(Color.FromArgb(240, 90, 232, 255)))
            {
                PointF[] nodes = { new PointF(w * .16f, h * .22f), new PointF(w * .83f, h * .28f), new PointF(w * .17f, h * .78f), new PointF(w * .84f, h * .76f) };
                foreach (PointF pt in nodes) { g.FillEllipse(nodeGlow, pt.X - 8, pt.Y - 8, 16, 16); g.FillEllipse(node, pt.X - 3, pt.Y - 3, 6, 6); }
            }

            // Fine dotted texture, intentionally abstract: no text or numbers.
            using (SolidBrush dots = new SolidBrush(Color.FromArgb(65, 165, 185, 220)))
                for (int x = 12; x < w - 8; x += 16)
                    for (int y = 12; y < h - 8; y += 16)
                        if ((x + y) % 3 == 0) g.FillEllipse(dots, x, y, 2, 2);
        }

        private void DrawHex(Graphics g, float x, float y, float r, Color c)
        {
            PointF[] pts = new PointF[6];
            for (int i = 0; i < 6; i++) { double a = Math.PI / 3 * i - Math.PI / 6; pts[i] = new PointF(x + r + (float)(r * Math.Cos(a)), y + r + (float)(r * Math.Sin(a))); }
            using (Pen p = new Pen(c, 1.5F)) g.DrawPolygon(p, pts);
        }
        private GraphicsPath Rounded(Rectangle r, int radius) { return Rounded(new RectangleF(r.X, r.Y, r.Width, r.Height), radius); }
        private GraphicsPath Rounded(RectangleF r, float radius)
        {
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure();
            return p;
        }
    }

    internal class SidebarNavButton : Button
    {
        public string Caption { get; set; }
        public string IconKind { get; set; }
        public bool Active { get; set; }
        public bool Hovered { get; set; }

        public SidebarNavButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Text = String.Empty;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill = Active ? Color.FromArgb(31, 53, 96) : Hovered ? Color.FromArgb(22, 34, 62) : BackColor;
            using (GraphicsPath p = Rounded(r, 10))
            using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
            if (Active)
            {
                using (Pen glow = new Pen(Color.FromArgb(75, 34, 211, 238), 4F))
                using (GraphicsPath p = Rounded(new Rectangle(2, 2, Width - 5, Height - 5), 9)) g.DrawPath(glow, p);
                using (SolidBrush bar = new SolidBrush(Color.FromArgb(255, 34, 211, 238))) g.FillRoundedRectangleCompat(bar, new Rectangle(0, 11, 3, Height - 22), 2);
            }
            Color accent = Active || Hovered ? Color.FromArgb(75, 225, 250) : Color.FromArgb(155, 177, 205);
            DrawNavIcon(g, IconKind, new Rectangle(18, 14, 23, 23), accent);
            TextRenderer.DrawText(g, Caption, Font, new Rectangle(55, 0, Width - 63, Height), Active ? Color.FromArgb(225, 245, 255) : ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void DrawNavIcon(Graphics g, string kind, Rectangle r, Color c)
        {
            using (Pen p = new Pen(c, 1.8F))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(35, c)))
            {
                p.LineJoin = LineJoin.Round;
                if (kind == "DASH")
                {
                    Point[] roof = { new Point(r.X + 2, r.Y + 10), new Point(r.X + 11, r.Y + 2), new Point(r.X + 20, r.Y + 10) };
                    g.DrawLines(p, roof); g.DrawRectangle(p, r.X + 5, r.Y + 10, 12, 10); g.DrawLine(p, r.X + 10, r.Y + 20, r.X + 10, r.Y + 14); g.DrawLine(p, r.X + 14, r.Y + 20, r.X + 14, r.Y + 14);
                }
                else if (kind == "CIPHER")
                {
                    g.DrawArc(p, r.X + 5, r.Y + 1, 13, 15, 180, 180);
                    using (GraphicsPath body = Rounded(new Rectangle(r.X + 2, r.Y + 9, 19, 13), 3)) { g.FillPath(b, body); g.DrawPath(p, body); }
                    g.DrawEllipse(p, r.X + 10, r.Y + 13, 3, 3); g.DrawLine(p, r.X + 11.5f, r.Y + 16, r.X + 11.5f, r.Y + 19);
                }
                else
                {
                    g.DrawRectangle(p, r.X + 3, r.Y + 2, 17, 19); g.DrawLine(p, r.X + 7, r.Y + 7, r.X + 16, r.Y + 7); g.DrawLine(p, r.X + 7, r.Y + 11, r.X + 16, r.Y + 11); g.DrawLine(p, r.X + 7, r.Y + 15, r.X + 14, r.Y + 15);
                }
            }
        }

        private GraphicsPath Rounded(Rectangle r, int radius)
        {
            int d = radius * 2; GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
        }
    }

    internal static class GraphicsCompatExtensions
    {
        public static void FillRoundedRectangleCompat(this Graphics g, Brush brush, Rectangle rect, int radius)
        {
            int d = radius * 2; using (GraphicsPath p = new GraphicsPath())
            { p.AddArc(rect.X, rect.Y, d, d, 180, 90); p.AddArc(rect.Right - d, rect.Y, d, d, 270, 90); p.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90); p.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90); p.CloseFigure(); g.FillPath(brush, p); }
        }
    }

    internal class GlowPanel : Panel
    {
        public int Radius { get; set; }
        public Color BorderColor { get; set; }

        public GlowPanel()
        {
            Radius = 14;
            BorderColor = Color.FromArgb(55, 73, 112);
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath path = RoundedRect(rect, Radius))
            using (Pen pen = new Pen(BorderColor, 1.2F))
            {
                e.Graphics.DrawPath(pen, path);
            }
            using (Pen glow = new Pen(Color.FromArgb(35, 139, 92, 246), 3F))
            using (GraphicsPath path = RoundedRect(new Rectangle(3, 3, Width - 7, Height - 7), Radius))
            {
                e.Graphics.DrawPath(glow, path);
            }
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // Static custom-painted lock icon. No animation timer or external assets.
    internal class LockLogoControl : Control
    {
        public LockLogoControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen glow = new Pen(Color.FromArgb(55, 34, 211, 238), 5F))
                g.DrawEllipse(glow, 3, 2, 31, 31);

            using (Pen shackle = new Pen(Color.FromArgb(230, 34, 211, 238), 2.8F))
                g.DrawArc(shackle, 10, 5, 18, 23, 180, 180);

            Rectangle bodyRect = new Rectangle(6, 20, 27, 23);
            using (GraphicsPath path = new GraphicsPath())
            {
                int r = 5, d = r * 2;
                path.AddArc(bodyRect.X, bodyRect.Y, d, d, 180, 90);
                path.AddArc(bodyRect.Right - d, bodyRect.Y, d, d, 270, 90);
                path.AddArc(bodyRect.Right - d, bodyRect.Bottom - d, d, d, 0, 90);
                path.AddArc(bodyRect.X, bodyRect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                using (SolidBrush fill = new SolidBrush(Color.FromArgb(55, 34, 211, 238)))
                    g.FillPath(fill, path);
                using (Pen outline = new Pen(Color.FromArgb(245, 34, 211, 238), 2F))
                    g.DrawPath(outline, path);
            }

            using (SolidBrush key = new SolidBrush(Color.FromArgb(245, 238, 243, 255)))
                g.FillEllipse(key, 17, 27, 5, 5);
            using (Pen stem = new Pen(Color.FromArgb(245, 139, 92, 246), 2F))
                g.DrawLine(stem, 19.5F, 32, 19.5F, 37);
        }
    }

    internal class GradientButton : Button
    {
        public Color StartColor { get; set; }
        public Color EndColor { get; set; }
        private bool hovered;

        public GradientButton()
        {
            StartColor = Color.FromArgb(139, 92, 246);
            EndColor = Color.FromArgb(91, 55, 190);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            Color first = hovered ? ControlPaint.Light(StartColor, 0.18F) : StartColor;
            Color last = hovered ? ControlPaint.Light(EndColor, 0.18F) : EndColor;

            using (GraphicsPath path = new GraphicsPath())
            {
                int r = 10;
                int d = r * 2;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();

                using (LinearGradientBrush brush = new LinearGradientBrush(rect, first, last, LinearGradientMode.Horizontal))
                    e.Graphics.FillPath(brush, path);
                using (Pen pen = new Pen(Color.FromArgb(90, 220, 220, 255), 1))
                    e.Graphics.DrawPath(pen, path);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, rect, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

