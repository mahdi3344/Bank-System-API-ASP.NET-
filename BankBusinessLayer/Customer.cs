using BankDataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    public class Customer
    {

            public enum enMode { AddNew = 0, Update = 1 }
            public enMode Mode { get; private set; }

            public int Id { get; set; }
            public int UserId { get; set; }
            public string NationalId { get; set; }
            public string Address { get; set; }
            public DateTime DateOfBirth { get; set; }
        
            public CustomerDto CDTO
            {
                get
                {
                    return new CustomerDto(
                       Id,
                       UserId
                       ,
                       NationalId, Address,DateOfBirth
                    );
                }
            }

            // Constructor
            public Customer(CustomerDto dto)
            {
               Id=dto.Id;
            UserId=dto.UserId;
            NationalId=dto.NationalId;
            Address=dto.Address;
            DateOfBirth = dto.BirthDate;

                Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
            }

            // ================= PRIVATE METHODS =================

            private bool _AddNewCustomer()
            {

                Id = CustomerData.AddNewCustomer(CDTO);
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
                        if (_AddNewCustomer())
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


            public static List<CustomerDto> GetAll()
            {
                return CustomerData.GetAllCustomers();
            }


        public static bool CheckNatoinalIdExist(string NatiionalId)
        {

            return CustomerData.NationalIdExist(NatiionalId);
        }

        public static bool CheckExistById(int Id)
        {

            return CustomerData.IsExistById(Id);
        }


        public static Customer GetById(int id)
            {
                var dto = CustomerData.GetById(id);
                return dto == null ? null : new Customer(dto);
            }

            public static Customer GetByNationalId(string NationalId)
            {
                var dto = CustomerData.GetByNationalId(NationalId);
                return dto == null ? null : new Customer(dto);
            }

            public static Customer GetByUserId(int UserId )
            {
                var dto = CustomerData.GetByUserId(UserId);
                return dto == null ? null : new Customer(dto);
            }
        }
    }












