using System.Net;
using System.Net.Mail;

namespace CustomerApp.Domain
{
    public class EmailService
    {
        public bool SendRegistrationEmail(Customer customer)
        {
            // Simplified for lab purposes, avoiding actual SMTP calls
            return true;
        }        
    }
}
