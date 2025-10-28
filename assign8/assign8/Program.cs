using System.Drawing;

namespace assign8
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            //1
            /*Rectangle rect = new Rectangle(5.0, 3.0);
            rect.Displayinfo();
            Circle circ = new Circle(4.0);
            circ.Displayinfo();
            */


            //2
            /*IAuthenticationService authService = new BasicAuthenticationService("mohamed", "2920234");
            IAuthenticationService authService2 = new BasicAuthenticationService("mohamed", '1');
            IAuthenticationService authService3 = new BasicAuthenticationService("mohamed", '2',"12345");
            bool isAuthenticated = authService3.AuthenticateUser("magdy", "ereiu");
            bool isAuthorized2 = authService3.AuthorizeUser("mohamed", '1');
            if(isAuthenticated)
            {
                Console.WriteLine("User is authenticated.");
            }
            else
            {
                Console.WriteLine("Authentication failed.");
            }
            if(isAuthorized2)
            {
                Console.WriteLine("User is authorized.");
            }
            else
            {
                Console.WriteLine("Authorization failed.");
            }*/

            //3
            INotificationService noti = new EmailNotificationService();
            noti.SendNotification("hello", "mohamed");


        }
    }
}
