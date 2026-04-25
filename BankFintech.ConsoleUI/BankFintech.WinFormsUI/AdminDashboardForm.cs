using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Repository;
using BankFintech.Service;

namespace BankFintech.WinFormsUI
{
    public partial class AdminDashboardForm : Form
    {
        private readonly User _currentAdmin;
        private readonly UserRepository _userRepo = new();
        private readonly BankCardRepository _cardRepo = new();
        private readonly BankAccountRepository _accountRepo = new();
        private readonly LoanRequestRepository _loanRequestRepo = new();
        private readonly LoanRepository _loanRepo = new();
        private readonly TransactionRepository _transactionRepo = new();
        private readonly AuditLogRepository _auditRepo = new();
        private readonly NotificationService _notificationService = new();

        public AdminDashboardForm(User currentAdmin)
        {
            _currentAdmin = currentAdmin;
            InitializeComponent();
            SetupAdminDashboard();
        }

        private void SetupAdminDashboard()
        {
            this.Text = "TM Bank System — Administrator Dashboard";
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

            var lblTitle = new Label
            {
                Text = "ADMINISTRATOR DASHBOARD",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(40, 25),
                AutoSize = true
            };
            pnlTop.Controls.Add(lblTitle);

            var btnLogout = new Button
            {
                Text = "LOGOUT",
                Location = new Point(1200, 20),
                Size = new Size(160, 45),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 102, 204),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.Click += (s, e) => Logout();
            pnlTop.Controls.Add(btnLogout);

            var tabLoans = new TabPage("Loan Requests") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabLoans);
            SetupLoanRequestsTab(tabLoans);

            var tabUsers = new TabPage("All Users") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabUsers);
            SetupUsersTab(tabUsers);

