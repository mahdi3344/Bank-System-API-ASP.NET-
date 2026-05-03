namespace Server_Side_Bank_System.DTOs.Auth
{
    public class CreateAccountRequest
    {
        public string AccountNumber { get; set; }
        public int CustomerId { get; set; }
        public decimal Balance { get; set; }
        public string AccountType { get; set; }


    }
}
