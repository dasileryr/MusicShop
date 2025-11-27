using MusicStore.Models;

namespace MusicStore
{
    public partial class RecordEditForm : Form
    {
        private Label lblRecordName;
        private Label lblArtistName;
        private Label lblPublisher;
        private Label lblTrackCount;
        private Label lblGenre;
        private Label lblYear;
        private Label lblCostPrice;
        private Label lblSalePrice;
        private Label lblQuantity;
        private TextBox txtRecordName;
        private TextBox txtArtistName;
        private ComboBox cmbPublisher;
        private NumericUpDown numTrackCount;
        private ComboBox cmbGenre;
        private NumericUpDown numYear;
        private NumericUpDown numCostPrice;
        private NumericUpDown numSalePrice;
        private NumericUpDown numQuantity;
        private CheckBox chkIsNewRelease;
        private Button btnOK;
        private Button btnCancel;

        public Record Record { get; private set; }
        private List<(int Id, string Name)> genres;
        private List<(int Id, string Name)> publishers;

        public RecordEditForm(Record? record, List<(int Id, string Name)> genres, List<(int Id, string Name)> publishers)
        {
            this.genres = genres;
            this.publishers = publishers;
            Record = record ?? new Record();
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            lblRecordName = new Label();
            lblArtistName = new Label();
            lblPublisher = new Label();
            lblTrackCount = new Label();
            lblGenre = new Label();
            lblYear = new Label();
            lblCostPrice = new Label();
            lblSalePrice = new Label();
            lblQuantity = new Label();
            txtRecordName = new TextBox();
            txtArtistName = new TextBox();
            cmbPublisher = new ComboBox();
            numTrackCount = new NumericUpDown();
            cmbGenre = new ComboBox();
            numYear = new NumericUpDown();
            numCostPrice = new NumericUpDown();
            numSalePrice = new NumericUpDown();
            numQuantity = new NumericUpDown();
            chkIsNewRelease = new CheckBox();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();

            int yPos = 20;
            int labelWidth = 120;
            int controlWidth = 200;
            int spacing = 30;

            // lblRecordName
            lblRecordName.AutoSize = true;
            lblRecordName.Location = new Point(20, yPos);
            lblRecordName.Size = new Size(labelWidth, 15);
            lblRecordName.Text = "Название:";

            txtRecordName.Location = new Point(150, yPos - 3);
            txtRecordName.Size = new Size(controlWidth, 23);
            yPos += spacing;

            // lblArtistName
            lblArtistName.AutoSize = true;
            lblArtistName.Location = new Point(20, yPos);
            lblArtistName.Size = new Size(labelWidth, 15);
            lblArtistName.Text = "Исполнитель:";

            txtArtistName.Location = new Point(150, yPos - 3);
            txtArtistName.Size = new Size(controlWidth, 23);
            yPos += spacing;

            // lblPublisher
            lblPublisher.AutoSize = true;
            lblPublisher.Location = new Point(20, yPos);
            lblPublisher.Size = new Size(labelWidth, 15);
            lblPublisher.Text = "Издатель:";

            cmbPublisher.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPublisher.Location = new Point(150, yPos - 3);
            cmbPublisher.Size = new Size(controlWidth, 23);
            yPos += spacing;

            // lblTrackCount
            lblTrackCount.AutoSize = true;
            lblTrackCount.Location = new Point(20, yPos);
            lblTrackCount.Size = new Size(labelWidth, 15);
            lblTrackCount.Text = "Количество треков:";

            numTrackCount.Location = new Point(150, yPos - 3);
            numTrackCount.Size = new Size(controlWidth, 23);
            numTrackCount.Minimum = 1;
            numTrackCount.Maximum = 100;
            yPos += spacing;

            // lblGenre
            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(20, yPos);
            lblGenre.Size = new Size(labelWidth, 15);
            lblGenre.Text = "Жанр:";

            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.Location = new Point(150, yPos - 3);
            cmbGenre.Size = new Size(controlWidth, 23);
            yPos += spacing;

            // lblYear
            lblYear.AutoSize = true;
            lblYear.Location = new Point(20, yPos);
            lblYear.Size = new Size(labelWidth, 15);
            lblYear.Text = "Год издания:";

            numYear.Location = new Point(150, yPos - 3);
            numYear.Size = new Size(controlWidth, 23);
            numYear.Minimum = 1900;
            numYear.Maximum = DateTime.Now.Year;
            numYear.Value = DateTime.Now.Year;
            yPos += spacing;

            // lblCostPrice
            lblCostPrice.AutoSize = true;
            lblCostPrice.Location = new Point(20, yPos);
            lblCostPrice.Size = new Size(labelWidth, 15);
            lblCostPrice.Text = "Себестоимость:";

            numCostPrice.Location = new Point(150, yPos - 3);
            numCostPrice.Size = new Size(controlWidth, 23);
            numCostPrice.DecimalPlaces = 2;
            numCostPrice.Minimum = 0;
            numCostPrice.Maximum = 100000;
            yPos += spacing;

            // lblSalePrice
            lblSalePrice.AutoSize = true;
            lblSalePrice.Location = new Point(20, yPos);
            lblSalePrice.Size = new Size(labelWidth, 15);
            lblSalePrice.Text = "Цена продажи:";

            numSalePrice.Location = new Point(150, yPos - 3);
            numSalePrice.Size = new Size(controlWidth, 23);
            numSalePrice.DecimalPlaces = 2;
            numSalePrice.Minimum = 0;
            numSalePrice.Maximum = 100000;
            yPos += spacing;

            // lblQuantity
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(20, yPos);
            lblQuantity.Size = new Size(labelWidth, 15);
            lblQuantity.Text = "Количество:";

            numQuantity.Location = new Point(150, yPos - 3);
            numQuantity.Size = new Size(controlWidth, 23);
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 10000;
            yPos += spacing;

            // chkIsNewRelease
            chkIsNewRelease.AutoSize = true;
            chkIsNewRelease.Location = new Point(20, yPos);
            chkIsNewRelease.Text = "Новинка";
            yPos += spacing + 10;

            // btnOK
            btnOK.Location = new Point(150, yPos);
            btnOK.Size = new Size(95, 30);
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += BtnOK_Click;

            // btnCancel
            btnCancel.Location = new Point(255, yPos);
            btnCancel.Size = new Size(95, 30);
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;

            // RecordEditForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, yPos + 50);
            Controls.AddRange(new Control[] {
                lblRecordName, txtRecordName, lblArtistName, txtArtistName,
                lblPublisher, cmbPublisher, lblTrackCount, numTrackCount,
                lblGenre, cmbGenre, lblYear, numYear,
                lblCostPrice, numCostPrice, lblSalePrice, numSalePrice,
                lblQuantity, numQuantity, chkIsNewRelease, btnOK, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RecordEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = Record.RecordId == 0 ? "Добавить пластинку" : "Редактировать пластинку";
            ResumeLayout(false);
            PerformLayout();
        }

        private void LoadData()
        {
            cmbPublisher.DataSource = publishers;
            cmbPublisher.DisplayMember = "Name";
            cmbPublisher.ValueMember = "Id";

            cmbGenre.DataSource = genres;
            cmbGenre.DisplayMember = "Name";
            cmbGenre.ValueMember = "Id";

            if (Record.RecordId > 0)
            {
                txtRecordName.Text = Record.RecordName;
                txtArtistName.Text = Record.ArtistName;
                cmbPublisher.SelectedValue = Record.PublisherId;
                numTrackCount.Value = Record.TrackCount;
                cmbGenre.SelectedValue = Record.GenreId;
                numYear.Value = Record.PublicationYear;
                numCostPrice.Value = Record.CostPrice;
                numSalePrice.Value = Record.SalePrice;
                numQuantity.Value = Record.Quantity;
                chkIsNewRelease.Checked = Record.IsNewRelease;
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRecordName.Text) || string.IsNullOrWhiteSpace(txtArtistName.Text))
            {
                MessageBox.Show("Заполните название и исполнителя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Record.RecordName = txtRecordName.Text;
            Record.ArtistName = txtArtistName.Text;
            Record.PublisherId = (int)cmbPublisher.SelectedValue;
            Record.TrackCount = (int)numTrackCount.Value;
            Record.GenreId = (int)cmbGenre.SelectedValue;
            Record.PublicationYear = (int)numYear.Value;
            Record.CostPrice = numCostPrice.Value;
            Record.SalePrice = numSalePrice.Value;
            Record.Quantity = (int)numQuantity.Value;
            Record.IsNewRelease = chkIsNewRelease.Checked;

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

