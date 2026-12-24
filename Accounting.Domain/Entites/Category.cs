using Accounting.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Accounting.Domain.Entites
{
    public class Category
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public TransactionType Type { get; set; }
        public User User { get; set; }
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
        public ICollection<PayStub> PayStubs { get; set; } = new List<PayStub>();
        public ICollection<Receipt> Receipts { get; set; } = new List<Receipt>();
    }
}
