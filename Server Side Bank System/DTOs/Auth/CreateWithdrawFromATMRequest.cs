namespace Server_Side_Bank_System.DTOs.Auth
{
    public class CreateWithdrawFromATMRequest
    {


        public int CardId { get; set; }
    
        public decimal Amount { get; set; }
        public int  ATMId { get; set; }


    }
}
