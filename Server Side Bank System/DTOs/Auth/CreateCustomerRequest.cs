namespace Server_Side_Bank_System.DTOs.Auth
{
    public class CreateCustomerRequest
    {


            public int UserId  { get; set; }
            public string NationalId { get; set; }
            public string Address { get; set; }
            public DateTime DateOfBirth { get; set; }

      


    }
}
