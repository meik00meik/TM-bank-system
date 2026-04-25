using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using BankFintech.Data;

namespace BankFintech.Data
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public Language PreferredLanguage { get; set; } = Language.Russian;

        public UserRole Role { get; set; } = UserRole.User;
        public UserStatus Status { get; set; } = UserStatus.Active;

        public string PinHash { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; init; } = DateTime.UtcNow;
        public DateTime LastLoginDate { get; set; } = DateTime.MinValue;

        public bool IsLocked { get; set; } = false;
        public int FailedLoginAttempts { get; set; } = 0;

        public List<Guid> CardIds { get; set; } = new();
        public List<Guid> AccountIds { get; set; } = new();
        public List<Guid> LoanIds { get; set; } = new();

        public decimal DailyTransferLimit { get; set; } = 50000m;
        public decimal CurrentDailyTransferred { get; set; } = 0m;
    }

    public class BankCard : BaseEntity
    {
        public string CardNumber { get; set; } = string.Empty;
        public string ExpiryDate { get; set; } = string.Empty;
        public string CVV { get; set; } = string.Empty;
        public string PinHash { get; set; } = string.Empty;

        public Guid UserId { get; set; }
        public Guid AccountId { get; set; }

        public CardStatus Status { get; set; } = CardStatus.Active;
        public bool IsSuspicious { get; set; } = false;

        public decimal DailyLimit { get; set; } = 10000m;
        public List<Guid> TransactionIds { get; set; } = new();
    }

    public class BankAccount : BaseEntity
    {
        public string AccountNumber { get; set; } = string.Empty;
        public Currency Currency { get; set; }
        public decimal Balance { get; set; } = 0m;
        public decimal ReservedAmount { get; set; } = 0m;

        public decimal AvailableBalance => Balance - ReservedAmount;

        public Guid UserId { get; set; }
        public AccountStatus Status { get; set; } = AccountStatus.Active;

        public decimal DailyLimit { get; set; } = 50000m;
        public List<Guid> TransactionIds { get; set; } = new();
    }

    public class Transaction : BaseEntity
    {
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }
        public Guid FromAccountId { get; set; }
        public Guid ToAccountId { get; set; }
        public decimal Fee { get; set; } = 0m;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Completed";
        public Guid RelatedLoanId { get; set; }
    }

    public class Loan : BaseEntity
    {
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public int TermMonths { get; set; }
        public decimal InterestRate { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public LoanStatus Status { get; set; } = LoanStatus.Pending;

        public DateTime StartDate { get; set; }
        public DateTime NextPaymentDate { get; set; }
        public decimal RemainingAmount { get; set; }
        public List<LoanPayment> Payments { get; set; } = new();
    }

    public class LoanRequest : BaseEntity
    {
        public Guid UserId { get; set; }
        public decimal RequestedAmount { get; set; }
        public int RequestedTermMonths { get; set; }
        public decimal ProposedInterestRate { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public LoanRequestStatus Status { get; set; } = LoanRequestStatus.Pending;
        public string RejectionReason { get; set; } = string.Empty;
    }

    public class Notification : BaseEntity
    {
        public Guid UserId { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }

    public class AuditLog : BaseEntity
    {
        public Guid UserId { get; set; }
        public AuditActionType ActionType { get; set; }
        public string Description { get; set; } = string.Empty;
        public string IpAddress { get; set; } = "WinFormsApp";
        public DateTime ActionTime { get; set; } = DateTime.UtcNow;
    }

    public class ExchangeRate : BaseEntity
    {
        public Currency FromCurrency { get; set; }
        public Currency ToCurrency { get; set; }
        public decimal Rate { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    public class BankSettings : BaseEntity
    {
        public decimal DefaultTransferFeePercent { get; set; } = 0.5m;
        public decimal MaxDailyTransferLimit { get; set; } = 100000m;
        public bool MaintenanceMode { get; set; } = false;
        public string BankName { get; set; } = "TM Bank System";
        public List<Currency> SupportedCurrencies { get; set; } = new() { Currency.USD, Currency.EUR, Currency.GEL };
        public Language DefaultLanguage { get; set; } = Language.English;
    }

    public class LoanPayment
    {
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal PrincipalPaid { get; set; }
        public string Status { get; set; } = "Paid";
    }
}