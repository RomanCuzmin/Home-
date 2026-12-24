using Accouning.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Accounting.Tests.Repositories.Infrastucture
{
    public abstract class RepositoryTestBase
    {
        protected AccountingDbContext Context { get; }

        protected RepositoryTestBase()
        {
            var options = new DbContextOptionsBuilder<AccountingDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            Context = new AccountingDbContext(options);
        }

        public void Dispose()
        {
            Context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
