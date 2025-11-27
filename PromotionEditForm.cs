using MusicStore.Models;

namespace MusicStore
{
    public partial class PromotionEditForm : Form
    {
        private Label lblName;
        private Label lblGenre;
        private Label lblDiscount;
        private Label lblStartDate;
        private Label lblEndDate;
        private TextBox txtName;
        private ComboBox cmbGenre;
        private NumericUpDown numDiscount;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Button btnOK;
        private Button btnCancel;

        public Promotion Promotion { get; private set; }
        private List<(int Id, string Name)> genres;

        public PromotionEditForm(Promotion? promotion, List<(int Id, string Name)> genres)
        {
            this.genres = genres;
            Promotion = promotion ?? new Promotion();
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            lblName = new Label();
            lblGenre = new Label();
            lblDiscount = new Label();
            lblStartDate = new Label();
            lblEndDate = new Label();
            txtName = new TextBox();
            cmbGenre = new ComboBox();
            numDiscount = new NumericUpDown();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();

            int yPos = 20;
            int labelWidth = 120;
            int controlWidth = 200;
            int spacing = 35;

            lblName.AutoSize = true;
            lblName.Location = new Point(20, yPos);
            lblName.Size = new Size(labelWidth, 15);
            lblName.Text = "Название:";
            txtName.Location = new Point(150, yPos - 3);
            txtName.Size = new Size(controlWidth, 23);
            yPos += spacing;

            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(20, yPos);
            lblGenre.Text = "Жанр (опционально):";
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.Location = new Point(150, yPos - 3);
            cmbGenre.Size = new Size(controlWidth, 23);
            yPos += spacing;

            lblDiscount.AutoSize = true;
            lblDiscount.Location = new Point(20, yPos);
            lblDiscount.Text = "Скидка (%):";
            numDiscount.Location = new Point(150, yPos - 3);
            numDiscount.Size = new Size(controlWidth, 23);
            numDiscount.Minimum = 0;
            numDiscount.Maximum = 100;
            numDiscount.DecimalPlaces = 2;
            yPos += spacing;

            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(20, yPos);
            lblStartDate.Text = "Дата начала:";
            dtpStartDate.Location = new Point(150, yPos - 3);
            dtpStartDate.Size = new Size(controlWidth, 23);
            dtpStartDate.Value = DateTime.Now;
            yPos += spacing;

            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(20, yPos);
            lblEndDate.Text = "Дата окончания:";
            dtpEndDate.Location = new Point(150, yPos - 3);
            dtpEndDate.Size = new Size(controlWidth, 23);
            dtpEndDate.Value = DateTime.Now.AddDays(7);
            yPos += spacing + 10;

            btnOK.Location = new Point(150, yPos);
            btnOK.Size = new Size(95, 30);
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += BtnOK_Click;

            btnCancel.Location = new Point(255, yPos);
            btnCancel.Size = new Size(95, 30);
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, yPos + 50);
            Controls.AddRange(new Control[] {
                lblName, txtName, lblGenre, cmbGenre,
                lblDiscount, numDiscount, lblStartDate, dtpStartDate,
                lblEndDate, dtpEndDate, btnOK, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PromotionEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавить акцию";
            ResumeLayout(false);
            PerformLayout();
        }

        private void LoadData()
        {
            var genreList = new List<(int Id, string Name)> { (0, "Все жанры") };
            genreList.AddRange(genres);
            cmbGenre.DataSource = genreList;
            cmbGenre.DisplayMember = "Name";
            cmbGenre.ValueMember = "Id";
            cmbGenre.SelectedIndex = 0;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название акции", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpEndDate.Value <= dtpStartDate.Value)
            {
                MessageBox.Show("Дата окончания должна быть позже даты начала", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Promotion.PromotionName = txtName.Text;
            int selectedGenreId = (int)cmbGenre.SelectedValue;
            Promotion.GenreId = selectedGenreId > 0 ? selectedGenreId : null;
            Promotion.DiscountPercent = numDiscount.Value;
            Promotion.StartDate = dtpStartDate.Value;
            Promotion.EndDate = dtpEndDate.Value;
            Promotion.IsActive = true;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

