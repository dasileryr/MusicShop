using MusicStore.Models;
using System.Linq;

namespace MusicStore
{
    public partial class SearchForm : Form
    {
        private DatabaseHelper dbHelper;
        private Label lblRecordName;
        private Label lblArtistName;
        private Label lblGenre;
        private TextBox txtRecordName;
        private TextBox txtArtistName;
        private ComboBox cmbGenre;
        private Button btnSearch;
        private Button btnClear;
        private Button btnClose;
        private DataGridView dgvResults;
        private List<(int Id, string Name)> genres;

        public SearchForm(DatabaseHelper dbHelper)
        {
            this.dbHelper = dbHelper;
            InitializeComponent();
            LoadGenres();
        }

        private void InitializeComponent()
        {
            lblRecordName = new Label();
            lblArtistName = new Label();
            lblGenre = new Label();
            txtRecordName = new TextBox();
            txtArtistName = new TextBox();
            cmbGenre = new ComboBox();
            btnSearch = new Button();
            btnClear = new Button();
            btnClose = new Button();
            dgvResults = new DataGridView();
            SuspendLayout();

            // Labels and controls
            lblRecordName.AutoSize = true;
            lblRecordName.Location = new Point(20, 20);
            lblRecordName.Text = "Название:";
            txtRecordName.Location = new Point(120, 17);
            txtRecordName.Size = new Size(200, 23);

            lblArtistName.AutoSize = true;
            lblArtistName.Location = new Point(20, 50);
            lblArtistName.Text = "Исполнитель:";
            txtArtistName.Location = new Point(120, 47);
            txtArtistName.Size = new Size(200, 23);

            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(20, 80);
            lblGenre.Text = "Жанр:";
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.Location = new Point(120, 77);
            cmbGenre.Size = new Size(200, 23);

            btnSearch.Location = new Point(350, 17);
            btnSearch.Size = new Size(100, 30);
            btnSearch.Text = "Поиск";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += BtnSearch_Click;

            btnClear.Location = new Point(350, 53);
            btnClear.Size = new Size(100, 30);
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;

            // dgvResults
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(20, 120);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(940, 350);
            dgvResults.TabIndex = 0;

            btnClose.Location = new Point(880, 480);
            btnClose.Size = new Size(80, 30);
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;

            // SearchForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 530);
            Controls.AddRange(new Control[] {
                lblRecordName, txtRecordName, lblArtistName, txtArtistName,
                lblGenre, cmbGenre, btnSearch, btnClear, dgvResults, btnClose
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SearchForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Поиск пластинок";
            ResumeLayout(false);
            PerformLayout();
        }

        private void LoadGenres()
        {
            genres = dbHelper.GetAllGenres();
            var genreList = new List<(int Id, string Name)> { (0, "Все жанры") };
            genreList.AddRange(genres);
            cmbGenre.DataSource = genreList;
            cmbGenre.DisplayMember = "Name";
            cmbGenre.ValueMember = "Id";
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string? recordName = string.IsNullOrWhiteSpace(txtRecordName.Text) ? null : txtRecordName.Text;
            string? artistName = string.IsNullOrWhiteSpace(txtArtistName.Text) ? null : txtArtistName.Text;
            int? genreId = cmbGenre.SelectedValue != null && (int)cmbGenre.SelectedValue > 0 ? (int)cmbGenre.SelectedValue : null;

            var results = dbHelper.SearchRecords(recordName, artistName, genreId);
            dgvResults.DataSource = null;
            dgvResults.DataSource = results;

            MessageBox.Show($"Найдено записей: {results.Count}", "Результаты поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtRecordName.Clear();
            txtArtistName.Clear();
            cmbGenre.SelectedIndex = 0;
            dgvResults.DataSource = null;
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

