using MusicStore.Models;
using System.Linq;

namespace MusicStore
{
    public partial class ReservationsForm : Form
    {
        private DatabaseHelper dbHelper;
        private User currentUser;
        private Label lblRecord;
        private Label lblQuantity;
        private ComboBox cmbRecord;
        private NumericUpDown numQuantity;
        private Button btnReserve;
        private Button btnClose;
        private List<Record> records;

        public ReservationsForm(DatabaseHelper dbHelper, User currentUser)
        {
            this.dbHelper = dbHelper;
            this.currentUser = currentUser;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            lblRecord = new Label();
            lblQuantity = new Label();
            cmbRecord = new ComboBox();
            numQuantity = new NumericUpDown();
            btnReserve = new Button();
            btnClose = new Button();
            SuspendLayout();

            lblRecord.AutoSize = true;
            lblRecord.Location = new Point(20, 20);
            lblRecord.Text = "Пластинка:";
            cmbRecord.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecord.Location = new Point(150, 17);
            cmbRecord.Size = new Size(300, 23);
            cmbRecord.DisplayMember = "RecordName";

            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(20, 60);
            lblQuantity.Text = "Количество:";
            numQuantity.Location = new Point(150, 57);
            numQuantity.Size = new Size(100, 23);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 100;

            btnReserve.Location = new Point(150, 100);
            btnReserve.Size = new Size(120, 30);
            btnReserve.Text = "Зарезервировать";
            btnReserve.UseVisualStyleBackColor = true;
            btnReserve.Click += BtnReserve_Click;

            btnClose.Location = new Point(280, 100);
            btnClose.Size = new Size(120, 30);
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 160);
            Controls.AddRange(new Control[] {
                lblRecord, cmbRecord, lblQuantity, numQuantity, btnReserve, btnClose
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ReservationsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Резервация пластинок";
            ResumeLayout(false);
            PerformLayout();
        }

        private void LoadData()
        {
            records = dbHelper.GetAllRecords().Where(r => r.Quantity > 0).ToList();
            cmbRecord.DataSource = records;
            cmbRecord.ValueMember = "RecordId";
        }

        private void BtnReserve_Click(object sender, EventArgs e)
        {
            if (currentUser.UserType != "Customer")
            {
                MessageBox.Show("Резервация доступна только для покупателей", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRecord.SelectedItem == null)
            {
                MessageBox.Show("Выберите пластинку", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var record = (Record)cmbRecord.SelectedItem;
            int quantity = (int)numQuantity.Value;

            if (quantity > record.Quantity)
            {
                MessageBox.Show($"Недостаточно пластинок на складе. Доступно: {record.Quantity}", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime expiryDate = DateTime.Now.AddDays(7);

            if (dbHelper.ReserveRecord(record.RecordId, currentUser.UserId, quantity, expiryDate))
            {
                MessageBox.Show($"Пластинка зарезервирована до {expiryDate:dd.MM.yyyy}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Ошибка при резервации пластинки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

