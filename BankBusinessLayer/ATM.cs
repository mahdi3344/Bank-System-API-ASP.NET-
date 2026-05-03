using BankDataLayer;

namespace BankSystem
{
    public class ATM
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode { get; private set; }
        public int Id { get; set; }
        public int CardId { get; set; }
        public bool IsActive { get; set; }
        public decimal DailyLimit { get; set; }
        public decimal PerTransactionLimit { get; set; }
        public decimal DailyWithdrawn { get; set; }
        public int FailedAttempt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUsedAt { get; set; }
        public DateTime   LastWithdrawDate { get; set; }

        public ATMDto ATDTO
        {
            get
            {
                return new ATMDto(

                   this.Id,
                this.CardId,
                this.IsActive,
                this.DailyLimit,
                this.LastWithdrawDate,
                this.PerTransactionLimit,
                this.DailyWithdrawn,
                this.FailedAttempt,
                this.CreatedAt,
                this.LastUsedAt

                );
            }
        }

        // Constructor
        public ATM(ATMDto dto)
        {
           Id = dto.Id; CardId = dto.CardId;
            IsActive = dto.IsActive;
            DailyLimit = dto.DailyLimit;
            LastWithdrawDate = dto.LastWithdrawDate;
            PerTransactionLimit = dto.PerTransactionLimit;
            DailyWithdrawn = dto.DailyWithdrawn;
            FailedAttempt = dto.FailedAttempt;
            CreatedAt = dto.CreatedAt;
            LastUsedAt = dto.LastUsedAt;

            Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
        }

        // ================= PRIVATE METHODS =================

        private bool AddNewCard()
        {

            //Id = ATMData.AddNewATM(ATMDto);
            return Id > 0;
        }

        //private bool _UpdateUser()
        //{
        //    //return UserData.UpdateUser(UDTO);
        //}

        // ================= PUBLIC METHODS =================

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (AddNewCard())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                    //case enMode.Update:
                    //return _UpdateUser();
            }

            return false;
        }

        //public static bool Delete(int id)
        //{
        //    //return UserData.DeleteUser(id);
        //}


        public static List<ATMDto> GetAll()
        {
            return ATMData.GetAllATM();
        }


        public static string Withdraw(int cardId, decimal amount , int atmId)
        {

            if (BankSystem.Account.GetById(BankSystem.Cards.GetById(cardId).AccountId).Balance < amount)
                return "The amount exceeds your balance";

            return ATMData.Withdraw(cardId, amount, atmId);

        }


        public static string Deposit(int cardId, decimal amount, int atmId)
        {


            return ATMData.Deposit(cardId, amount, atmId);


        }


        //public static bool ExistById(int Id)
        //{

        //    return CardsData.IsExistById(Id);
        //}

        //public static bool ExistByAccountId(int AccountId)
        //{

        //    return CardsData.IsExistAccountId(AccountId);
        //}



        //public static Cards GetById(int id)
        //{
        //    var dto = CardsData.GetCardById(id);
        //    return dto == null ? null : new Cards(dto);
        //}
        //public static Cards GetByAccountId(int AccountId)
        //{
        //    var dto = CardsData.GetCardByAccountId(AccountId);

        //    return dto == null ? null : new Cards(dto);
        //}





        //public static bool DeactiveById(int Id)
        //{

        //    return CardsData.DeactivateCardById(Id);
        //}

        //public static bool DeactiveCardAccountId(int AccountId)
        //{

        //    return CardsData.DeactiveCardAccountId(AccountId);
        //}

        //public static bool IsCardActiveById(int Id)
        //{

        //    return CardsData.IsCardActiveByCardId(Id);
        //}
        //public static bool IsCardActiveByAccountId(int AccountId)
        //{

        //    return CardsData.IsCardActiveByAccountId(AccountId);

        //}

        //public static bool ActiveCardById(int CardId)
        //{

        //    return CardsData.ActiveCardByCardId(CardId);

        //}

        //public static bool ActiveCardByAcountId(int AccountId)
        //{

        //    return CardsData.ActiveCardByAccountId(AccountId);

        //}






























    }

}
