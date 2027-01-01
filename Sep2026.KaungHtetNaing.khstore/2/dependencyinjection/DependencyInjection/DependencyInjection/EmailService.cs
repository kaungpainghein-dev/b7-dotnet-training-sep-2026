using System;
using System.Collections.Generic;
using System.Text;

namespace DependencyInjection
{
    public class EmailService : INotificationService
    {
        public void Send()
        {
            //Console.WriteLine("EmailService Is called");
            Console.WriteLine("Sending notification through Email");

        }

    }
}
