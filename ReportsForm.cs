using MusicStore.Models;
using System.Linq;

namespace MusicStore
{
    public partial class ReportsForm : Form
    {
        private DatabaseHelper dbHelper;
        private TabControl tabControl;
        private DataGridView dgvNewReleases;
        private DataGridView dgvBestSelling;
        private DataGridView dgvPopularArtists;
        private DataGridView dgvPopularGenres;
        private ComboBox cmbPeriod;
        private Button btnRefresh;
        private Button btnClose;

        public ReportsForm(DatabaseHelper dbHelper)
        {
            this.dbHelper = dbHelper;
            InitializeComponent();
            LoadReports();
        }

        private void InitializeComponent()
        {
            tabControl = new TabControl();
            dgvNewReleases = new DataGridView();
            dgvBestSelling = new DataGridView();
            dgvPopularArtists = new DataGridView();
            dgvPopularGenres = new DataGridView();
            cmbPeriod = new ComboBox();
            btnRefresh = new Button();
            btnClose = new Button();
            SuspendLayout();

            // TabControl
            tabControl.Location = new Point(12, 50);
            tabControl.Size = new Size(960, 400);
            tabControl.TabIndex = 0;

            // Tab 1: Новинки
            var tabNewReleases = new TabPage("Новинки");
            dgvNewReleases.Dock = DockStyle.Fill;
            dgvNewReleases.AllowUserToAddRows = false;
            dgvNewReleases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNewReleases.ReadOnly = true;
            tabNewReleases.Controls.Add(dgvNewReleases);
            tabControl.TabPages.Add(tabNewReleases);

            // Tab 2: Самые продаваемые
            var tabBestSelling = new TabPage("Самые продаваемые");
            dgvBestSelling.Dock = DockStyle.Fill;
            dgvBestSelling.AllowUserToAddRows = false;
            dgvBestSelling.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBestSelling.ReadOnly = true;
            tabBestSelling.Controls.Add(dgvBestSelling);
            tabControl.TabPages.Add(tabBestSelling);

            // Tab 3: Популярные авторы
            var tabPopularArtists = new TabPage("Популярные авторы");
            dgvPopularArtists.Dock = DockStyle.Fill;
            dgvPopularArtists.AllowUserToAddRows = false;
            dgvPopularArtists.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPopularArtists.ReadOnly = true;
            tabPopularArtists.Controls.Add(dgvPopularArtists);
            tabControl.TabPages.Add(tabPopularArtists);

            // Tab 4: Популярные жанры
            var tabPopularGenres = new TabPage("Популярные жанры");
            dgvPopularGenres.Dock = DockStyle.Fill;
            dgvPopularGenres.AllowUserToAddRows = false;
            dgvPopularGenres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPopularGenres.ReadOnly = true;
            tabPopularGenres.Controls.Add(dgvPopularGenres);
            tabControl.TabPages.Add(tabPopularGenres);

            // Period selector
            var lblPeriod = new Label();
            lblPeriod.AutoSize = true;
            lblPeriod.Location = new Point(12, 20);
            lblPeriod.Text = "Период:";
            cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriod.Location = new Point(80, 17);
            cmbPeriod.Size = new Size(150, 23);
            cmbPeriod.Items.AddRange(new object[] { "День", "Неделя", "Месяц", "Год" });
            cmbPeriod.SelectedIndex = 2;

            btnRefresh.Location = new Point(250, 17);
            btnRefresh.Size = new Size(100, 23);
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += BtnRefresh_Click;

            btnClose.Location = new Point(852, 460);
            btnClose.Size = new Size(120, 30);
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 500);
            Controls.Add(tabControl);
            Controls.Add(lblPeriod);
            Controls.Add(cmbPeriod);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчеты";
            ResumeLayout(false);
            PerformLayout();
        }

        private string GetPeriod()
        {
            return cmbPeriod.SelectedItem?.ToString()?.ToLower() switch
            {
                "день" => "day",
                "неделя" => "week",
                "месяц" => "month",
                "год" => "year",
                _ => "month"
            };
        }

        private void LoadReports()
        {
            string period = GetPeriod();

            // Новинки
            var newReleases = dbHelper.GetNewReleases(30);
            dgvNewReleases.DataSource = newReleases;

            // Самые продаваемые
            var bestSelling = dbHelper.GetBestSellingRecords(period);
            var bestSellingData = bestSelling.Select(bs => new
            {
                Название = bs.Record.RecordName,
                Исполнитель = bs.Record.ArtistName,
                Жанр = bs.Record.GenreName,
                Продано = bs.SalesCount
            }).ToList();
            dgvBestSelling.DataSource = bestSellingData;

            // Популярные авторы
            var popularArtists = dbHelper.GetMostPopularArtists(period);
            var artistsData = popularArtists.Select(pa => new
            {
                Исполнитель = pa.ArtistName,
                Продано = pa.SalesCount
            }).ToList();
            dgvPopularArtists.DataSource = artistsData;

            // Популярные жанры
            var popularGenres = dbHelper.GetMostPopularGenres(period);
            var genresData = popularGenres.Select(pg => new
            {
                Жанр = pg.GenreName,
                Продано = pg.SalesCount
            }).ToList();
            dgvPopularGenres.DataSource = genresData;
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

