using MusicStore.Models;
using System.Linq;

namespace MusicStore
{
    public partial class RecordsForm : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView dgvRecords;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClose;
        private List<Record> records;
        private List<(int Id, string Name)> genres;
        private List<(int Id, string Name)> publishers;

        public RecordsForm(DatabaseHelper dbHelper)
        {
            this.dbHelper = dbHelper;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            dgvRecords = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClose = new Button();
            SuspendLayout();

            // dgvRecords
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecords.Location = new Point(12, 12);
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(960, 400);
            dgvRecords.TabIndex = 0;

            // btnAdd
            btnAdd.Location = new Point(12, 430);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 30);
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += BtnAdd_Click;

            // btnEdit
            btnEdit.Location = new Point(150, 430);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 30);
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += BtnEdit_Click;

            // btnDelete
            btnDelete.Location = new Point(288, 430);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 30);
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += BtnDelete_Click;

            // btnClose
            btnClose.Location = new Point(852, 430);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 30);
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;

            // RecordsForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 480);
            Controls.Add(dgvRecords);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "RecordsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Управление пластинками";
            ResumeLayout(false);
        }

        private void LoadData()
        {
            records = dbHelper.GetAllRecords();
            genres = dbHelper.GetAllGenres();
            publishers = dbHelper.GetAllPublishers();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvRecords.DataSource = null;
            dgvRecords.DataSource = records;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new RecordEditForm(null, genres, publishers))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var record = form.Record;
                    if (dbHelper.AddRecord(record))
                    {
                        MessageBox.Show("Пластинка добавлена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при добавлении пластинки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пластинку для редактирования", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRecord = (Record)dgvRecords.SelectedRows[0].DataBoundItem;
            using (var form = new RecordEditForm(selectedRecord, genres, publishers))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var record = form.Record;
                    if (dbHelper.UpdateRecord(record))
                    {
                        MessageBox.Show("Пластинка обновлена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при обновлении пластинки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пластинку для удаления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRecord = (Record)dgvRecords.SelectedRows[0].DataBoundItem;
            if (MessageBox.Show($"Удалить пластинку '{selectedRecord.RecordName}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dbHelper.DeleteRecord(selectedRecord.RecordId))
                {
                    MessageBox.Show("Пластинка удалена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении пластинки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

