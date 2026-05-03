using BankDataLayer;

namespace BankSystem
{

    public class AuditLogs
    {






        public int Id { get; set; }
        public int UserId { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }



        public AuditLogsDto ALDto
        {
            get
            {
                return new AuditLogsDto(

                    this.Id = Id,
               this.UserId = UserId,
            this.Action = Action,
            this.EntityName = EntityName,
            this.EntityId = EntityId,
            this.OldValues = OldValues,
            this.NewValues = NewValues,
            this.IpAddress = IpAddress,
            this.CreatedAt = CreatedAt

                );
            }
        }

        // Constructor
        public AuditLogs(AuditLogsDto dto)
        {
            dto.Id = Id;
            dto.UserId = UserId;
            dto.Action = Action;
            dto.EntityName = EntityName;
            dto.EntityId = EntityId;
            dto.OldValues = OldValues;
            dto.NewValues = NewValues;
            dto.IpAddress = IpAddress;
            dto.CreatedAt = CreatedAt;


            //Mode = (Id <= 0) ? enMode.AddNew : enMode.Update;
        }

        public AuditLogs()
        {
            //Mode = enMode.AddNew;
        }




        // ================= PRIVATE METHODS =================

        //private bool AddNewCard()
        //    {

        //        Id = CardsData.AddNewCard(cardDTO);
        //        return Id > 0;
        //    }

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
        //            if (AddNewCard())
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


        public static List<AuditLogsDto> GetAll()
        {
            return AuditLogsData.GetAllAudits();
        }

        public static List<AuditLogsDto> GetAllByUserId(int UserId)
        {
            return AuditLogsData.GetAllAuditsForUser(UserId);
        }

        public void AddNewAuditLog()
        {

            Id = AuditLogsData.InsertAuditLogsList(ALDto);

           
        }






















    }
}



