            var tabCards = new TabPage("All Cards") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabCards);
            SetupCardsTab(tabCards);

            var tabAccounts = new TabPage("All Accounts") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabAccounts);
            SetupAccountsTab(tabAccounts);

            var tabTransactions = new TabPage("All Transactions") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabTransactions);
            SetupTransactionsTab(tabTransactions);

            var tabAudit = new TabPage("Audit Logs") { BackColor = Color.FromArgb(30, 30, 30) };
            tabControl.TabPages.Add(tabAudit);
            SetupAuditTab(tabAudit);

            this.Shown += (s, e) => LoadAllData();
        }

        private void SetupLoanRequestsTab(TabPage tab)
        {
            var dgv = new DataGridView
            {
                Name = "dgvLoanRequests",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Black,
                AllowUserToAddRows = false
            };
            tab.Controls.Add(dgv);

            var pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(25, 25, 25)
            };

            var btnApprove = new Button
            {
                Text = "APPROVE SELECTED",
                Location = new Point(20, 12),
                Size = new Size(220, 45),
                BackColor = Color.FromArgb(0, 153, 51),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnApprove.Click += (s, e) => ApproveSelectedRequest();
            pnlButtons.Controls.Add(btnApprove);

            var btnReject = new Button
            {
                Text = "✖ REJECT SELECTED",
                Location = new Point(260, 12),
                Size = new Size(220, 45),
                BackColor = Color.FromArgb(204, 51, 51),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnReject.Click += (s, e) => RejectSelectedRequest();
            pnlButtons.Controls.Add(btnReject);

            tab.Controls.Add(pnlButtons);
        }

        private void SetupUsersTab(TabPage tab)
        {
            var dgv = new DataGridView
            {
                Name = "dgvUsers",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Black,
                AllowUserToAddRows = false
            };
            tab.Controls.Add(dgv);

            var pnlButtons = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(25, 25, 25)
            };

            var btnCreate = new Button
            {
                Text = "CREATE NEW USER",
                Location = new Point(20, 12),
                Size = new Size(220, 45),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnCreate.Click += (s, e) => OpenCreateUserDialog();
            pnlButtons.Controls.Add(btnCreate);

            var btnBlock = new Button
            {
                Text = "🔒 BLOCK USER",
                Location = new Point(260, 12),
                Size = new Size(180, 45),
                BackColor = Color.FromArgb(180, 60, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnBlock.Click += (s, e) => BlockSelectedUser();
            pnlButtons.Controls.Add(btnBlock);

            tab.Controls.Add(pnlButtons);
        }

        private void SetupCardsTab(TabPage tab)
        {
            var dgv = new DataGridView
            {
                Name = "dgvCards",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Black,
                AllowUserToAddRows = false
            };
            tab.Controls.Add(dgv);
        }

        private void SetupAccountsTab(TabPage tab)
        {
            var dgv = new DataGridView
            {
                Name = "dgvAccounts",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Black,
                AllowUserToAddRows = false
            };
            tab.Controls.Add(dgv);
        }

        private void SetupTransactionsTab(TabPage tab)
        {
            var dgv = new DataGridView
            {
                Name = "dgvTransactions",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Black,
                AllowUserToAddRows = false
            };
            tab.Controls.Add(dgv);
        }

        private void SetupAuditTab(TabPage tab)
        {
            var dgv = new DataGridView
            {
                Name = "dgvAudit",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                BackgroundColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Black,
                AllowUserToAddRows = false
            };
            tab.Controls.Add(dgv);
        }

        private void LoadAllData()
        {
            var dgvLoans = this.Controls.Find("dgvLoanRequests", true).FirstOrDefault() as DataGridView;
            if (dgvLoans != null)
            {
                var requests = _loanRequestRepo.GetAll().Where(r => !r.IsDeleted).ToList();
                dgvLoans.DataSource = requests.Select(r =>
                {
                    var user = _userRepo.GetById(r.UserId);
                    return new
                    {
                        RequestId = r.Id,
                        User = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown",
                        Amount = $"${r.RequestedAmount:N2}",
                        Term = $"{r.RequestedTermMonths} months",
                        Purpose = r.Purpose,
                        Status = r.Status.ToString(),
                        Date = r.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                    };
                }).ToList();
            }

            var dgvUsers = this.Controls.Find("dgvUsers", true).FirstOrDefault() as DataGridView;
            if (dgvUsers != null)
            {
                dgvUsers.DataSource = _userRepo.GetAll().Where(u => !u.IsDeleted).Select(u => new
                {
                    Id = u.Id,
                    Name = $"{u.FirstName} {u.LastName}",
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role.ToString(),
                    Status = u.Status.ToString(),
                    Registered = u.RegistrationDate.ToString("yyyy-MM-dd")
                }).ToList();
            }

            var dgvCards = this.Controls.Find("dgvCards", true).FirstOrDefault() as DataGridView;
            if (dgvCards != null)
            {
                dgvCards.DataSource = _cardRepo.GetAll().Where(c => !c.IsDeleted).Select(c =>
                {
                    var user = _userRepo.GetById(c.UserId);
                    return new
                    {
                        CardNumber = c.CardNumber,
                        Owner = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown",
                        Expiry = c.ExpiryDate,
                        Status = c.Status.ToString(),
                        Suspicious = c.IsSuspicious ? "Yes" : "No"
                    };
                }).ToList();
            }

            var dgvAccounts = this.Controls.Find("dgvAccounts", true).FirstOrDefault() as DataGridView;
            if (dgvAccounts != null)
            {
                dgvAccounts.DataSource = _accountRepo.GetAll().Where(a => !a.IsDeleted).Select(a =>
                {
                    var user = _userRepo.GetById(a.UserId);
                    return new
                    {
                        AccountNumber = a.AccountNumber,
                        Owner = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown",
                        Currency = a.Currency.ToString(),
                        Balance = a.Balance.ToString("N2"),
                        Status = a.Status.ToString()
                    };
                }).ToList();
            }

            var dgvTx = this.Controls.Find("dgvTransactions", true).FirstOrDefault() as DataGridView;
            if (dgvTx != null)
            {
                dgvTx.DataSource = _transactionRepo.GetAll().Where(t => !t.IsDeleted)
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(200)
                    .Select(t => new
                    {
                        Date = t.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                        Type = t.Type.ToString(),
                        Amount = t.Amount.ToString("N2"),
                        Currency = t.Currency.ToString(),
                        Fee = t.Fee.ToString("N2"),
                        Description = t.Description
                    }).ToList();
            }

            var dgvAudit = this.Controls.Find("dgvAudit", true).FirstOrDefault() as DataGridView;
            if (dgvAudit != null)
            {
                dgvAudit.DataSource = _auditRepo.GetAll().Where(a => !a.IsDeleted)
                    .OrderByDescending(a => a.ActionTime)
                    .Take(200)
                    .Select(a =>
                    {
                        var user = _userRepo.GetById(a.UserId);
                        return new
                        {
                            Time = a.ActionTime.ToString("yyyy-MM-dd HH:mm"),
                            User = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown",
                            Action = a.ActionType.ToString(),
                            Description = a.Description
                        };
                    }).ToList();
            }
        }

        private void ApproveSelectedRequest()
        {
            var dgv = this.Controls.Find("dgvLoanRequests", true).FirstOrDefault() as DataGridView;
            if (dgv?.CurrentRow == null)
            {
                MessageBox.Show("Please select a loan request first.", "No Selection");
                return;
            }

            Guid requestId = (Guid)dgv.CurrentRow.Cells["RequestId"].Value;
            var request = _loanRequestRepo.GetById(requestId);
            if (request == null) return;

            if (request.Status != LoanRequestStatus.Pending)
            {
                MessageBox.Show("This request is already processed.", "Info");
                return;
            }

            request.Status = LoanRequestStatus.Approved;
            _loanRequestRepo.Update(request);

            var loan = new Loan
            {
                UserId = request.UserId,
                Amount = request.RequestedAmount,
                TermMonths = request.RequestedTermMonths,
                InterestRate = request.ProposedInterestRate,
                Purpose = request.Purpose,
                Status = LoanStatus.Active,
                StartDate = DateTime.UtcNow,
                RemainingAmount = request.RequestedAmount,
                NextPaymentDate = DateTime.UtcNow.AddMonths(1)
            };
            _loanRepo.Add(loan);

            var account = _accountRepo.GetByUserId(request.UserId).FirstOrDefault();
            if (account != null)
            {
                account.Balance += request.RequestedAmount;
                _accountRepo.Update(account);
            }

            _notificationService.SendNotification(request.UserId, NotificationType.LoanApproved,
                "Loan Approved", $"Your loan of ${request.RequestedAmount:N2} has been approved!");

            MessageBox.Show("Loan APPROVED and funds credited to user account!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAllData();
        }

        private void RejectSelectedRequest()
        {
            var dgv = this.Controls.Find("dgvLoanRequests", true).FirstOrDefault() as DataGridView;
            if (dgv?.CurrentRow == null)
            {
                MessageBox.Show("Please select a loan request first.", "No Selection");
                return;
            }

            Guid requestId = (Guid)dgv.CurrentRow.Cells["RequestId"].Value;
            var request = _loanRequestRepo.GetById(requestId);
            if (request == null) return;

            if (request.Status != LoanRequestStatus.Pending)
            {
                MessageBox.Show("This request is already processed.", "Info");
                return;
            }

            var reason = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter rejection reason:", "Reject Loan", "Does not meet credit requirements");

            request.Status = LoanRequestStatus.Rejected;
            request.RejectionReason = reason;
            _loanRequestRepo.Update(request);

            _notificationService.SendNotification(request.UserId, NotificationType.LoanRejected,
                "Loan Rejected", $"Your loan request was rejected. Reason: {reason}");

            MessageBox.Show("Loan request REJECTED.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAllData();
        }

        private void BlockSelectedUser()
        {
            var dgv = this.Controls.Find("dgvUsers", true).FirstOrDefault() as DataGridView;
            if (dgv?.CurrentRow == null)
            {
                MessageBox.Show("Please select a user first.", "No Selection");
                return;
            }

            Guid userId = (Guid)dgv.CurrentRow.Cells["Id"].Value;
            var user = _userRepo.GetById(userId);
            if (user == null) return;

            if (user.Id == _currentAdmin.Id)
            {
                MessageBox.Show("You cannot block yourself!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            user.Status = UserStatus.Blocked;
            _userRepo.Update(user);

            MessageBox.Show($"User {user.FirstName} {user.LastName} has been blocked.", "Done");
            LoadAllData();
        }

        private void OpenCreateUserDialog()
        {
            var form = new Form
            {
                Text = "Create New User",
                Size = new Size(460, 420),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = Color.FromArgb(240, 248, 255)
            };

            int y = 20;
            Label MkLabel(string text) { var l = new Label { Text = text, Location = new Point(20, y), AutoSize = true }; y += 40; return l; }
            TextBox MkBox(bool password = false) { var t = new TextBox { Location = new Point(160, y - 38), Width = 260 }; if (password) t.PasswordChar = '●'; return t; }

            var lblFirst = new Label { Text = "First Name:", Location = new Point(20, 20), AutoSize = true };
            var txtFirst = new TextBox { Location = new Point(160, 18), Width = 260 };
            var lblLast = new Label { Text = "Last Name:", Location = new Point(20, 60), AutoSize = true };
            var txtLast = new TextBox { Location = new Point(160, 58), Width = 260 };
            var lblEmail = new Label { Text = "Email:", Location = new Point(20, 100), AutoSize = true };
            var txtEmail = new TextBox { Location = new Point(160, 98), Width = 260 };
            var lblPhone = new Label { Text = "Phone:", Location = new Point(20, 140), AutoSize = true };
            var txtPhone = new TextBox { Location = new Point(160, 138), Width = 260 };
            var lblPin = new Label { Text = "PIN (4 digits):", Location = new Point(20, 180), AutoSize = true };
            var txtPin = new TextBox { Location = new Point(160, 178), Width = 260, PasswordChar = '●' };
            var chkAdmin = new CheckBox { Text = "Admin role", Location = new Point(160, 220) };

            var btnCreate = new Button
            {
                Text = "CREATE USER",
                Location = new Point(160, 270),
                Size = new Size(260, 50),
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            btnCreate.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtFirst.Text) || !txtFirst.Text.Trim().All(c => char.IsLetter(c) || c == ' '))
                {
                    MessageBox.Show("First name must contain only letters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!string.IsNullOrWhiteSpace(txtLast.Text) && !txtLast.Text.Trim().All(c => char.IsLetter(c) || c == ' '))
                {
                    MessageBox.Show("Last name must contain only letters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
                {
                    MessageBox.Show("Enter a valid email address (must contain @ and .)", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!string.IsNullOrWhiteSpace(txtPhone.Text) && !txtPhone.Text.All(c => char.IsDigit(c) || c == '+' || c == '-' || c == ' '))
                {
                    MessageBox.Show("Phone must contain only digits, +, - characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtPin.Text) || txtPin.Text.Length != 4 || !txtPin.Text.All(char.IsDigit))
                {
                    MessageBox.Show("PIN must be exactly 4 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    var role = chkAdmin.Checked ? UserRole.Admin : UserRole.User;
                    var userService = new UserService();
                    var newUser = userService.CreateUser(
                        txtFirst.Text.Trim(),
                        txtLast.Text.Trim(),
                        txtEmail.Text.Trim(),
                        txtPhone.Text.Trim(),
                        txtPin.Text,
                        Language.English,
                        role);

                    MessageBox.Show(
                        $"User created successfully!\n\nID: {newUser.Id}\nName: {newUser.FirstName} {newUser.LastName}\nEmail: {newUser.Email}\nRole: {newUser.Role}",
                        "User Created", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    form.Close();
                    LoadAllData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            form.Controls.AddRange(new Control[]
            {
                lblFirst, txtFirst, lblLast, txtLast,
                lblEmail, txtEmail, lblPhone, txtPhone,
                lblPin, txtPin, chkAdmin, btnCreate
            });

            form.ShowDialog(this);
        }

        private void Logout()
        {
            new AuthService().Logout(_currentAdmin.Id);
            this.Close();
            new LoginForm().Show();
        }
    }
}