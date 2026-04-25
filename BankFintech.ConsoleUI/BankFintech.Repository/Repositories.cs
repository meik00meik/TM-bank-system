using System;
using System.Collections.Generic;
using System.Linq;
using BankFintech.Data;

namespace BankFintech.Repository
{
    public interface IRepository<T> where T : BaseEntity
    {
        T? GetById(Guid id);
        List<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(Guid id);
        bool Exists(Guid id);
        int Count();
    }

    public abstract class BaseRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly JsonDataContext _context = JsonDataContext.Instance;

        public virtual List<T> GetAll() => throw new NotImplementedException("Override GetAll in derived repository");

        public T? GetById(Guid id) => GetAll().FirstOrDefault(x => x.Id == id && !x.IsDeleted);

        public virtual void Add(T entity)
        {
            entity.Touch();
            GetAll().Add(entity);
            _context.SafeCommit();
        }

        public virtual void Update(T entity)
        {
            entity.Touch();
            _context.SafeCommit();
        }

        public virtual void Delete(Guid id)
        {
            var entity = GetById(id);
            if (entity != null)
            {
                entity.IsDeleted = true;
                entity.Touch();
                _context.SafeCommit();
            }
        }

        public bool Exists(Guid id) => GetById(id) != null;
        public int Count() => GetAll().Count(x => !x.IsDeleted);
    }

    public class UserRepository : BaseRepository<User>
    {
        public override List<User> GetAll() => _context.Users;
        public User? GetByEmail(string email) => GetAll().FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        public User? GetByPhone(string phone) => GetAll().FirstOrDefault(u => u.Phone == phone);
    }

    public class BankCardRepository : BaseRepository<BankCard>
    {
        public override List<BankCard> GetAll() => _context.Cards;
        public BankCard? GetByCardNumber(string cardNumber) => GetAll().FirstOrDefault(c => c.CardNumber == cardNumber);
        public List<BankCard> GetByUserId(Guid userId) => GetAll().Where(c => c.UserId == userId).ToList();
    }

    public class BankAccountRepository : BaseRepository<BankAccount>
    {
        public override List<BankAccount> GetAll() => _context.Accounts;
        public BankAccount? GetByAccountNumber(string accountNumber) => GetAll().FirstOrDefault(a => a.AccountNumber == accountNumber);
        public List<BankAccount> GetByUserId(Guid userId) => GetAll().Where(a => a.UserId == userId).ToList();
    }

    public class TransactionRepository : BaseRepository<Transaction>
    {
        public override List<Transaction> GetAll() => _context.Transactions;
        public List<Transaction> GetByAccountId(Guid accountId) => GetAll().Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId).ToList();
    }

    public class LoanRepository : BaseRepository<Loan>
    {
        public override List<Loan> GetAll() => _context.Loans;
        public List<Loan> GetByUserId(Guid userId) => GetAll().Where(l => l.UserId == userId).ToList();
    }

    public class LoanRequestRepository : BaseRepository<LoanRequest>
    {
        public override List<LoanRequest> GetAll() => _context.LoanRequests;
        public List<LoanRequest> GetByUserId(Guid userId) => GetAll().Where(lr => lr.UserId == userId).ToList();
        public List<LoanRequest> GetPending() => GetAll().Where(lr => lr.Status == LoanRequestStatus.Pending).ToList();
    }

    public class NotificationRepository : BaseRepository<Notification>
    {
        public override List<Notification> GetAll() => _context.Notifications;
        public List<Notification> GetByUserId(Guid userId) => GetAll().Where(n => n.UserId == userId && !n.IsRead).ToList();
    }

    public class AuditLogRepository : BaseRepository<AuditLog>
    {
        public override List<AuditLog> GetAll() => _context.AuditLogs;
        public List<AuditLog> GetByUserId(Guid userId) => GetAll().Where(a => a.UserId == userId).ToList();
    }
}