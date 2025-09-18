using Northwind.Web.Controllers;
using System.Collections.Generic;
using NUnit.Framework;
using MvcContrib.TestHelper;
using Northwind.Core;
using Rhino.Mocks;
using Northwind.Core.DataInterfaces;
using SharpArch.Testing;
using SharpArch.Testing.NUnit;
using Microsoft.AspNetCore.Mvc;

using NUnit.Framework.Legacy;


namespace Tests.Northwind.Web.Controllers
{
    [TestFixture]
    public class CustomersControllerTests
    {
        [Test]
        public void CanListCustomers() {
            CustomersController controller =
                new CustomersController(CreateMockCustomerRepository());

            var actionResult = controller.Index();

            // Check if it's a ViewResult
            ClassicAssert.IsInstanceOf<ViewResult>(actionResult);

            ViewResult result = (ViewResult)actionResult;

            // Check view name (original used ForView(""))
            ClassicAssert.AreEqual("", result.ViewName);

            ClassicAssert.IsNotNull(result.ViewData);
            ClassicAssert.IsNotNull(result.ViewData.Model as List<Customer>);
            ClassicAssert.AreEqual(2, (result.ViewData.Model as List<Customer>).Count);
        }

        public ICustomerRepository CreateMockCustomerRepository() {
            ICustomerRepository repository = MockRepository.GenerateMock<ICustomerRepository>( );
            repository.Expect(r => r.FindByCountry(null)).IgnoreArguments().Return(CreateCustomers());
            return repository;
        }

        private List<Customer> CreateCustomers() {
            List<Customer> customers = new List<Customer>();

            Customer customer = new Customer("Acme Anvil");
            EntityIdSetter.SetIdOf(customer, "abcde");
            customers.Add(new Customer("Acme Anvil"));
            customers.Add(new Customer("Road Runner Industries"));

            return customers;
        }
    }
}
