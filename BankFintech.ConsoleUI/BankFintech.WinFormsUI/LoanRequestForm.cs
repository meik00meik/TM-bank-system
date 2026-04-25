using System;
using System.Drawing;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Repository;
using BankFintech.Service;

namespace BankFintech.WinFormsUI
{
    public partial class LoanRequestForm : Form
    {
        private readonly User _currentUser;
        private readonly LoanService _loanService = new();
        private readonly LoanRequestRepository _loanRequestRepo = new();
        private readonly NotificationService _notificationService = new();
        private readonly UserRepository _userRepo = new();

        public LoanRequestForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            SetupLoanRequestForm();
        }

        private void SetupLoanRequestForm()
        {
            this.Text = "TM Bank System — Apply for a Loan";
            this.Size = new Size(620, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            var lblTitle = new Label
            {
                Text = "LOAN APPLICATION",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                Location = new Point(180, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var lblAmount = new Label { Text = "Requested Loan Amount ($):", Location = new Point(50, 90), AutoSize = true };
            this.Controls.Add(lblAmount);

            var txtAmount = new TextBox
            {
                Name = "txtAmount",
                Location = new Point(50, 115),
                Width = 500,
                Font = new Font("Segoe UI", 14)
            };
            this.Controls.Add(txtAmount);

            var lblTerm = new Label { Text = "Loan Term (months):", Location = new Point(50, 170), AutoSize = true };
            this.Controls.Add(lblTerm);

            var cmbTerm = new ComboBox
            {
                Name = "cmbTerm",
                Location = new Point(50, 195),
                Width = 500,
                Font = new Font("Segoe UI", 11)
            };
            cmbTerm.Items.AddRange(new object[] { 6, 12, 18, 24, 36, 48, 60 });
            cmbTerm.SelectedIndex = 2;
            this.Controls.Add(cmbTerm);

            var lblPurpose = new Label { Text = "Purpose of the loan:", Location = new Point(50, 250), AutoSize = true };
            this.Controls.Add(lblPurpose);

            var txtPurpose = new TextBox
            {
                Name = "txtPurpose",
                Location = new Point(50, 275),
                Width = 500,
                Height = 80,
                Multiline = true,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(txtPurpose);

            var lblRate = new Label { Text = "Proposed Interest Rate:", Location = new Point(50, 380), AutoSize = true };
            this.Controls.Add(lblRate);

            var lblRateValue = new Label
            {
                Text = "12.5% APR (system calculated)",
                Location = new Point(250, 380),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                AutoSize = true
            };
            this.Controls.Add(lblRateValue);

            var btnSubmit = new Button
            {
                Text = "SUBMIT LOAN REQUEST",
                Location = new Point(50, 440),
                Size = new Size(500, 60),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White
            };
            btnSubmit.Click += (s, e) => SubmitLoanRequest(txtAmount, cmbTerm, txtPurpose);
            this.Controls.Add(btnSubmit);

            var lblNote = new Label
            {
                Text = "System will automatically check your credit history,\n" +
                       "transaction activity and account status before approval.",
                Location = new Point(50, 520),
                Width = 500,
                Height = 60,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblNote);
        }

        private void SubmitLoanRequest(TextBox txtAmount, ComboBox cmbTerm, TextBox txtPurpose)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid loan amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPurpose.Text))
            {
                MessageBox.Show("Please describe the purpose of the loan.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int term = (int)cmbTerm.SelectedItem;

            var request = _loanService.CreateLoanRequest(_currentUser.Id, amount, term, txtPurpose.Text);

            _notificationService.SendNotification(_currentUser.Id, NotificationType.LoanRequestSubmitted,
                "New Loan Request",
                $"User {_currentUser.FirstName} {_currentUser.LastName} requested ${amount} for {term} months.");

            MessageBox.Show($"Loan request for ${amount} ({term} months) has been submitted successfully!\n\n" +
                            "It is now under review by the bank administrator.\n" +
                            "You will be notified once a decision is made.",
                            "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }
    }
}