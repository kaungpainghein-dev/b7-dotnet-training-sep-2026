using System;
using System.Collections.Generic;
using System.Text;

namespace DependencyInjection
{
    public class SMSService : INotificationService
    {
        public void Send()
        {
            //Console.WriteLine("EmailService Is called");
            Console.WriteLine("Sending notification through SMS");

        }
    }
}
