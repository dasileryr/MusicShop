using MusicStore.Models;
using System.Linq;

namespace MusicStore
{
    public partial class WriteOffForm : Form
    {
        private DatabaseHelper dbHelper;
        private Label lblRecord;
        private Label lblQuantity;
        private Label lblReason;
        private ComboBox cmbRecord;
        private NumericUpDown numQuantity;
        private TextBox txtReason;
        private Button btnWriteOff;
        private Button btnClose;
        private List<Record> records;

        public WriteOffForm(DatabaseHelper dbHelper)
        {
            this.dbHelper = dbHelper;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            lblRecord = new Label();
            lblQuantity = new Label();
            lblReason = new Label();
            cmbRecord = new ComboBox();
            numQuantity = new NumericUpDown();
            txtReason = new TextBox();
            btnWriteOff = new Button();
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
            numQuantity.Maximum = 10000;

            lblReason.AutoSize = true;
            lblReason.Location = new Point(20, 100);
            lblReason.Text = "Причина:";
            txtReason.Location = new Point(150, 97);
            txtReason.Size = new Size(300, 23);

            btnWriteOff.Location = new Point(150, 140);
            btnWriteOff.Size = new Size(120, 30);
            btnWriteOff.Text = "Списать";
            btnWriteOff.UseVisualStyleBackColor = true;
            btnWriteOff.Click += BtnWriteOff_Click;

            btnClose.Location = new Point(280, 140);
            btnClose.Size = new Size(120, 30);
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 200);
            Controls.AddRange(new Control[] {
                lblRecord, cmbRecord, lblQuantity, numQuantity,
                lblReason, txtReason, btnWriteOff, btnClose
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "WriteOffForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Списание пластинок";
            ResumeLayout(false);
            PerformLayout();
        }

        private void LoadData()
        {
            records = dbHelper.GetAllRecords().Where(r => r.Quantity > 0).ToList();
            cmbRecord.DataSource = records;
            cmbRecord.ValueMember = "RecordId";
        }

        private void BtnWriteOff_Click(object sender, EventArgs e)
        {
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

            string reason = string.IsNullOrWhiteSpace(txtReason.Text) ? "Не указана" : txtReason.Text;

            if (dbHelper.WriteOffRecord(record.RecordId, quantity, reason))
            {
                MessageBox.Show("Пластинки списаны", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                txtReason.Clear();
                numQuantity.Value = 1;
            }
            else
            {
                MessageBox.Show("Ошибка при списании пластинок", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

