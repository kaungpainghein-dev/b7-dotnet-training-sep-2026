using DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

//namespace DependencyInjection
//{
//    internal class NotificationController
//    {
//    }
//}


public class NotificationController
{
    //private readonly EmailService _emailService;
    private readonly INotificationService _notificationService;

    public NotificationController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }



    //public NotificationController()
    //{
    //    _emailService = new EmailService();
    //}

    //public void Notify()
    //{
    //    Console.WriteLine("NotificationController.Notify(), .Send() called");
    //    _emailService.Send();
    //}

    public void Notify()
    {
        _notificationService.Send();
    }
}