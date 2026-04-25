using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Repository;
using BankFintech.Service;

namespace BankFintech.WinFormsUI
{
    public partial class DepositForm : Form
    {
        private readonly User _currentUser;
        private readonly BankAccountRepository _accountRepo = new();
        private readonly TransactionService _transactionService = new();
        private readonly NotificationService _notificationService = new();

        public DepositForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            SetupDepositForm();
        }

        private void SetupDepositForm()
        {
            this.Text = "TM Bank System — Deposit Cash";
            this.Size = new Size(520, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            var lblTitle = new Label
            {
                Text = "CASH DEPOSIT",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                Location = new Point(160, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var lblAccount = new Label { Text = "Select Account:", Location = new Point(50, 80), AutoSize = true };
            this.Controls.Add(lblAccount);

            var cmbAccount = new ComboBox
            {
                Name = "cmbAccount",
                Location = new Point(50, 105),
                Width = 400,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(cmbAccount);

            var lblAmount = new Label { Text = "Deposit Amount:", Location = new Point(50, 160), AutoSize = true };
            this.Controls.Add(lblAmount);

            var txtAmount = new TextBox
            {
                Location = new Point(50, 185),
                Width = 400,
                Font = new Font("Segoe UI", 14)
            };
            this.Controls.Add(txtAmount);

            var quickPanel = new FlowLayoutPanel { Location = new Point(50, 230), Width = 400, Height = 50 };
            foreach (var amt in new[] { 100, 500, 1000, 5000, 10000 })
            {
                var btn = new Button { Text = $"${amt}", Width = 70, Height = 40, Margin = new Padding(5) };
                btn.Click += (s, e) => txtAmount.Text = amt.ToString();
                quickPanel.Controls.Add(btn);
            }
            this.Controls.Add(quickPanel);

            var lblPin = new Label { Text = "Enter PIN to confirm:", Location = new Point(50, 300), AutoSize = true };
            this.Controls.Add(lblPin);

            var txtPin = new TextBox
            {
                Location = new Point(50, 325),
                Width = 400,
                PasswordChar = '●',
                Font = new Font("Segoe UI", 14)
            };
            this.Controls.Add(txtPin);

            var btnDeposit = new Button
            {
                Text = "CONFIRM DEPOSIT",
                Location = new Point(50, 380),
                Size = new Size(400, 55),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 153, 51),
                ForeColor = Color.White
            };
            btnDeposit.Click += (s, e) => PerformDeposit(cmbAccount, txtAmount, txtPin);
            this.Controls.Add(btnDeposit);
        }

        private void PerformDeposit(ComboBox cmbAccount, TextBox txtAmount, TextBox txtPin)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Invalid Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbAccount.SelectedItem == null)
            {
                MessageBox.Show("Please select an account.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedAccount = (BankAccount)cmbAccount.SelectedItem;

            if (!BCrypt.Net.BCrypt.Verify(txtPin.Text, _currentUser.PinHash))
            {
                MessageBox.Show("Incorrect PIN. Try again.", "PIN Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var success = _transactionService.Deposit(selectedAccount.Id, amount, txtPin.Text, _currentUser.Id);

            if (success)
            {
                _notificationService.SendNotification(_currentUser.Id, NotificationType.Deposit,
                    "Deposit Successful", $"${amount} has been deposited to your account.");

                MessageBox.Show($"Deposit of ${amount} completed successfully!\n\nNew balance updated.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("Deposit failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadAccounts()
        {
            var cmbAccount = this.Controls.Find("cmbAccount", true).FirstOrDefault() as ComboBox;
            if (cmbAccount != null)
            {
                var accounts = new BankAccountRepository().GetByUserId(_currentUser.Id);
                cmbAccount.DataSource = accounts;
                cmbAccount.DisplayMember = "AccountNumber";
                cmbAccount.ValueMember = "Id";
            }
        }
    }
}