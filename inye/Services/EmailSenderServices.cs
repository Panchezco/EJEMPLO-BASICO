namespace inye.Services
{

    //LA INTERFAZ NO IMPLLLEMENTA SOLO DICE QUE SE PUEDE HACER
    public interface IEmailSenderService
    {
        void SendEmail(string email);
    }


    //clase que here4da la interfaz
    public class EmailSenderService : IEmailSenderService
    {
        public void SendEmail(string email)
        {
            Console.WriteLine($"Enviando correo a {email}");
        }
    }
}
