using BankDataLayer;

namespace BankSystem
{
    public class Account
    {


        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode { get; private set; }

        public int Id { get; set; }

        public string AccountNumber { get; set; }
        public int CustomerId { get; set; }
        public decimal Balance { get; set; }
        public string AccountType { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDate { get; set; }

        public AccountDto ADTO
        {
            get
            {
                return new AccountDto(
                  Id, AccountNumber, CustomerId, Balance, AccountType, IsActive, CreateDate
                );
            }
        }

        // Constructor
        public Account(AccountDto dto)
        {
            Id = dto.Id;
            AccountNumber = dto.AccountNumber;
            CustomerId = dto.CustomerId;
            Balance = dto.Balance;
            AccountType = dto.AccountType;
            IsActive = dto.IsActive;
            CreateDate = dto.CreatedDate;
            Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
        }

        // ================= PRIVATE METHODS =================

        private bool AddAccount()
        {

            Id = AccountData.AddAccount(ADTO);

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
                    if (AddAccount())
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


        public static List<AccountDto> GetAll()
        {
            return AccountData.GetAllAccounts();
        }


        public static bool CheckAccountNumberIsExist(string AccountNumber)
        {

            return AccountData.IsAccountNumberExist(AccountNumber);
        }

        //public static bool CheckAccountNumberIsExist(string AccountNumber)
        //{

        //    return AccountData(AccountNumber);
        //}

        public static bool CheckIdExist(int Id)
        {

            return AccountData.CheckExistById(Id);
        }


        public static Account GetById(int id)
        {
            var dto = AccountData.GetById(id);
            return dto == null ? null : new Account(dto);
        }

        public static Account GetByAccountNumber(string AccountNumber)
        {
            var dto = AccountData.GetByAccountNumber(AccountNumber);
            return dto == null ? null : new Account(dto);
        }



        public static Account GetByCustomerId(int CutstomerId)
        {
            var dto = AccountData.GetByCustomerId(CutstomerId);

            return dto == null ? null : new Account(dto);
        }







    }




}

