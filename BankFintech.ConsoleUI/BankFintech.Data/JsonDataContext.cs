using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace BankFintech.Data
{
    public sealed class JsonDataContext
    {
        private static readonly Lazy<JsonDataContext> _instance = new(() => new JsonDataContext());
        public static JsonDataContext Instance => _instance.Value;

        private readonly JsonSerializerOptions _jsonOptions;
        private readonly string _baseDataPath;

        public List<User> Users { get; private set; } = new();
        public List<BankCard> Cards { get; private set; } = new();
        public List<BankAccount> Accounts { get; private set; } = new();
        public List<Transaction> Transactions { get; private set; } = new();
        public List<Loan> Loans { get; private set; } = new();
        public List<LoanRequest> LoanRequests { get; private set; } = new();
        public List<Notification> Notifications { get; private set; } = new();
        public List<AuditLog> AuditLogs { get; private set; } = new();
        public List<ExchangeRate> ExchangeRates { get; private set; } = new();
        public BankSettings Settings { get; private set; } = new();

        private JsonDataContext()
        {
            _baseDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FilePaths.DataFolder);
            EnsureDataDirectoryExists();

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            LoadAllData();
            InitializeDefaultDataIfEmpty();
        }

        private void EnsureDataDirectoryExists()
        {
            if (!Directory.Exists(_baseDataPath))
                Directory.CreateDirectory(_baseDataPath);
        }

        private string GetFullPath(string relativePath) => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

        public void LoadAllData()
        {
            Users = LoadList<User>(FilePaths.UsersFile);
            Cards = LoadList<BankCard>(FilePaths.CardsFile);
            Accounts = LoadList<BankAccount>(FilePaths.AccountsFile);
            Transactions = LoadList<Transaction>(FilePaths.TransactionsFile);
            Loans = LoadList<Loan>(FilePaths.LoansFile);
            LoanRequests = LoadList<LoanRequest>(FilePaths.LoanRequestsFile);
            Notifications = LoadList<Notification>(FilePaths.NotificationsFile);
            AuditLogs = LoadList<AuditLog>(FilePaths.AuditLogsFile);
            ExchangeRates = LoadList<ExchangeRate>(FilePaths.ExchangeRatesFile);

            var settingsList = LoadList<BankSettings>(FilePaths.SettingsFile);
            Settings = settingsList.Count > 0 ? settingsList[0] : new BankSettings();
        }

        private List<T> LoadList<T>(string filePath) where T : BaseEntity, new()
        {
            string fullPath = GetFullPath(filePath);
            if (!File.Exists(fullPath)) return new List<T>();

            try
            {
                string json = File.ReadAllText(fullPath);
                return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }

        public void SaveAllData()
        {
            SaveList(Users, FilePaths.UsersFile);
            SaveList(Cards, FilePaths.CardsFile);
            SaveList(Accounts, FilePaths.AccountsFile);
            SaveList(Transactions, FilePaths.TransactionsFile);
            SaveList(Loans, FilePaths.LoansFile);
            SaveList(LoanRequests, FilePaths.LoanRequestsFile);
            SaveList(Notifications, FilePaths.NotificationsFile);
            SaveList(AuditLogs, FilePaths.AuditLogsFile);
            SaveList(ExchangeRates, FilePaths.ExchangeRatesFile);
            SaveList(new List<BankSettings> { Settings }, FilePaths.SettingsFile);
        }

        private void SaveList<T>(List<T> list, string filePath) where T : BaseEntity
        {
            string fullPath = GetFullPath(filePath);
            try
            {
                if (File.Exists(fullPath))
                    File.Copy(fullPath, fullPath + ".bak", true);

                string json = JsonSerializer.Serialize(list, _jsonOptions);
                File.WriteAllText(fullPath, json);
            }
            catch { }
        }

        private void InitializeDefaultDataIfEmpty()
        {
            if (Users.Count == 0)
            {
                var superAdmin = new User
                {
                    FirstName = "Super",
                    LastName = "Administrator",
                    Email = "admin@bankfintech.com",
                    Phone = "+995555000111",
                    Role = UserRole.Admin,
                    Status = UserStatus.Active,
                    PreferredLanguage = Language.Russian,
                    PinHash = BCrypt.Net.BCrypt.HashPassword("1234")
                };

                Users.Add(superAdmin);
                SaveAllData();

                Console.WriteLine("=== SUPER ADMIN CREATED ===");
                Console.WriteLine("Email: admin@bankfintech.com");
                Console.WriteLine("PIN: 1234");
                Console.WriteLine("===========================");
            }

            if (ExchangeRates.Count == 0)
            {
                ExchangeRates.Add(new ExchangeRate { FromCurrency = Currency.USD, ToCurrency = Currency.GEL, Rate = 2.68m });
                ExchangeRates.Add(new ExchangeRate { FromCurrency = Currency.EUR, ToCurrency = Currency.GEL, Rate = 2.95m });
                ExchangeRates.Add(new ExchangeRate { FromCurrency = Currency.USD, ToCurrency = Currency.EUR, Rate = 0.92m });
                ExchangeRates.Add(new ExchangeRate { FromCurrency = Currency.GEL, ToCurrency = Currency.USD, Rate = 0.37m });
                SaveAllData();
            }
        }

        public void CommitChanges()
        {
            SaveAllData();
            LoadAllData();
        }

        public void SafeCommit()
        {
            Thread.Sleep(30);
            CommitChanges();
        }
    }
}