using System;
using System.Drawing;
using System.Windows.Forms;
using BankFintech.Data;
using BankFintech.Service;

namespace BankFintech.WinFormsUI
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService = new();
        private readonly LanguageService _langService = new();

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblIdentifier;
        private TextBox txtIdentifier;
        private Label lblPin;
        private TextBox txtPin;2
        private Button btnLogin;
        private Button btnDemo;
        private ComboBox cmbLanguage;

        public LoginForm()
        {
            InitializeComponent();
            SetupLoginForm();
            ApplyLanguage();
        }

        private void SetupLoginForm()
        {
            this.Text = "TM Bank System — Login";
            this.Size = new Size(620, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(18, 18, 18);

            var pnlLeft = new Panel
            {
                Location = new Point(0, 0),
                Width = 130,
                Height = 620,
                BackColor = Color.FromArgb(12, 12, 12)
            };
            this.Controls.Add(pnlLeft);

            var lblLang = new Label
            {
                Text = "🌐 Language",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 20),
                AutoSize = true
            };
            pnlLeft.Controls.Add(lblLang);

            cmbLanguage = new ComboBox
            {
                Location = new Point(10, 45),
                Width = 110,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbLanguage.Items.AddRange(new object[] { "English", "Русский", "ქართული" });
            cmbLanguage.SelectedIndex = 0;
            cmbLanguage.SelectedIndexChanged += (s, e) => ChangeLanguage();
            pnlLeft.Controls.Add(cmbLanguage);

            lblTitle = new Label
            {
                Text = "TM BANK SYSTEM",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 170, 255),
                Location = new Point(150, 60),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            lblSubtitle = new Label
            {
                Text = "Modern Banking System",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Gray,
                Location = new Point(175, 105),
                AutoSize = true
            };
            this.Controls.Add(lblSubtitle);

            lblIdentifier = new Label
            {
                Text = "Email / Phone / User ID:",
                Location = new Point(150, 175),
                ForeColor = Color.White,
                AutoSize = true
            };
            this.Controls.Add(lblIdentifier);

            txtIdentifier = new TextBox
            {
                Location = new Point(150, 200),
                Width = 420,
                BackColor = Color.FromArgb(35, 35, 35),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(txtIdentifier);

            lblPin = new Label
            {
                Text = "PIN Code:",
                Location = new Point(150, 250),
                ForeColor = Color.White,
                AutoSize = true
            };
            this.Controls.Add(lblPin);

            txtPin = new TextBox
            {
                Location = new Point(150, 275),
                Width = 420,
                PasswordChar = '●',
                BackColor = Color.FromArgb(35, 35, 35),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11)
            };
            this.Controls.Add(txtPin);

            btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(150, 340),
                Size = new Size(420, 55),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 170, 255),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += (s, e) => AttemptLogin(txtIdentifier.Text.Trim(), txtPin.Text);
            this.Controls.Add(btnLogin);

            btnDemo = new Button
            {
                Text = "Create Demo Account",
                Location = new Point(150, 415),
                Size = new Size(420, 42),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDemo.Click += BtnDemo_Click;
            this.Controls.Add(btnDemo);
        }

        private void ChangeLanguage()
        {
            if (cmbLanguage.SelectedIndex == 0)
                _langService.ChangeLanguage(Language.English);
            else if (cmbLanguage.SelectedIndex == 1)
                _langService.ChangeLanguage(Language.Russian);
            else
                _langService.ChangeLanguage(Language.Georgian);

            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            lblTitle.Text = "TM BANK SYSTEM";
            lblSubtitle.Text = _langService.GetText("Subtitle");
            lblIdentifier.Text = _langService.GetText("EmailPhoneUserId");
            lblPin.Text = _langService.GetText("PinCode");
            btnLogin.Text = _langService.GetText("Login");
            btnDemo.Text = "Create Demo Account";
        }

        private void AttemptLogin(string identifier, string pin)
        {
            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(pin))
            {
                MessageBox.Show("Please enter your login and PIN code", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = _authService.Login(identifier, pin);

            if (user != null)
            {
                this.Hide();
                if (user.Role == UserRole.Admin)
                    new AdminDashboardForm(user).Show();
                else
                    new UserDashboardForm(user).Show();
            }
            else
            {
                MessageBox.Show("Invalid credentials or account is locked.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDemo_Click(object sender, EventArgs e)
        {
            try
            {
                var userService = new UserService();
                var accountService = new AccountService();
                var cardService = new BankCardService();

                var demoUser = userService.CreateUser("Demo", "User", "demo@tm-bank.com", "+995555777888", "1234", Language.English);
                var account = accountService.CreateAccount(demoUser.Id, Currency.GEL);
                cardService.CreateCard(demoUser.Id, account.Id);

                MessageBox.Show("Demo account created!\n\nEmail: demo@tm-bank.com\nPIN: 1234",
                    "Demo Account Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Demo account already exists or error:\n{ex.Message}", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}