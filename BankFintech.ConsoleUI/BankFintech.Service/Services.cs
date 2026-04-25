using System;
using System.Collections.Generic;
using System.Linq;
using BankFintech.Data;
using BankFintech.Repository;

namespace BankFintech.Service
{
    public static class SecurityHelper
    {
        public static string HashPin(string pin) => BCrypt.Net.BCrypt.HashPassword(pin, 12);
        public static bool VerifyPin(string pin, string hash) => BCrypt.Net.BCrypt.Verify(pin, hash);

        public static string GenerateCardNumber()
        {
            var rnd = new Random();
            return "4" + string.Concat(Enumerable.Range(0, 15).Select(_ => rnd.Next(0, 10).ToString()));
        }

        public static string GenerateAccountNumber(Currency currency)
        {
            var rnd = new Random();
            string prefix = currency switch
            {
                Currency.GEL => "GE",
                Currency.USD => "US",
                Currency.EUR => "EU",
                _ => "XX"
            };
            return prefix + string.Concat(Enumerable.Range(0, 18).Select(_ => rnd.Next(0, 10).ToString()));
        }

        public static bool IsValidPin(string pin) => pin.Length == 4 && pin.All(char.IsDigit);
    }

    public class AuthService
    {
        private readonly UserRepository _userRepo = new();
        private readonly AuditLogRepository _auditRepo = new();

        public User? Login(string identifier, string pin)
        {
            User? user = null;

            if (Guid.TryParse(identifier, out var id))
                user = _userRepo.GetById(id);
            else if (identifier.Contains("@"))
                user = _userRepo.GetByEmail(identifier);
            else
                user = _userRepo.GetByPhone(identifier);

            if (user == null || user.Status != UserStatus.Active || user.IsLocked)
                return null;

            if (!SecurityHelper.VerifyPin(pin, user.PinHash))
            {
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= Constants.MaxLoginAttempts)
                    user.IsLocked = true;
                _userRepo.Update(user);
                return null;
            }

            user.FailedLoginAttempts = 0;
            user.LastLoginDate = DateTime.UtcNow;
            _userRepo.Update(user);

            _auditRepo.Add(new AuditLog { UserId = user.Id, ActionType = AuditActionType.Login, Description = $"Successful login from {identifier}" });

            return user;
        }

        public void Logout(Guid userId)
        {
            _auditRepo.Add(new AuditLog { UserId = userId, ActionType = AuditActionType.Logout, Description = "User logged out" });
        }
    }

    public class UserService
    {
        private readonly UserRepository _userRepo = new();
        private readonly NotificationService _notificationService = new();

        public User CreateUser(string firstName, string lastName, string email, string phone, string pin, Language preferredLanguage = Language.Russian, UserRole role = UserRole.User)
        {
            if (_userRepo.GetByEmail(email) != null)
                throw new InvalidOperationException("User with this email already exists");

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                PreferredLanguage = preferredLanguage,
                Role = role,
                PinHash = SecurityHelper.HashPin(pin)
            };

            _userRepo.Add(user);

            _notificationService.SendNotification(user.Id, NotificationType.LoginSuccess, "Welcome", "Your account has been created successfully.");

            return user;
        }
    }

    public class AccountService
    {
        private readonly BankAccountRepository _accountRepo = new();

        public BankAccount CreateAccount(Guid userId, Currency currency)
        {
            var account = new BankAccount
            {
                UserId = userId,
                Currency = currency,
                AccountNumber = SecurityHelper.GenerateAccountNumber(currency),
                Balance = 1000m
            };

            _accountRepo.Add(account);
            return account;
        }
    }

    public class BankCardService
    {
        private readonly BankCardRepository _cardRepo = new();

        public BankCard CreateCard(Guid userId, Guid accountId)
        {
            var card = new BankCard
            {
                UserId = userId,
                AccountId = accountId,
                CardNumber = SecurityHelper.GenerateCardNumber(),
                ExpiryDate = DateTime.UtcNow.AddYears(4).ToString("MM/yy"),
                PinHash = SecurityHelper.HashPin("1234"),
                CVV = new Random().Next(100, 999).ToString()
            };

            _cardRepo.Add(card);
            return card;
        }
    }

    public class TransactionService
    {
        private readonly TransactionRepository _transactionRepo = new();
        private readonly BankAccountRepository _accountRepo = new();

        public bool Deposit(Guid accountId, decimal amount, string pin, Guid userId)
        {
            var account = _accountRepo.GetById(accountId);
            if (account == null) return false;

            account.Balance += amount;

            var transaction = new Transaction
            {
                Type = TransactionType.Deposit,
                Amount = amount,
                Currency = account.Currency,
                FromAccountId = accountId,
                ToAccountId = accountId,
                Description = "Cash deposit"
            };

            _transactionRepo.Add(transaction);
            _accountRepo.Update(account);
            return true;
        }

        public bool Transfer(Guid fromAccountId, Guid toAccountId, decimal amount, string pin)
        {
            var from = _accountRepo.GetById(fromAccountId);
            var to = _accountRepo.GetById(toAccountId);

            if (from == null || to == null || from.AvailableBalance < amount) return false;

            decimal fee = amount * Constants.DefaultTransferFeePercent / 100;
            from.Balance -= (amount + fee);
            to.Balance += amount;

            _accountRepo.Update(from);
            _accountRepo.Update(to);

            _transactionRepo.Add(new Transaction { Type = TransactionType.TransferOut, Amount = amount, Currency = from.Currency, FromAccountId = fromAccountId, ToAccountId = toAccountId, Fee = fee, Description = "Transfer sent" });
            _transactionRepo.Add(new Transaction { Type = TransactionType.TransferIn, Amount = amount, Currency = to.Currency, FromAccountId = fromAccountId, ToAccountId = toAccountId, Description = "Transfer received" });

            return true;
        }
    }

    public class LoanService
    {
        private readonly LoanRepository _loanRepo = new();
        private readonly LoanRequestRepository _requestRepo = new();

        public LoanRequest CreateLoanRequest(Guid userId, decimal amount, int months, string purpose)
        {
            var request = new LoanRequest
            {
                UserId = userId,
                RequestedAmount = amount,
                RequestedTermMonths = months,
                ProposedInterestRate = 12.5m,
                Purpose = purpose
            };

            _requestRepo.Add(request);
            return request;
        }
    }

    public class NotificationService
    {
        private readonly NotificationRepository _notificationRepo = new();

        public void SendNotification(Guid userId, NotificationType type, string title, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message
            };

            _notificationRepo.Add(notification);
        }
    }

    public class ExchangeRateService
    {
        private readonly JsonDataContext _context = JsonDataContext.Instance;

        public decimal GetRate(Currency from, Currency to)
        {
            var rate = _context.ExchangeRates.FirstOrDefault(r => r.FromCurrency == from && r.ToCurrency == to);
            return rate?.Rate ?? 1.0m;
        }

        public void UpdateRates()
        {
            foreach (var rate in _context.ExchangeRates)
            {
                rate.Rate += (decimal)(new Random().NextDouble() * 0.05 - 0.025);
                rate.LastUpdated = DateTime.UtcNow;
            }
            _context.CommitChanges();
        }
    }

    public class AdminService
    {
        private readonly UserRepository _userRepo = new();
        private readonly LoanRequestRepository _loanRequestRepo = new();
    }
}