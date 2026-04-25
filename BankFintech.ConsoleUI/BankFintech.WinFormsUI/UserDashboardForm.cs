using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Repository;
using BankFintech.Service;

namespace BankFintech.WinFormsUI
{
    public partial class UserDashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly BankAccountRepository _accountRepo = new();
        private readonly BankCardRepository _cardRepo = new();
        private readonly TransactionRepository _transactionRepo = new();
        private readonly TransactionService _transactionService = new();
        private readonly LoanService _loanService = new();
        private readonly NotificationService _notificationService = new();
        private readonly ExchangeRateService _exchangeService = new();

        public UserDashboardForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            SetupDashboard();
            LoadAllUserData();
        }

        private void SetupDashboard()
        {
            this.Text = $"TM Bank System — {_currentUser.FirstName} {_currentUser.LastName}";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.MinimumSize = new Size(1100, 700);
            this.Load += (s, e) =>
            {
                this.WindowState = FormWindowState.Maximized;
            };

            var tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(tabControl);

            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(0, 102, 204)
            };
            this.Controls.Add(pnlTop);

            var lblWelcome = new Label
            {
                Text = $"Welcome, {_currentUser.FirstName} {_currentUser.LastName}!",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 25),
                AutoSize = true
            };
            pnlTop.Controls.Add(lblWelcome);

            var btnLogout = new Button
            {
                Text = "LOGOUT",
                Location = new Point(1200, 20),
                Size = new Size(140, 40),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 102, 204),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.Click += (s, e) => Logout();
            pnlTop.Controls.Add(btnLogout);

            var tabAccounts = new TabPage("Accounts") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabAccounts);
            SetupAccountsTab(tabAccounts);

            var tabCards = new TabPage("My Cards") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabCards);
            SetupCardsTab(tabCards);

            var tabTransactions = new TabPage("Transactions") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabTransactions);
            SetupTransactionsTab(tabTransactions);

            var tabDeposit = new TabPage("Deposit") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabDeposit);
            SetupDepositTab(tabDeposit);

            var tabTransfer = new TabPage("Transfer") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabTransfer);
            SetupTransferTab(tabTransfer);

            var tabLoans = new TabPage("Loans") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabLoans);
            SetupLoansTab(tabLoans);

            var tabCurrency = new TabPage("Exchange") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabCurrency);
            SetupCurrencyTab(tabCurrency);

            var tabNotifications = new TabPage("Notifications") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabNotifications);
            SetupNotificationsTab(tabNotifications);

            var tabProfile = new TabPage("Profile") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabProfile);
            SetupProfileTab(tabProfile);
        }

        private void SetupAccountsTab(TabPage tab)
        {
            var dgv = CreateDGV("dgvAccounts");
            tab.Controls.Add(dgv);
        }

        private void SetupCardsTab(TabPage tab)
        {
            var dgv = CreateDGV("dgvCards");
            tab.Controls.Add(dgv);
        }

        private void SetupTransactionsTab(TabPage tab)
        {
            var dgv = CreateDGV("dgvTransactions");
            tab.Controls.Add(dgv);
        }

        private void SetupDepositTab(TabPage tab)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            tab.Controls.Add(pnl);

            var lblTitle = new Label
            {
                Text = "CASH DEPOSIT",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 200, 100),
                Location = new Point(40, 30),
                AutoSize = true
            };
            pnl.Controls.Add(lblTitle);

            var lblAccount = new Label { Text = "Select Account:", Location = new Point(40, 90), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblAccount);

            var cmbAccount = new ComboBox
            {
                Name = "depositCmbAccount",
                Location = new Point(40, 115),
                Width = 500,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pnl.Controls.Add(cmbAccount);

            var lblAmount = new Label { Text = "Amount:", Location = new Point(40, 165), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblAmount);

            var txtAmount = new TextBox
            {
                Name = "depositTxtAmount",
                Location = new Point(40, 190),
                Width = 500,
                Font = new Font("Segoe UI", 16),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White
            };
            pnl.Controls.Add(txtAmount);

            var quickPanel = new FlowLayoutPanel { Location = new Point(40, 240), Width = 500, Height = 55, BackColor = Color.Transparent };
            foreach (var amt in new[] { 100, 500, 1000, 5000, 10000 })
            {
                var q = amt;
                var btn = new Button
                {
                    Text = $"${q}",
                    Width = 85,
                    Height = 45,
                    BackColor = Color.FromArgb(50, 50, 70),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btn.Click += (s, e) => txtAmount.Text = q.ToString();
                quickPanel.Controls.Add(btn);
            }
            pnl.Controls.Add(quickPanel);

            var lblPin = new Label { Text = "PIN Code:", Location = new Point(40, 315), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblPin);

            var txtPin = new TextBox
            {
                Location = new Point(40, 340),
                Width = 500,
                PasswordChar = '●',
                Font = new Font("Segoe UI", 16),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White
            };
            pnl.Controls.Add(txtPin);

            var btnDeposit = new Button
            {
                Text = "CONFIRM DEPOSIT",
                Location = new Point(40, 400),
                Size = new Size(500, 60),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 153, 51),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDeposit.Click += (s, e) =>
            {
                if (cmbAccount.SelectedItem == null) { MessageBox.Show("Select an account.", "Error"); return; }
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0) { MessageBox.Show("Enter valid amount.", "Error"); return; }
                if (!BCrypt.Net.BCrypt.Verify(txtPin.Text, _currentUser.PinHash)) { MessageBox.Show("Incorrect PIN.", "Error"); return; }

                var acc = (BankAccount)cmbAccount.SelectedItem;
                var ok = _transactionService.Deposit(acc.Id, amount, txtPin.Text, _currentUser.Id);
                if (ok)
                {
                    _notificationService.SendNotification(_currentUser.Id, NotificationType.Deposit, "Deposit", $"${amount:N2} deposited successfully.");
                    MessageBox.Show($"${amount:N2} deposited successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtAmount.Clear(); txtPin.Clear();
                    LoadAllUserData();
                    RefreshDepositAccounts();
                }
                else MessageBox.Show("Deposit failed.", "Error");
            };
            pnl.Controls.Add(btnDeposit);

            tab.Enter += (s, e) => RefreshDepositAccounts();
        }

        private void RefreshDepositAccounts()
        {
            var cmb = this.Controls.Find("depositCmbAccount", true).FirstOrDefault() as ComboBox;
            if (cmb == null) return;
            var accounts = _accountRepo.GetByUserId(_currentUser.Id);
            cmb.DataSource = accounts;
            cmb.DisplayMember = "AccountNumber";
        }

        private void SetupTransferTab(TabPage tab)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            tab.Controls.Add(pnl);

            var lblTitle = new Label
            {
                Text = "MONEY TRANSFER",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 170, 255),
                Location = new Point(40, 30),
                AutoSize = true
            };
            pnl.Controls.Add(lblTitle);

            var lblFrom = new Label { Text = "From Account:", Location = new Point(40, 90), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblFrom);

            var cmbFrom = new ComboBox
            {
                Name = "transferCmbFrom",
                Location = new Point(40, 115),
                Width = 500,
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pnl.Controls.Add(cmbFrom);

            var lblTo = new Label { Text = "To Account Number:", Location = new Point(40, 165), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblTo);

            var txtTo = new TextBox
            {
                Location = new Point(40, 190),
                Width = 500,
                Font = new Font("Segoe UI", 13),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White
            };
            pnl.Controls.Add(txtTo);

            var lblAmount = new Label { Text = "Amount:", Location = new Point(40, 240), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblAmount);

            var txtAmount = new TextBox
            {
                Location = new Point(40, 265),
                Width = 500,
                Font = new Font("Segoe UI", 16),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White
            };
            pnl.Controls.Add(txtAmount);

            var lblPin = new Label { Text = "PIN Code:", Location = new Point(40, 315), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblPin);

            var txtPin = new TextBox
            {
                Location = new Point(40, 340),
                Width = 500,
                PasswordChar = '●',
                Font = new Font("Segoe UI", 16),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White
            };
            pnl.Controls.Add(txtPin);

            var btnTransfer = new Button
            {
                Text = "SEND TRANSFER",
                Location = new Point(40, 400),
                Size = new Size(500, 60),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTransfer.Click += (s, e) =>
            {
                if (cmbFrom.SelectedItem == null) { MessageBox.Show("Select source account.", "Error"); return; }
                if (string.IsNullOrWhiteSpace(txtTo.Text)) { MessageBox.Show("Enter recipient account number.", "Error"); return; }
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0) { MessageBox.Show("Enter valid amount.", "Error"); return; }
                if (!BCrypt.Net.BCrypt.Verify(txtPin.Text, _currentUser.PinHash)) { MessageBox.Show("Incorrect PIN.", "Error"); return; }

                var fromAcc = (BankAccount)cmbFrom.SelectedItem;
                var toAcc = _accountRepo.GetByAccountNumber(txtTo.Text.Trim());

                if (toAcc == null) { MessageBox.Show("Recipient account not found.", "Error"); return; }
                if (toAcc.Id == fromAcc.Id) { MessageBox.Show("Cannot transfer to the same account.", "Error"); return; }

                var ok = _transactionService.Transfer(fromAcc.Id, toAcc.Id, amount, txtPin.Text);
                if (ok)
                {
                    _notificationService.SendNotification(_currentUser.Id, NotificationType.TransferSent, "Transfer Sent", $"${amount:N2} sent successfully.");
                    MessageBox.Show($"${amount:N2} transferred successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtAmount.Clear(); txtPin.Clear(); txtTo.Clear();
                    LoadAllUserData();
                }
                else MessageBox.Show("Transfer failed. Check your balance.", "Error");
            };
            pnl.Controls.Add(btnTransfer);

            tab.Enter += (s, e) =>
            {
                var cmb = this.Controls.Find("transferCmbFrom", true).FirstOrDefault() as ComboBox;
                if (cmb == null) return;
                var accounts = _accountRepo.GetByUserId(_currentUser.Id);
                cmb.DataSource = accounts;
                cmb.DisplayMember = "AccountNumber";
            };
        }

        private void SetupLoansTab(TabPage tab)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            tab.Controls.Add(pnl);

            var lblTitle = new Label
            {
                Text = "LOANS & CREDIT",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 180, 0),
                Location = new Point(40, 30),
                AutoSize = true
            };
            pnl.Controls.Add(lblTitle);

            var lblMyLoans = new Label { Text = "My Active Loans:", Location = new Point(40, 80), ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true };
            pnl.Controls.Add(lblMyLoans);

            var dgvLoans = new DataGridView
            {
                Name = "dgvMyLoans",
                Location = new Point(40, 110),
                Size = new Size(900, 180),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.Black
            };
            pnl.Controls.Add(dgvLoans);

            var lblSep = new Label { Text = "─── Apply for New Loan ───", Location = new Point(40, 310), ForeColor = Color.Gray, Font = new Font("Segoe UI", 11), AutoSize = true };
            pnl.Controls.Add(lblSep);

            var lblAmount = new Label { Text = "Amount ($):", Location = new Point(40, 345), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblAmount);
            var txtAmount = new TextBox { Location = new Point(160, 342), Width = 200, Font = new Font("Segoe UI", 12), BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White };
            pnl.Controls.Add(txtAmount);

            var lblTerm = new Label { Text = "Term (months):", Location = new Point(380, 345), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblTerm);
            var cmbTerm = new ComboBox { Location = new Point(520, 342), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTerm.Items.AddRange(new object[] { 6, 12, 18, 24, 36, 48, 60 });
            cmbTerm.SelectedIndex = 1;
            pnl.Controls.Add(cmbTerm);

            var lblPurpose = new Label { Text = "Purpose:", Location = new Point(40, 390), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblPurpose);
            var txtPurpose = new TextBox { Location = new Point(40, 415), Width = 600, Height = 60, Multiline = true, BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White };
            pnl.Controls.Add(txtPurpose);

            var btnApply = new Button
            {
                Text = "SUBMIT LOAN REQUEST",
                Location = new Point(40, 495),
                Size = new Size(600, 55),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnApply.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0) { MessageBox.Show("Enter valid amount.", "Error"); return; }
                if (string.IsNullOrWhiteSpace(txtPurpose.Text)) { MessageBox.Show("Enter loan purpose.", "Error"); return; }

                int term = (int)cmbTerm.SelectedItem;
                _loanService.CreateLoanRequest(_currentUser.Id, amount, term, txtPurpose.Text);
                _notificationService.SendNotification(_currentUser.Id, NotificationType.LoanRequestSubmitted, "Loan Request", $"Loan request for ${amount:N2} submitted.");

                MessageBox.Show($"Loan request for ${amount:N2} submitted!\n\nAwaiting admin approval.", "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAmount.Clear(); txtPurpose.Clear();
                LoadMyLoans();
            };
            pnl.Controls.Add(btnApply);

            tab.Enter += (s, e) => LoadMyLoans();
        }

        private void LoadMyLoans()
        {
            var dgv = this.Controls.Find("dgvMyLoans", true).FirstOrDefault() as DataGridView;
            if (dgv == null) return;

            var loanRepo = new LoanRepository();
            var loans = loanRepo.GetByUserId(_currentUser.Id);
            dgv.DataSource = loans.Select(l => new
            {
                Amount = $"${l.Amount:N2}",
                Term = $"{l.TermMonths} months",
                Rate = $"{l.InterestRate}%",
                Remaining = $"${l.RemainingAmount:N2}",
                Status = l.Status.ToString(),
                NextPayment = l.NextPaymentDate.ToString("yyyy-MM-dd")
            }).ToList();
        }

        private void SetupCurrencyTab(TabPage tab)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            tab.Controls.Add(pnl);

            var lblTitle = new Label
            {
                Text = "CURRENCY EXCHANGE",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 140, 0),
                Location = new Point(40, 30),
                AutoSize = true
            };
            pnl.Controls.Add(lblTitle);

            var lblFrom = new Label { Text = "From:", Location = new Point(40, 90), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblFrom);
            var cmbFrom = new ComboBox { Location = new Point(40, 115), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFrom.Items.AddRange(new[] { "USD", "EUR", "GEL", "RUB", "TRY" });
            cmbFrom.SelectedIndex = 0;
            pnl.Controls.Add(cmbFrom);

            var txtFromAmt = new TextBox { Location = new Point(200, 115), Width = 180, Font = new Font("Segoe UI", 13), BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White };
            pnl.Controls.Add(txtFromAmt);

            var lblTo = new Label { Text = "To:", Location = new Point(400, 90), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblTo);
            var cmbTo = new ComboBox { Location = new Point(400, 115), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTo.Items.AddRange(new[] { "USD", "EUR", "GEL", "RUB", "TRY" });
            cmbTo.SelectedIndex = 2;
            pnl.Controls.Add(cmbTo);

            var lblResult = new Label
            {
                Name = "lblExchangeResult",
                Text = "Result: —",
                Location = new Point(40, 170),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 200, 100),
                AutoSize = true
            };
            pnl.Controls.Add(lblResult);

            txtFromAmt.TextChanged += (s, e) =>
            {
                if (decimal.TryParse(txtFromAmt.Text, out decimal amt) && cmbFrom.SelectedItem != null && cmbTo.SelectedItem != null)
                {
                    var from = (Currency)Enum.Parse(typeof(Currency), cmbFrom.Text);
                    var to = (Currency)Enum.Parse(typeof(Currency), cmbTo.Text);
                    decimal rate = _exchangeService.GetRate(from, to);
                    lblResult.Text = $"Result: {amt * rate:N4} {to}";
                }
            };

            var dgvRates = new DataGridView
            {
                Name = "dgvRates",
                Location = new Point(40, 220),
                Size = new Size(600, 180),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.Black
            };
            pnl.Controls.Add(dgvRates);

            var btnExchange = new Button
            {
                Text = "PERFORM EXCHANGE",
                Location = new Point(40, 420),
                Size = new Size(600, 60),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 140, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExchange.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtFromAmt.Text, out decimal amount) || amount <= 0) { MessageBox.Show("Enter valid amount.", "Error"); return; }
                if (cmbFrom.Text == cmbTo.Text) { MessageBox.Show("Choose different currencies.", "Error"); return; }

                var fromCur = (Currency)Enum.Parse(typeof(Currency), cmbFrom.Text);
                var toCur = (Currency)Enum.Parse(typeof(Currency), cmbTo.Text);
                decimal rate = _exchangeService.GetRate(fromCur, toCur);
                decimal result = amount * rate;

                var accounts = _accountRepo.GetByUserId(_currentUser.Id);
                var fromAcc = accounts.FirstOrDefault(a => a.Currency == fromCur);
                var toAcc = accounts.FirstOrDefault(a => a.Currency == toCur);

                if (fromAcc == null || fromAcc.AvailableBalance < amount) { MessageBox.Show("Insufficient funds or no account for this currency.", "Error"); return; }
                if (toAcc == null) { MessageBox.Show($"You don't have a {toCur} account.", "Error"); return; }

                fromAcc.Balance -= amount;
                toAcc.Balance += result;
                _accountRepo.Update(fromAcc);
                _accountRepo.Update(toAcc);

                _notificationService.SendNotification(_currentUser.Id, NotificationType.CurrencyConversion,
                    "Exchange Done", $"{amount} {fromCur} → {result:N2} {toCur}");

                MessageBox.Show($"✔ Exchange completed!\n\n{amount} {fromCur} → {result:N2} {toCur}\nRate: {rate:N4}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtFromAmt.Clear();
                LoadAllUserData();
            };
            pnl.Controls.Add(btnExchange);

            tab.Enter += (s, e) =>
            {
                var dgv = this.Controls.Find("dgvRates", true).FirstOrDefault() as DataGridView;
                if (dgv == null) return;
                dgv.DataSource = JsonDataContext.Instance.ExchangeRates.Select(r => new
                {
                    From = r.FromCurrency.ToString(),
                    To = r.ToCurrency.ToString(),
                    Rate = r.Rate.ToString("N4"),
                    Updated = r.LastUpdated.ToString("HH:mm")
                }).ToList();
            };
        }

        private void SetupNotificationsTab(TabPage tab)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            tab.Controls.Add(pnl);

            var lblTitle = new Label
            {
                Text = "NOTIFICATIONS",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 170, 255),
                Location = new Point(40, 30),
                AutoSize = true
            };
            pnl.Controls.Add(lblTitle);

            var dgv = new DataGridView
            {
                Name = "dgvNotifications",
                Location = new Point(40, 80),
                Size = new Size(900, 450),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.Black,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            pnl.Controls.Add(dgv);

            var btnMarkRead = new Button
            {
                Text = "MARK ALL AS READ",
                Location = new Point(40, 550),
                Size = new Size(250, 50),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnMarkRead.Click += (s, e) =>
            {
                var notifRepo = new NotificationRepository();
                var notifs = notifRepo.GetByUserId(_currentUser.Id).Where(n => !n.IsRead).ToList();
                foreach (var n in notifs) n.IsRead = true;
                JsonDataContext.Instance.CommitChanges();
                MessageBox.Show("All notifications marked as read.", "Done");
                LoadNotifications();
            };
            pnl.Controls.Add(btnMarkRead);

            tab.Enter += (s, e) => LoadNotifications();
        }

        private void LoadNotifications()
        {
            var dgv = this.Controls.Find("dgvNotifications", true).FirstOrDefault() as DataGridView;
            if (dgv == null) return;

            var notifRepo = new NotificationRepository();
            dgv.DataSource = notifRepo.GetAll()
                .Where(n => n.UserId == _currentUser.Id && !n.IsDeleted)
                .OrderByDescending(n => n.SentAt)
                .Select(n => new
                {
                    Date = n.SentAt.ToString("yyyy-MM-dd HH:mm"),
                    Type = n.Type.ToString(),
                    Title = n.Title,
                    Message = n.Message,
                    Status = n.IsRead ? "Read" : "New"
                }).ToList();
        }

        private void SetupProfileTab(TabPage tab)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            tab.Controls.Add(pnl);

            var lblTitle = new Label
            {
                Text = "PROFILE & SETTINGS",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 30),
                AutoSize = true
            };
            pnl.Controls.Add(lblTitle);

            void AddInfo(string label, string value, int y)
            {
                pnl.Controls.Add(new Label { Text = label, Location = new Point(40, y), ForeColor = Color.Gray, AutoSize = true });
                pnl.Controls.Add(new Label { Text = value, Location = new Point(200, y), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoSize = true });
            }

            AddInfo("Full Name:", $"{_currentUser.FirstName} {_currentUser.LastName}", 90);
            AddInfo("Email:", _currentUser.Email, 125);
            AddInfo("Phone:", _currentUser.Phone, 160);
            AddInfo("Role:", _currentUser.Role.ToString(), 195);
            AddInfo("Status:", _currentUser.Status.ToString(), 230);
            AddInfo("Registered:", _currentUser.RegistrationDate.ToString("yyyy-MM-dd"), 265);

            var lblChangePIN = new Label { Text = "─── Change PIN ───", Location = new Point(40, 320), ForeColor = Color.Gray, AutoSize = true };
            pnl.Controls.Add(lblChangePIN);

            var lblOld = new Label { Text = "Old PIN:", Location = new Point(40, 355), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblOld);
            var txtOld = new TextBox { Location = new Point(160, 352), Width = 200, PasswordChar = '●', BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White };
            pnl.Controls.Add(txtOld);

            var lblNew = new Label { Text = "New PIN:", Location = new Point(40, 395), ForeColor = Color.White, AutoSize = true };
            pnl.Controls.Add(lblNew);
            var txtNew = new TextBox { Location = new Point(160, 392), Width = 200, PasswordChar = '●', BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White };
            pnl.Controls.Add(txtNew);

            var btnChangePin = new Button
            {
                Text = "CHANGE PIN",
                Location = new Point(40, 440),
                Size = new Size(320, 50),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnChangePin.Click += (s, e) =>
            {
                if (!BCrypt.Net.BCrypt.Verify(txtOld.Text, _currentUser.PinHash)) { MessageBox.Show("Incorrect old PIN.", "Error"); return; }
                if (txtNew.Text.Length != 4 || !txtNew.Text.All(char.IsDigit)) { MessageBox.Show("New PIN must be 4 digits.", "Error"); return; }

                _currentUser.PinHash = BCrypt.Net.BCrypt.HashPassword(txtNew.Text, 12);
                var userRepo = new UserRepository();
                userRepo.Update(_currentUser);

                _notificationService.SendNotification(_currentUser.Id, NotificationType.SettingsChanged, "PIN Changed", "Your PIN was updated.");
                MessageBox.Show("PIN changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtOld.Clear(); txtNew.Clear();
            };
            pnl.Controls.Add(btnChangePin);
        }

        private DataGridView CreateDGV(string name)
        {
            return new DataGridView
            {
                Name = name,
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Black,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
        }

        private void LoadAllUserData()
        {
            var dgvAcc = this.Controls.Find("dgvAccounts", true).FirstOrDefault() as DataGridView;
            if (dgvAcc != null)
            {
                dgvAcc.DataSource = _accountRepo.GetByUserId(_currentUser.Id).Select(a => new
                {
                    AccountNumber = a.AccountNumber,
                    Currency = a.Currency.ToString(),
                    Balance = a.Balance.ToString("N2"),
                    Available = a.AvailableBalance.ToString("N2"),
                    Status = a.Status.ToString()
                }).ToList();
            }

            var dgvCards = this.Controls.Find("dgvCards", true).FirstOrDefault() as DataGridView;
            if (dgvCards != null)
            {
                dgvCards.DataSource = _cardRepo.GetByUserId(_currentUser.Id).Select(c => new
                {
                    CardNumber = c.CardNumber,
                    Expiry = c.ExpiryDate,
                    Status = c.Status.ToString(),
                    Suspicious = c.IsSuspicious ? "Yes" : "No"
                }).ToList();
            }

            var dgvTx = this.Controls.Find("dgvTransactions", true).FirstOrDefault() as DataGridView;
            if (dgvTx != null)
            {
                var accIds = _accountRepo.GetByUserId(_currentUser.Id).Select(a => a.Id).ToList();
                dgvTx.DataSource = _transactionRepo.GetAll()
                    .Where(t => accIds.Contains(t.FromAccountId) || accIds.Contains(t.ToAccountId))
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(100)
                    .Select(t => new
                    {
                        Date = t.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                        Type = t.Type.ToString(),
                        Amount = t.Amount.ToString("N2"),
                        Currency = t.Currency.ToString(),
                        Fee = t.Fee > 0 ? t.Fee.ToString("N2") : "-",
                        Description = t.Description
                    }).ToList();
            }
        }

        private void Logout()
        {
            new AuthService().Logout(_currentUser.Id);
            this.Close();
            new LoginForm().Show();
        }
    }
}