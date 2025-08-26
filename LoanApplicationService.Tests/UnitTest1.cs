using NUnit.Framework;

using Microsoft.EntityFrameworkCore;

using LoanApplicationService.Controller;

using LoanApplicationService.Data;

using LoanApplicationService.Models;

using System.Collections.Generic;

using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;

namespace LoanApplicationService.Tests

{

    public class ProductsControllerTests

    {

        private LoanApplicationDbContext _context;

        private LoanApplicationsController _controller;

        [SetUp]

        public void Setup()

        {

            var options = new DbContextOptionsBuilder<LoanApplicationDbContext>()

                .UseInMemoryDatabase(databaseName: "TestDb")

                .Options;

            _context = new LoanApplicationDbContext(options);

            _context.LoanApplications.Add(new LoanApplication { Id = 1, Category="Education", Amount=50000, CreditScore=120 });
            _context.LoanApplications.Add(new LoanApplication { Id = 2, Category = "Education", Amount = 80000, CreditScore = 200 });


            _controller = new LoanApplicationsController(_context);

        }

        //[Test]

        //public async Task GetProducts_ReturnsAllLoans()

        //{

        //    // Act

        //    var result = await _controller.GetLoanApplications();

        //    // Assert

        //    Assert.IsInstanceOf<ActionResult<IEnumerable<LoanApplication>>>(result);

        //    Assert.AreEqual(2, result.Value.Count);

        //}

        [Test]
        public async Task GetProduct_InvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.GetLoanApplication(999);
            // Assert
            Assert.IsInstanceOf<NotFoundResult>(result.Result);
        }

        [TearDown]

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
