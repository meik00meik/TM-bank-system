using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Repository;

namespace BankFintech.WinFormsUI
{
    public partial class NotificationsForm : Form
    {
        private readonly User _currentUser;
        private readonly NotificationRepository _notificationRepo = new();

        public NotificationsForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            SetupNotificationsForm();
            LoadNotifications();
        }

        private void SetupNotificationsForm()
        {
            this.Text = "BankFintech — Notifications";
            this.Size = new Size(820, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            var lblTitle = new Label
            {
                Text = "NOTIFICATIONS CENTER",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                Location = new Point(240, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var dgvNotifications = new DataGridView
            {
                Name = "dgvNotifications",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.Controls.Add(dgvNotifications);

            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(240, 248, 255)
            };
            this.Controls.Add(pnlBottom);

            var btnMarkAllRead = new Button
            {
                Text = "MARK ALL AS READ",
                Location = new Point(50, 15),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White
            };
            btnMarkAllRead.Click += (s, e) => MarkAllAsRead();
            pnlBottom.Controls.Add(btnMarkAllRead);

            var btnClose = new Button
            {
                Text = "CLOSE",
                Location = new Point(520, 15),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnClose.Click += (s, e) => this.Close();
            pnlBottom.Controls.Add(btnClose);
        }

        private void LoadNotifications()
        {
            var dgv = this.Controls.Find("dgvNotifications", true).FirstOrDefault() as DataGridView;
            if (dgv == null) return;

            var notifications = _notificationRepo.GetByUserId(_currentUser.Id)
                .OrderByDescending(n => n.SentAt)
                .ToList();

            dgv.DataSource = notifications.Select(n => new
            {
                Date = n.SentAt.ToString("yyyy-MM-dd HH:mm"),
                Type = n.Type,
                Title = n.Title,
                Message = n.Message,
                Status = n.IsRead ? "Read" : "New"
            }).ToList();
        }

        private void MarkAllAsRead()
        {
            var notifications = _notificationRepo.GetByUserId(_currentUser.Id)
                .Where(n => !n.IsRead)
                .ToList();

            foreach (var n in notifications)
            {
                n.IsRead = true;
            }

            JsonDataContext.Instance.CommitChanges();

            MessageBox.Show("All notifications marked as read.", "Success");
            LoadNotifications();
        }
    }
}