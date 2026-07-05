using CustomerApp.Domain;
using NUnit.Framework;

namespace CustomerApp.Domain.Tests
{
    public class CustomerTests
    {
        [Test]
        public void GivenANewCustomer_WhenRegister_ThenIsValidatedSavedEmailedSuccessfully()
        {
            Customer customer = Customer.Create(
                "Jose Cuadros","p.cuadros@gmail.com","1234567890","Tacnamandapio","str0ng.pa55");
            
            Validator validator = new Validator();
            bool IsValid = validator.ValidateCustomer(customer);
            DataAccessLayer dataAccessLayer = new DataAccessLayer();
            bool IsSaved = dataAccessLayer.SaveCustomer(customer);
            EmailService email = new EmailService();
            bool IsEmailed = email.SendRegistrationEmail(customer);
            
            Assert.That(customer, Is.Not.Null);
            Assert.That(dataAccessLayer.Customers, Is.Not.Empty);
            Assert.That(IsValid, Is.True);
            Assert.That(IsSaved, Is.True);
            Assert.That(IsEmailed, Is.True);
        }

        [Test]
        public void GivenANewCustomer_WhenRegister_ThenIsRegisteredSuccessfully()
        {
            Customer customer = Customer.Create(
                "Jose Cuadros","p.cuadros@gmail.com","1234567890","Tacnamandapio","str0ng.pa55");
            bool IsRegistered = new CustomerRegistration().RegisterCustomer(customer);
            Assert.That(customer, Is.Not.Null);
            Assert.That(IsRegistered, Is.True);
        }     
    }
}
