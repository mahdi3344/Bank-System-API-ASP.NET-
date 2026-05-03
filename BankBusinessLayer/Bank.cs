using BankDataLayer;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankSystem
{
    public class User
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode { get; private set; }

        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; } 
        public string RoleName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int IsActive { get; set; }
        public string PasswordHash { get; set; }

        // This is for refreshing the password in case of update, because the password is not required for update





        // لا يُخزن في DB – فقط للإضافة

        // DTO
        public UserDto UDTO
        {
            get
            {
                return new UserDto(
                    Id,
                    FullName,
                    PhoneNumber,
                    Email,
                    RoleName,
                    CreatedAt,
                    PasswordHash,
                    IsActive 
          
                );
            }
        }

        // Constructor
        public User(UserDto dto)
        {
            Id = dto.Id;
            FullName = dto.FullName;
            PhoneNumber = dto.PhoneNumber;
            Email = dto.Email;
            RoleName = dto.RoleName;
            CreatedAt = dto.CreatedAt;
            IsActive = dto.IsActive;
            PasswordHash = dto.PasswordHash;

            Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
        }


        // ================= PRIVATE METHODS =================


        private bool _AddNewUser()
        {
            if (string.IsNullOrWhiteSpace(PasswordHash))
                return false;

            Id = UserData.AddNewUser(UDTO, PasswordHash);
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
                    if (_AddNewUser())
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

        public static bool Deactivate(int id, string reason)
        {
            return UserData.DeactivateUser(id, reason);
        }

        public static List<UserDto> GetAll()
        {
            return UserData.GetAllUsers();
        }
      

        public static User GetById(int id)
        {
            var dto = UserData.GetById(id);
            return dto == null ? null : new User(dto);
        }

        public static bool IsUserExistById(int UserId)
        {

            return UserData.IsUserExist(UserId);

        }
        public static User GetByEmail(string email)
        {
            var dto = UserData.GetByEmail(email);
            return dto == null ? null : new User(dto);
        }

        public static User GetByPhone(string phone)
        {
            var dto = UserData.GetByPhone(phone);
            return dto == null ? null : new User(dto);
        }
    }
}
