using System;
using System.Drawing;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Repository;
using BankFintech.Service;

namespace BankFintech.WinFormsUI
{
    public partial class CurrencyExchangeForm : Form
    {
        private readonly User _currentUser;
        private readonly ExchangeRateService _exchangeService = new();
        private readonly TransactionService _transactionService = new();
        private readonly BankAccountRepository _accountRepo = new();
        private readonly NotificationService _notificationService = new();

        public CurrencyExchangeForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            SetupCurrencyForm();
            LoadExchangeRates();
        }

        private void SetupCurrencyForm()
        {
            this.Text = "TM Bank System — Currency Exchange";
            this.Size = new Size(680, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);

            var lblTitle = new Label
            {
                Text = "CURRENCY EXCHANGE",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                Location = new Point(200, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            var lblFrom = new Label { Text = "From Currency:", Location = new Point(50, 80), AutoSize = true };
            this.Controls.Add(lblFrom);

            var cmbFrom = new ComboBox { Name = "cmbFrom", Location = new Point(50, 105), Width = 250 };
            cmbFrom.Items.AddRange(new[] { "USD", "EUR", "GEL", "RUB", "TRY" });
            cmbFrom.SelectedIndex = 0;
            this.Controls.Add(cmbFrom);

            var lblFromAmount = new Label { Text = "Amount:", Location = new Point(50, 150), AutoSize = true };
            this.Controls.Add(lblFromAmount);

            var txtFromAmount = new TextBox { Location = new Point(50, 175), Width = 250, Font = new Font("Segoe UI", 14) };
            this.Controls.Add(txtFromAmount);

            var lblTo = new Label { Text = "To Currency:", Location = new Point(370, 80), AutoSize = true };
            this.Controls.Add(lblTo);

            var cmbTo = new ComboBox { Name = "cmbTo", Location = new Point(370, 105), Width = 250 };
            cmbTo.Items.AddRange(new[] { "USD", "EUR", "GEL", "RUB", "TRY" });
            cmbTo.SelectedIndex = 1;
            this.Controls.Add(cmbTo);

            var lblResult = new Label
            {
                Text = "You will receive:",
                Location = new Point(50, 240),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true
            };
            this.Controls.Add(lblResult);

            var lblConvertedAmount = new Label
            {
                Name = "lblConvertedAmount",
                Location = new Point(50, 270),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.DarkGreen,
                AutoSize = true
            };
            this.Controls.Add(lblConvertedAmount);

            var btnExchange = new Button
            {
                Text = "PERFORM EXCHANGE",
                Location = new Point(50, 340),
                Size = new Size(570, 60),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White
            };
            btnExchange.Click += (s, e) => PerformExchange(cmbFrom, txtFromAmount, cmbTo, lblConvertedAmount);
            this.Controls.Add(btnExchange);

            var dgvRates = new DataGridView
            {
                Dock = DockStyle.Bottom,
                Height = 180,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };
            dgvRates.Name = "dgvRates";
            this.Controls.Add(dgvRates);

            var btnRefresh = new Button { Text = "REFRESH RATES", Location = new Point(50, 520), Size = new Size(200, 40) };
            btnRefresh.Click += (s, e) => LoadExchangeRates();
            this.Controls.Add(btnRefresh);
        }

        private void LoadExchangeRates()
        {
            var dgv = this.Controls.Find("dgvRates", true).FirstOrDefault() as DataGridView;
            if (dgv == null) return;

            var rates = JsonDataContext.Instance.ExchangeRates;
            dgv.DataSource = rates.Select(r => new
            {
                From = r.FromCurrency,
                To = r.ToCurrency,
                Rate = r.Rate.ToString("N4"),
                Updated = r.LastUpdated.ToString("HH:mm")
            }).ToList();
        }

        private void PerformExchange(ComboBox cmbFrom, TextBox txtFromAmount, ComboBox cmbTo, Label lblResult)
        {
            if (!decimal.TryParse(txtFromAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Enter valid amount", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbFrom.Text == cmbTo.Text)
            {
                MessageBox.Show("Choose different currencies", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var fromCurrency = (Currency)Enum.Parse(typeof(Currency), cmbFrom.Text);
            var toCurrency = (Currency)Enum.Parse(typeof(Currency), cmbTo.Text);

            decimal rate = _exchangeService.GetRate(fromCurrency, toCurrency);
            decimal result = amount * rate;

            var accounts = _accountRepo.GetByUserId(_currentUser.Id);
            var fromAccount = accounts.FirstOrDefault(a => a.Currency == fromCurrency);
            var toAccount = accounts.FirstOrDefault(a => a.Currency == toCurrency);

            if (fromAccount == null || fromAccount.AvailableBalance < amount)
            {
                MessageBox.Show("Insufficient funds or account not found.", "Error");
                return;
            }

            if (toAccount == null)
            {
                MessageBox.Show($"You don't have a {toCurrency} account.", "Error");
                return;
            }

            fromAccount.Balance -= amount;
            toAccount.Balance += result;

            _accountRepo.Update(fromAccount);
            _accountRepo.Update(toAccount);

            lblResult.Text = $"{result:N2} {toCurrency}";

            MessageBox.Show($"Exchange completed!\n\n{amount} {fromCurrency} → {result:N2} {toCurrency}\nRate: {rate:N4}",
                "Exchange Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _notificationService.SendNotification(_currentUser.Id, NotificationType.CurrencyConversion,
                "Currency Exchanged", $"Successfully exchanged {amount} {fromCurrency} to {result:N2} {toCurrency}");

            this.Close();
        }
    }
}