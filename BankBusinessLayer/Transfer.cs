using BankDataLayer;


namespace BankSystem
{

    public  class Transfer
    {

        public int UserId { get; set; }
        public string FullName { get; set; }
        public decimal TotalTransfered { get; set; }
        public decimal TotalDeposited { get; set; }
        public decimal TotalWithdrawed { get; set; }
      

        // نفس فكرة SDTO
        public TransferDTO TransferDTO
        {
            get
            {
                return new TransferDTO(
                    this.UserId,
                    this.FullName,
                    this.TotalTransfered,
                    this.TotalDeposited,
                    this.TotalWithdrawed
                );
            }
        }





        public Transfer(TransferDTO Tdto)
        {
           
            UserId=Tdto.UserId;
            FullName=Tdto.FullName;
            TotalWithdrawed = Tdto.TotalWithdraw;
            TotalTransfered = Tdto.TotalTransfer;
            TotalWithdrawed = Tdto.TotalWithdraw;

       
        }




        public static List<TransferDTO> GetTransferSummary()
        {

            return TransferData.GetSummaryTransfer();
        }

        public static TransferDTO GetTransferSummaryForUser(int UserId)
        {

            return TransferData.GetSummaryTransferForUser(UserId);
        }

        // Fix for CS0029: Change return type from TransferDTO to List<TransferDTO>
        public static List<TransferDetailsDTO> GetTransferDetails()
        {
            return TransferData.GetTransferDetails();
        }

        public static List<TransferDetailsDTO> GetTransferDetails(int AccountId)
        {
            return TransferData.GetTransferDetailsForUser(AccountId);
        }



        //public static List<TransferDTO> GetTransferSummaryForUser(int UserId)
        //{

        //    return TransferData.GetSummeryTransfer(UserId);
        //}

        public static bool transfer( int from , int to , decimal amount)
        {

            if (amount == 0) {

                return false;
            }
            else
            {
                return TransferData.transfer(from, to, amount);

            }

        }

        public static bool Deposit(int to, decimal amount)
        {

            if (amount == 0)
            {

                return false;
            }
            else
            {
                return TransferData.Deposit( to, amount);

            }

        }

        public static bool Withdraw(int from, decimal amount)
        {

            if (amount == 0)
            {

                return false;
            }
            else
            {
                return TransferData.Withdraw(from, amount);

            }

        }


    }
}
