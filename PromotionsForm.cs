using MusicStore.Models;
using System.Linq;

namespace MusicStore
{
    public partial class PromotionsForm : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView dgvPromotions;
        private Button btnAdd;
        private Button btnClose;
        private List<Promotion> promotions;
        private List<(int Id, string Name)> genres;

        public PromotionsForm(DatabaseHelper dbHelper)
        {
            this.dbHelper = dbHelper;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            dgvPromotions = new DataGridView();
            btnAdd = new Button();
            btnClose = new Button();
            SuspendLayout();

            dgvPromotions.AllowUserToAddRows = false;
            dgvPromotions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPromotions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPromotions.Location = new Point(12, 12);
            dgvPromotions.Name = "dgvPromotions";
            dgvPromotions.ReadOnly = true;
            dgvPromotions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPromotions.Size = new Size(960, 400);
            dgvPromotions.TabIndex = 0;

            btnAdd.Location = new Point(12, 430);
            btnAdd.Size = new Size(120, 30);
            btnAdd.Text = "Добавить акцию";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;

            btnClose.Location = new Point(852, 430);
            btnClose.Size = new Size(120, 30);
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 480);
            Controls.Add(dgvPromotions);
            Controls.Add(btnAdd);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "PromotionsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Управление акциями";
            ResumeLayout(false);
        }

        private void LoadData()
        {
            genres = dbHelper.GetAllGenres();
            RefreshPromotions();
        }

        private void RefreshPromotions()
        {
            // Получаем все активные акции
            promotions = dbHelper.GetActivePromotionsForGenre(null);
            dgvPromotions.DataSource = null;
            dgvPromotions.DataSource = promotions;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new PromotionEditForm(null, genres))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var promotion = form.Promotion;
                    if (dbHelper.AddPromotion(promotion))
                    {
                        MessageBox.Show("Акция добавлена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshPromotions();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при добавлении акции", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

