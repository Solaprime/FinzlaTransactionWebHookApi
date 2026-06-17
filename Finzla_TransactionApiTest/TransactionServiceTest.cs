using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TransactionApi.Models.DTO;
using TransactionApi.Repository;
using TransactionApi.Services.Implementation;

namespace Finzla_TransactionApiTest
{
    public  class TransactionServiceTest
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }


        [Fact]
        public async Task Should_Process_New_Transaction()
        {
            var context = GetDbContext();

            var service = new TransactionService(
                context,
                new LoggerFactory().CreateLogger<TransactionService>()
            );

            var request = new TransactionRequestDto
            {
                TransactionId = "TXN1",
                Amount = 10000,
                Currency = "NGN",
                Status = "SUCCESS"
            };

            var result = await service.ProcessTransactionAsync(request);

            Assert.True(result);
            Assert.Single(context.Transactions);
            Assert.Single(context.TransactionSummaries);
        }

        [Fact]
        public async Task Should_Not_Process_Duplicate_Transaction()
        {
            var context = GetDbContext();

            var service = new TransactionService(
                context,
                new LoggerFactory().CreateLogger<TransactionService>()
            );

            var request = new TransactionRequestDto
            {
                TransactionId = "TXN1",
                Amount = 10000,
                Currency = "NGN",
                Status = "SUCCESS"
            };

            await service.ProcessTransactionAsync(request);
            var result = await service.ProcessTransactionAsync(request);

            Assert.False(result);
            Assert.Single(context.Transactions);
        }
    }
}
