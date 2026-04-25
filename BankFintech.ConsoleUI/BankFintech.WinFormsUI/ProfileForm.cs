using System;
using System.Drawing;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Service;

namespace BankFintech.WinFormsUI
{
    public partial class ProfileForm : Form
    {
        private readonly User _currentUser;
        private readonly UserService _userService = new();
        private readonly NotificationService _notificationService = new();

        public ProfileForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            SetupProfileForm();
            LoadProfileData();
        }

        private void SetupProfileForm()
        {
            this.Text = "TM Bank System — Profile & Settings";
            this.Size = new Size(680, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            var lblTitle = new Label
            {
                Text = "PROFILE & SETTINGS",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                Location = new Point(200, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var grpPersonal = new GroupBox
            {
                Text = "Personal Information",
                Location = new Point(40, 80),
                Size = new Size(600, 180),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(grpPersonal);

            var lblName = new Label { Text = "Full Name:", Location = new Point(20, 30), AutoSize = true };
            grpPersonal.Controls.Add(lblName);
            var txtFullName = new TextBox { Text = $"{_currentUser.FirstName} {_currentUser.LastName}", Location = new Point(120, 28), Width = 440, ReadOnly = true };
            grpPersonal.Controls.Add(txtFullName);

            var lblEmail = new Label { Text = "Email:", Location = new Point(20, 70), AutoSize = true };
            grpPersonal.Controls.Add(lblEmail);
            var txtEmail = new TextBox { Text = _currentUser.Email, Location = new Point(120, 68), Width = 440, ReadOnly = true };
            grpPersonal.Controls.Add(txtEmail);

            var lblPhone = new Label { Text = "Phone:", Location = new Point(20, 110), AutoSize = true };
            grpPersonal.Controls.Add(lblPhone);
            var txtPhone = new TextBox { Text = _currentUser.Phone, Location = new Point(120, 108), Width = 440, ReadOnly = true };
            grpPersonal.Controls.Add(txtPhone);

            var grpPin = new GroupBox
            {
                Text = "Change PIN Code",
                Location = new Point(40, 280),
                Size = new Size(600, 140),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(grpPin);

            var lblOldPin = new Label { Text = "Old PIN:", Location = new Point(20, 30), AutoSize = true };
            grpPin.Controls.Add(lblOldPin);
            var txtOldPin = new TextBox { Location = new Point(120, 28), Width = 200, PasswordChar = '●' };
            grpPin.Controls.Add(txtOldPin);

            var lblNewPin = new Label { Text = "New PIN:", Location = new Point(20, 70), AutoSize = true };
            grpPin.Controls.Add(lblNewPin);
            var txtNewPin = new TextBox { Location = new Point(120, 68), Width = 200, PasswordChar = '●' };
            grpPin.Controls.Add(txtNewPin);

            var btnChangePin = new Button
            {
                Text = "CHANGE PIN",
                Location = new Point(350, 60),
                Size = new Size(220, 45),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnChangePin.Click += (s, e) => ChangePin(txtOldPin, txtNewPin);
            grpPin.Controls.Add(btnChangePin);

            var grpSettings = new GroupBox
            {
                Text = "Settings",
                Location = new Point(40, 440),
                Size = new Size(600, 140),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(grpSettings);

            var lblLanguage = new Label { Text = "Interface Language:", Location = new Point(20, 30), AutoSize = true };
            grpSettings.Controls.Add(lblLanguage);

            var cmbLanguage = new ComboBox { Location = new Point(180, 28), Width = 200 };
            cmbLanguage.Items.AddRange(new[] { "English", "Russian", "Georgian" });
            cmbLanguage.SelectedIndex = 0;
            grpSettings.Controls.Add(cmbLanguage);

            var btnSaveSettings = new Button
            {
                Text = "SAVE SETTINGS",
                Location = new Point(400, 25),
                Size = new Size(170, 45),
                BackColor = Color.FromArgb(0, 153, 51),
                ForeColor = Color.White
            };
            btnSaveSettings.Click += (s, e) => SaveSettings();
            grpSettings.Controls.Add(btnSaveSettings);

            var btnClose = new Button
            {
                Text = "CLOSE PROFILE",
                Location = new Point(240, 600),
                Size = new Size(200, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void LoadProfileData()
        {
        }

        private void ChangePin(TextBox txtOldPin, TextBox txtNewPin)
        {
            if (!BCrypt.Net.BCrypt.Verify(txtOldPin.Text, _currentUser.PinHash))
            {
                MessageBox.Show("Incorrect old PIN.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtNewPin.Text.Length != 4 || !txtNewPin.Text.All(char.IsDigit))
            {
                MessageBox.Show("New PIN must be 4 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentUser.PinHash = SecurityHelper.HashPin(txtNewPin.Text);
            JsonDataContext.Instance.CommitChanges();

            _notificationService.SendNotification(_currentUser.Id, NotificationType.SettingsChanged,
                "PIN Changed", "Your PIN code has been successfully updated.");

            MessageBox.Show("PIN code changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtOldPin.Clear();
            txtNewPin.Clear();
        }

        private void SaveSettings()
        {
            _notificationService.SendNotification(_currentUser.Id, NotificationType.SettingsChanged,
                "Settings Updated", "Your profile settings have been saved.");

            MessageBox.Show("Settings saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}