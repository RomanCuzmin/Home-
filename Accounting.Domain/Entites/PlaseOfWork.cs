using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Domain.Entites
{
    public class PlaseOfWork
    {
        public int Id { get; set; }
        public string Company { get; set; }
        public string Division { get; set; }
        public string Post { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public ICollection<PayStub> PayStubs { get; set; } = new List<PayStub>();
        public ICollection<WorkDay> WorkDays { get; set; } = new List<WorkDay>();
    }
}
