namespace inye.Services
{
    public interface IEmailReaderService
    {

        string ReadEmail();
    }


    public class EmailReaderService : IEmailReaderService
    {

        public string ReadEmail()
        {
            return "correo@ejemplo.com";
        }


    }
}
