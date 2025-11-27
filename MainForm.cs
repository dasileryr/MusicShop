using MusicStore.Models;

namespace MusicStore
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;
        private User currentUser;
        private MenuStrip menuStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            dbHelper = new DatabaseHelper();
            UpdateStatus();
        }

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // Menu items
            var recordsMenuItem = new ToolStripMenuItem("Пластинки");
            recordsMenuItem.DropDownItems.Add("Управление пластинками", null, (s, e) => ShowRecordsForm());
            recordsMenuItem.DropDownItems.Add("Поиск пластинок", null, (s, e) => ShowSearchForm());

            var salesMenuItem = new ToolStripMenuItem("Продажи");
            salesMenuItem.DropDownItems.Add("Продать пластинку", null, (s, e) => ShowSalesForm());
            salesMenuItem.DropDownItems.Add("Списать пластинки", null, (s, e) => ShowWriteOffForm());

            var promotionsMenuItem = new ToolStripMenuItem("Акции");
            promotionsMenuItem.DropDownItems.Add("Управление акциями", null, (s, e) => ShowPromotionsForm());

            var reservationsMenuItem = new ToolStripMenuItem("Резервации");
            reservationsMenuItem.DropDownItems.Add("Управление резервациями", null, (s, e) => ShowReservationsForm());

            var reportsMenuItem = new ToolStripMenuItem("Отчеты");
            reportsMenuItem.DropDownItems.Add("Просмотр отчетов", null, (s, e) => ShowReportsForm());

            var exitMenuItem = new ToolStripMenuItem("Выход", null, (s, e) => Close());

            menuStrip.Items.AddRange(new ToolStripItem[] {
                recordsMenuItem, salesMenuItem, promotionsMenuItem, reservationsMenuItem, reportsMenuItem, exitMenuItem
            });

            // Status strip
            statusLabel.Name = "statusLabel";
            statusLabel.Text = "Пользователь: не определен";
            statusStrip.Items.Add(statusLabel);

            // MainForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);
            Controls.Add(statusStrip);
            Name = "MainForm";
            Text = "Музыкальный магазин";
            WindowState = FormWindowState.Maximized;
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void UpdateStatus()
        {
            if (currentUser == null)
            {
                statusLabel.Text = "Пользователь: не определен";
                return;
            }

            if (currentUser.UserType == "Customer")
            {
                statusLabel.Text = $"Покупатель: {currentUser.FullName} | Накоплено: {currentUser.TotalSpent:C} | Скидка: {currentUser.DiscountPercent}%";
            }
            else
            {
                statusLabel.Text = $"Сотрудник: {currentUser.FullName}";
            }
        }

        private void ShowRecordsForm()
        {
            using (var form = new RecordsForm(dbHelper))
            {
                form.ShowDialog();
            }
        }

        private void ShowSearchForm()
        {
            using (var form = new SearchForm(dbHelper))
            {
                form.ShowDialog();
            }
        }

        private void ShowSalesForm()
        {
            if (currentUser == null) return;
            using (var form = new SalesForm(dbHelper, currentUser))
            {
                form.ShowDialog();
                UpdateStatus();
            }
        }

        private void ShowWriteOffForm()
        {
            using (var form = new WriteOffForm(dbHelper))
            {
                form.ShowDialog();
            }
        }

        private void ShowPromotionsForm()
        {
            using (var form = new PromotionsForm(dbHelper))
            {
                form.ShowDialog();
            }
        }

        private void ShowReservationsForm()
        {
            if (currentUser == null) return;
            using (var form = new ReservationsForm(dbHelper, currentUser))
            {
                form.ShowDialog();
            }
        }

        private void ShowReportsForm()
        {
            using (var form = new ReportsForm(dbHelper))
            {
                form.ShowDialog();
            }
        }
    }
}

