using BankDataLayer;

namespace BankSystem
{
    public class Employee
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode { get; private set; }

        public int Id { get; set; }
        public int UserId { get; set; }
        public string JobTitle { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }

        public EmployeeDto EDTO
        {
            get
            {
                return new EmployeeDto(
                   Id,
                   UserId
                   ,
                   JobTitle, Salary, HireDate
                );
            }
        }

        // Constructor
        public Employee(EmployeeDto dto)
        {
            Id = dto.Id;
            UserId = dto.UserId;
            JobTitle = dto.JobTitle;
            Salary = dto.Salary;
            HireDate = dto.HireDate;

            Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
        }

        // ================= PRIVATE METHODS =================

        private bool _AddNewEmployee()
        {

            Id = EmployeeData.AddEmployee(EDTO);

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
                    if (_AddNewEmployee())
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


        public static List<EmployeeDto> GetAll()
        {
            return EmployeeData.GetAllEmployees();
        }


        public static bool CheckUserIdExist(int UserId)
        {

            return EmployeeData.IsUserIdExist(UserId);
        }
        public static bool CheckIdExist(int Id)
        {

            return EmployeeData.IsIdExist(Id);
        }


        public static Employee GetById(int id)
        {
            var dto = EmployeeData.GetById(id);
            return dto == null ? null : new Employee(dto);
        }



        public static Employee GetByUserId(int UserId)
        {
            var dto = EmployeeData.GetByUserId(UserId);

            return dto == null ? null : new Employee(dto);
        }
















    }






















}
