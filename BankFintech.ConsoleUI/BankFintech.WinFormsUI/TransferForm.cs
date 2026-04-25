using System;
using System.Drawing;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Repository;
using BankFintech.Service;

namespace BankFintech.WinFormsUI
{
    public partial class TransferForm : Form
    {
        private readonly User _currentUser;
        private readonly BankAccountRepository _accountRepo = new();
        private readonly TransactionService _transactionService = new();
        private readonly NotificationService _notificationService = new();

        public TransferForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            SetupTransferForm();
        }

        private void SetupTransferForm()
        {
            this.Text = "TM Bank System — Transfer Money";
            this.Size = new Size(560, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            var lblTitle = new Label
            {
                Text = "MONEY TRANSFER",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                Location = new Point(170, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var lblFrom = new Label { Text = "From Account:", Location = new Point(50, 80) };
            this.Controls.Add(lblFrom);

            var cmbFrom = new ComboBox { Name = "cmbFrom", Location = new Point(50, 105), Width = 440 };
            this.Controls.Add(cmbFrom);

            var lblTo = new Label { Text = "To Account Number or Card:", Location = new Point(50, 150) };
            this.Controls.Add(lblTo);

            var txtTo = new TextBox { Location = new Point(50, 175), Width = 440, Font = new Font("Segoe UI", 11) };
            this.Controls.Add(txtTo);

            var lblAmount = new Label { Text = "Amount:", Location = new Point(50, 220) };
            this.Controls.Add(lblAmount);

            var txtAmount = new TextBox { Location = new Point(50, 245), Width = 440, Font = new Font("Segoe UI", 14) };
            this.Controls.Add(txtAmount);

            var lblPin = new Label { Text = "PIN Code:", Location = new Point(50, 300) };
            this.Controls.Add(lblPin);

            var txtPin = new TextBox
            {
                Location = new Point(50, 325),
                Width = 440,
                PasswordChar = '●',
                Font = new Font("Segoe UI", 14)
            };
            this.Controls.Add(txtPin);

            var btnTransfer = new Button
            {
                Text = "SEND TRANSFER",
                Location = new Point(50, 390),
                Size = new Size(440, 55),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White
            };
            btnTransfer.Click += (s, e) => PerformTransfer(cmbFrom, txtTo, txtAmount, txtPin);
            this.Controls.Add(btnTransfer);
        }

        private void PerformTransfer(ComboBox cmbFrom, TextBox txtTo, TextBox txtAmount, TextBox txtPin)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbFrom.SelectedItem == null)
            {
                MessageBox.Show("Please select source account.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTo.Text))
            {
                MessageBox.Show("Please enter recipient account number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!BCrypt.Net.BCrypt.Verify(txtPin.Text, _currentUser.PinHash))
            {
                MessageBox.Show("Incorrect PIN.", "PIN Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var fromAccount = (BankAccount)cmbFrom.SelectedItem;
            var toAccount = _accountRepo.GetByAccountNumber(txtTo.Text.Trim());

            if (toAccount == null)
            {
                MessageBox.Show("Recipient account not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var success = _transactionService.Transfer(fromAccount.Id, toAccount.Id, amount, txtPin.Text);

            if (success)
            {
                _notificationService.SendNotification(_currentUser.Id, NotificationType.TransferSent,
                    "Transfer Sent", $"${amount} was transferred successfully.");

                MessageBox.Show($"Transfer of ${amount} completed successfully!", "Transfer Completed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("Transfer failed. Check your balance or limits.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadFromAccounts()
        {
            var cmbFrom = this.Controls.Find("cmbFrom", true).FirstOrDefault() as ComboBox;
            if (cmbFrom != null)
            {
                var accounts = _accountRepo.GetByUserId(_currentUser.Id);
                cmbFrom.DataSource = accounts;
                cmbFrom.DisplayMember = "AccountNumber";
            }
        }
    }
}