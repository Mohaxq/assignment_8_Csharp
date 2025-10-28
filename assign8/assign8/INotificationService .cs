using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign8
{
    internal interface INotificationService
    {
        void SendNotification(string message,string recipient);
    }
}
