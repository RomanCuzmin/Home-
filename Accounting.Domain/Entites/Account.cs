using Accounting.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
namespace Accounting.Domain.Entites
{
    public class Account
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public AccountType Type { get; set; }
        public decimal InitialBalance { get; set; }
        public Currency Currency { get; set; }
        public decimal Balance => InitialBalance + OutgoingTransactions?
                                  .Sum(x => x.TransactionType == TransactionType.Income ? x.Amount :
                                  x.TransactionType == TransactionType.Expense ? -x.Amount : 0) ?? 0;
        public ICollection<Transaction> OutgoingTransactions { get; set; } = new List<Transaction>();
        public ICollection<Transaction> IncomingTransactions { get; set; } = new List<Transaction>();
        public ICollection<PayStub> PayStubs { get; set; } = new List<PayStub>();
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
