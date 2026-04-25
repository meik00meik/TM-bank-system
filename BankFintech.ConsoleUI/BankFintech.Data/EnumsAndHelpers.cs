using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BankFintech.Data
{
    #region Enums

    public enum Currency { USD, EUR, GEL, RUB, TRY }

    public enum UserRole { User, Admin }

    public enum UserStatus { Active, Blocked, Suspended, Closed }

    public enum AccountStatus { Active, Inactive, Blocked, Closed, Frozen }

    public enum CardStatus { Active, Blocked, Expired, Lost, Stolen, Suspected }

    public enum LoanRequestStatus { Pending, Approved, Rejected }

    public enum LoanStatus { Pending, Approved, Rejected, Active, Overdue, Closed, Blocked }

    public enum TransactionType
    {
        Deposit, Withdrawal, TransferOut, TransferIn,
        LoanDisbursement, LoanPayment, CurrencyConversion,
        Fee, InterestAccrual, Penalty
    }

    public enum NotificationType
    {
        Deposit, TransferSent, TransferReceived,
        LoanRequestSubmitted, LoanApproved, LoanRejected,
        AccountBlocked, CardBlocked, LoginSuccess,
        SuspiciousActivity, SettingsChanged, SessionExpired,
        CurrencyConversion
    }

    public enum Language { English, Russian, Georgian }

    public enum AuditActionType
    {
        Login, Logout, Deposit, Transfer, LoanRequest, LoanApproval,
        CardBlock, CardUnblock, SettingsChange, UserBlock, CurrencyRateUpdate,
        UserCreate, UserDelete
    }

    #endregion

    #region Base Classes

    public abstract class BaseEntity
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        public void Touch() => UpdatedAt = DateTime.UtcNow;

        protected BaseEntity() { }

        [JsonConstructor]
        protected BaseEntity(Guid id, DateTime createdAt, DateTime updatedAt, bool isDeleted)
        {
            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            IsDeleted = isDeleted;
        }
    }

    #endregion

    #region Language Resources (мультиязычность)

    public static class LanguageResources
    {
        public static readonly Dictionary<Language, Dictionary<string, string>> Resources = new()
        {
            [Language.Russian] = new Dictionary<string, string>
            {
                ["Login"] = "Войти",
                ["EmailPhoneUserId"] = "Email / Телефон / ID пользователя",
                ["PinCode"] = "PIN-код",
                ["Welcome"] = "Добро пожаловать",
                ["Dashboard"] = "Главная панель",
                ["Deposit"] = "Пополнить счёт",
                ["Transfer"] = "Перевести деньги",
                ["Loans"] = "Кредиты",
                ["Notifications"] = "Уведомления",
                ["Profile"] = "Профиль и настройки",
                ["Currency"] = "Обмен валют",
                ["Logout"] = "Выход",
                ["Subtitle"] = "Современная банковская система",
                ["Approve"] = "Одобрить",
                ["Reject"] = "Отклонить",
                ["CreateUser"] = "Создать пользователя"
            },
            [Language.English] = new Dictionary<string, string>
            {
                ["Login"] = "Login",
                ["EmailPhoneUserId"] = "Email / Phone / User ID",
                ["PinCode"] = "PIN Code",
                ["Welcome"] = "Welcome",
                ["Dashboard"] = "Dashboard",
                ["Deposit"] = "Deposit",
                ["Transfer"] = "Transfer Money",
                ["Loans"] = "Loans",
                ["Notifications"] = "Notifications",
                ["Profile"] = "Profile & Settings",
                ["Currency"] = "Currency Exchange",
                ["Logout"] = "Logout",
                ["Subtitle"] = "Modern Banking System",
                ["Approve"] = "Approve",
                ["Reject"] = "Reject",
                ["CreateUser"] = "Create User"
            },
            [Language.Georgian] = new Dictionary<string, string>
            {
                ["Login"] = "შესვლა",
                ["EmailPhoneUserId"] = "Email / ტელეფონი / ID",
                ["PinCode"] = "PIN კოდი",
                ["Welcome"] = "მოგესალმებით",
                ["Dashboard"] = "დაფა",
                ["Deposit"] = "ანგარიშის შევსება",
                ["Transfer"] = "ფულის გადარიცხვა",
                ["Loans"] = "სესხები",
                ["Notifications"] = "შეტყობინებები",
                ["Profile"] = "პროფილი და პარამეტრები",
                ["Currency"] = "ვალუტის გაცვლა",
                ["Logout"] = "გამოსვლა",
                ["Subtitle"] = "თანამედროვე საბანკო სისტემა",
                ["Approve"] = "დადასტურება",
                ["Reject"] = "უარყოფა",
                ["CreateUser"] = "მომხმარებლის შექმნა"
            }
        };

        public static string Get(string key, Language language)
        {
            if (Resources.TryGetValue(language, out var dict) && dict.TryGetValue(key, out var value))
                return value;
            return key;
        }
    }

    #endregion

    #region Helpers

    public static class FilePaths
    {
        public const string DataFolder = "Files";
        public const string UsersFile = "Files/Users.json";
        public const string CardsFile = "Files/Cards.json";
        public const string AccountsFile = "Files/Accounts.json";
        public const string TransactionsFile = "Files/Transactions.json";
        public const string LoansFile = "Files/Loans.json";
        public const string LoanRequestsFile = "Files/LoanRequests.json";
        public const string NotificationsFile = "Files/Notifications.json";
        public const string AuditLogsFile = "Files/AuditLogs.json";
        public const string ExchangeRatesFile = "Files/ExchangeRates.json";
        public const string SettingsFile = "Files/Settings.json";
    }

    public static class Constants
    {
        public const int MaxLoginAttempts = 3;
        public const decimal DefaultTransferFeePercent = 0.5m;
    }

    #endregion
}