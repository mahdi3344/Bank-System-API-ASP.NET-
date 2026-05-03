using BankDataLayer;

namespace BankSystem
{

    public class Cards
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode { get; private set; }
        public int Id { get; set; }
        public int AccountId { get; set; }
        public decimal Balance { get; set; }
        public string CardNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string CVV { get; set; }
        public bool IsAcitve { get; set; }

        public CardDto cardDTO
        {
            get
            {
                return new CardDto(

                    this.Id,
                    this.AccountId,
                    this.Balance,
                    this.CardNumber,
                    this.ExpiryDate,
                    this.CVV,
                    this.IsAcitve
                );
            }
        }

        // Constructor
        public Cards(CardDto dto)
        {
            Id = dto.Id;
            AccountId = dto.AccountId;
            Balance = dto.Balance;
            CardNumber = dto.CardNumber;
            ExpiryDate = dto.ExpiryDate;
            CVV = dto.CVV;
            IsAcitve = dto.
                IsAcitve;

            Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
        }

        // ================= PRIVATE METHODS =================

        private bool AddNewCard()
        {

            Id = CardsData.AddNewCard(cardDTO);
            return Id > 0;
        }

        //private bool _UpdateUser()
        //{
        //    //return UserData.UpdateUser(UDTO);
        //}

        // ================= PUBLIC METHODS =================

        public  bool Save()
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


        public static List<CardDto> GetAll()
        {
            return CardsData.GetAllCards();
        }


        public static bool ExistById(int Id)
        {

            return CardsData.IsExistById(Id);
        }

        public static bool ExistByAccountId(int AccountId)
        {

            return CardsData.IsExistAccountId(AccountId);
        }



        public static Cards GetById(int id)
        {
            var dto = CardsData.GetCardById(id);
            return dto == null ? null : new Cards(dto);
        }
        public static Cards GetByAccountId(int AccountId)
        {
            var dto = CardsData.GetCardByAccountId(AccountId);

            return dto == null ? null : new Cards(dto);
        }





       public static bool DeactiveById(int Id)
        { 

            return CardsData.DeactivateCardById(Id);
        }

        public static bool DeactiveCardAccountId(int AccountId)
        {

            return CardsData.DeactiveCardAccountId(AccountId);
        }

        public static bool IsCardActiveById(int Id)
        {

            return CardsData.IsCardActiveByCardId(Id);
        }
        public static bool IsCardActiveByAccountId(int AccountId)
        {

            return CardsData.IsCardActiveByAccountId(AccountId);

        }

        public static bool ActiveCardById(int CardId)
        {

            return CardsData.ActiveCardByCardId(CardId);

        }

        public static bool ActiveCardByAcountId(int AccountId)
        {

            return CardsData.ActiveCardByAccountId(AccountId);

        }



























        public static string GenerateNumberByGuidAsString(int digits)
        {
            if (digits <= 0)
                throw new ArgumentException("عدد الأرقام لازم يكون أكبر من صفر");

            var guidDigits = Guid.NewGuid()
                                 .ToString("N")   // بدون شرطات
                                 .Where(char.IsDigit)
                                 .ToArray();

            if (guidDigits.Length < digits)
                throw new Exception("GUID مش جايب أرقام كفاية");

            return new string(guidDigits.Take(digits).ToArray());
        }











    }
}
