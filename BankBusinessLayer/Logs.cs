using BankDataLayer;

namespace BankSystem
{
    public class Logs
    {


        public Logs(int Id, int UserID, string Level, string Message, string Action, string IpAddress, string RequestPath, int? StatusCode, DateTime CreatedAt)
        {
            this.Id = Id;
            this.UserID = UserID;
            this.Level = Level;
            this.Message = Message;
            this.Action = Action;
            this.IpAddress = IpAddress;
            this.RequestPath = RequestPath;
            this.StatusCode = StatusCode;
            this.CreatedAt = CreatedAt;

            //Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
        }


        public Logs()
        {
        }


        public LogsDto LDTO
        {
            get
            {
                return new LogsDto(
                   Id,
                   UserID,
                   Level,
                   Message,
                   Action,
                   IpAddress,
                   RequestPath,
                   StatusCode ?? 0, // Fix: convert int? to int
                   CreatedAt
                );
            }
        }


        //public enum enMode { AddNew = 0, Update = 1 }
        //public enMode Mode { get; private set; }
        public int Id { get; set; }
        public int UserID { get; set; }
        public string Level { get; set; }
        public string Message { get; set; }
        public string? Action { get; set; }
        public string? IpAddress { get; set; }
        public string? RequestPath { get; set; }
        public int? StatusCode { get; set; }
        public DateTime CreatedAt { get; set; }




        // Constructor
        public Logs(LogsDto dto)
        {
            Id = dto.Id;
            UserID = dto.UserID;
            Level = dto.Level;
            Message = dto.Message;
            Action = dto.Action;
            IpAddress = dto.IpAddress;
            RequestPath = dto.RequestPath;
            StatusCode = dto.StatusCode;
            CreatedAt = dto.CreatedAt;

            //Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
        }



        // ================= PRIVATE METHODS =================

        public void AddNewLog()
        {

            Id = LogsData.InsertLog(LDTO);

            //return Id > 0;
        }

        //private bool _UpdateUser()
        //{
        //    //return UserData.UpdateUser(UDTO);
        //}

        // ================= PUBLIC METHODS =================

        //public bool Save()
        //{
        //    switch (Mode)
        //    {
        //        case enMode.AddNew:
        //            if (_AddNewLog())
        //            {
        //                Mode = enMode.Update;
        //                return true;
        //            }
        //            return false;

        //            //case enMode.Update:
        //            //return _UpdateUser();
        //    }

        //    return false;
        //}

        //public static bool Delete(int id)
        //{
        //    //return UserData.DeleteUser(id);
        //}


        public static List<LogsDto> GetAll()
        {
            return LogsData.GetLogs();

        }




        // we will modify this method to get logs by user id and we will use it in the admin dashboard to show the logs of each user


        public static List<LogsDto> GetByUserID(int UserID)
        {
            return LogsData.GetLogsByUserId(UserID);

        }









    }
}





































