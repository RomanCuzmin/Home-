using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Domain.Entites
{
    public class PersonalData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Patronymic { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
