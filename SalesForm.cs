using MusicStore.Models;
using System.Linq;

namespace MusicStore
{
    public partial class SalesForm : Form
    {
        private DatabaseHelper dbHelper;
        private User currentUser;
        private Label lblRecord;
        private Label lblCustomer;
        private Label lblDiscount;
        private ComboBox cmbRecord;
        private ComboBox cmbCustomer;
        private NumericUpDown numDiscount;
        private Button btnSell;
        private Button btnClose;
        private List<Record> records;
        private List<User> customers;

        public SalesForm(DatabaseHelper dbHelper, User currentUser)
        {
            this.dbHelper = dbHelper;
            this.currentUser = currentUser;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            lblRecord = new Label();
            lblCustomer = new Label();
            lblDiscount = new Label();
            cmbRecord = new ComboBox();
            cmbCustomer = new ComboBox();
            numDiscount = new NumericUpDown();
            btnSell = new Button();
            btnClose = new Button();
            SuspendLayout();

            lblRecord.AutoSize = true;
            lblRecord.Location = new Point(20, 20);
            lblRecord.Text = "Пластинка:";
            cmbRecord.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecord.Location = new Point(150, 17);
            cmbRecord.Size = new Size(300, 23);
            cmbRecord.DisplayMember = "RecordName";

            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(20, 60);
            lblCustomer.Text = "Покупатель (опционально):";
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.Location = new Point(150, 57);
            cmbCustomer.Size = new Size(300, 23);
            cmbCustomer.DisplayMember = "FullName";

            lblDiscount.AutoSize = true;
            lblDiscount.Location = new Point(20, 100);
            lblDiscount.Text = "Скидка (%):";
            numDiscount.Location = new Point(150, 97);
            numDiscount.Size = new Size(100, 23);
            numDiscount.Minimum = 0;
            numDiscount.Maximum = 100;
            numDiscount.DecimalPlaces = 2;

            btnSell.Location = new Point(150, 140);
            btnSell.Size = new Size(120, 30);
            btnSell.Text = "Продать";
            btnSell.UseVisualStyleBackColor = true;
            btnSell.Click += BtnSell_Click;

            btnClose.Location = new Point(280, 140);
            btnClose.Size = new Size(120, 30);
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 200);
            Controls.AddRange(new Control[] {
                lblRecord, cmbRecord, lblCustomer, cmbCustomer,
                lblDiscount, numDiscount, btnSell, btnClose
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SalesForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Продажа пластинки";
            ResumeLayout(false);
            PerformLayout();
        }

        private void LoadData()
        {
            records = dbHelper.GetAllRecords().Where(r => r.Quantity > 0).ToList();
            cmbRecord.DataSource = records;
            cmbRecord.ValueMember = "RecordId";

            customers = dbHelper.GetAllCustomers();
            var customerList = new List<User> { new User { UserId = 0, FullName = "Гость" } };
            customerList.AddRange(customers);
            cmbCustomer.DataSource = customerList;
            cmbCustomer.ValueMember = "UserId";

            // Если текущий пользователь - покупатель, устанавливаем его по умолчанию
            if (currentUser.UserType == "Customer")
            {
                var customer = customerList.FirstOrDefault(c => c.UserId == currentUser.UserId);
                if (customer != null)
                {
                    cmbCustomer.SelectedValue = customer.UserId;
                    numDiscount.Value = currentUser.DiscountPercent;
                }
            }
        }

        private void BtnSell_Click(object sender, EventArgs e)
        {
            if (cmbRecord.SelectedItem == null)
            {
                MessageBox.Show("Выберите пластинку", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var record = (Record)cmbRecord.SelectedItem;
            var customer = (User)cmbCustomer.SelectedItem;
            int? customerId = customer.UserId > 0 ? customer.UserId : null;

            // Проверяем активные акции
            var promotions = dbHelper.GetActivePromotionsForGenre(record.GenreId);
            decimal totalDiscount = numDiscount.Value;

            if (promotions.Any())
            {
                totalDiscount += promotions.Max(p => p.DiscountPercent);
                if (totalDiscount > 100) totalDiscount = 100;
            }

            // Добавляем скидку покупателя
            if (customerId.HasValue && customer.DiscountPercent > 0)
            {
                totalDiscount += customer.DiscountPercent;
                if (totalDiscount > 100) totalDiscount = 100;
            }

            if (dbHelper.SellRecord(record.RecordId, customerId, totalDiscount))
            {
                decimal finalPrice = record.SalePrice * (1 - totalDiscount / 100);
                MessageBox.Show($"Пластинка продана!\nЦена: {finalPrice:C}\nСкидка: {totalDiscount:F2}%", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Ошибка при продаже пластинки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

