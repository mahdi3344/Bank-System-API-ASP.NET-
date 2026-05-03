using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BankDataLayer
{



    public class AuditLogsDto
    {

        public AuditLogsDto(int id, int userId, string action,
         string entityName, string entityId,
         string oldValues, string newValues,
         string ipAddress, DateTime createdAt)
        {
            Id = id;
            UserId = userId;
            Action = action;
            EntityName = entityName;
            EntityId = entityId;
            OldValues = oldValues;
            NewValues = newValues;
            IpAddress = ipAddress;
            CreatedAt = createdAt;
        }


        public int Id { get; set; }
        public int UserId { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }

        
    }


     
    


    public static class AuditLogsData
    {
        static string _connectionString =
           "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";




        public static List<AuditLogsDto> GetAllAudits()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SP_GetAuditLogs", connection);
                var auditLogsList = new List<AuditLogsDto>();
                command.CommandType = CommandType.StoredProcedure;


                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        auditLogsList.Add(new AuditLogsDto
                            (

                            reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("Action")),
                            reader.GetString(reader.GetOrdinal("EntityName")),
                            reader.GetString(reader.GetOrdinal("EntityId")),
                            reader.GetString(reader.GetOrdinal("OldValues")),
                            reader.GetString(reader.GetOrdinal("NewValues")),
                            reader.GetString(reader.GetOrdinal("IpAddress")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt"))

                            ));
                    }
                }



                return auditLogsList;

            }

            catch (SqlException ex)
            {
                // خطأ من SQL (Stored Procedure / Connection / Query)

                throw new Exception("Database error while auditLogsList.", ex);

            }
            catch (Exception ex)
            {
                // أي خطأ تاني
                throw new Exception("Unexpected error while auditLogsList.", ex);

            }



        }




        public static List<AuditLogsDto> GetAllAuditsForUser(int UserId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SP_GetAuditLogs", connection);
                var auditLogsList = new List<AuditLogsDto>();
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserId", UserId);


                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        auditLogsList.Add(new AuditLogsDto
                            (


                            reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("Action")),
                            reader.GetString(reader.GetOrdinal("EntityName")),
                            reader.GetString(reader.GetOrdinal("EntityId")),
                            reader.GetString(reader.GetOrdinal("OldValues")),
                            reader.GetString(reader.GetOrdinal("NewValues")),
                            reader.GetString(reader.GetOrdinal("IpAddress")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt"))


                            ));
                    }
                }


                return auditLogsList;

            }
            catch (SqlException ex)
            {
                // خطأ من SQL (Stored Procedure / Connection / Query)
                throw new Exception("Database error while auditLogsList.", ex);
            }
            catch (Exception ex)
            {
                // أي خطأ تاني
                throw new Exception("Unexpected error while auditLogsList.", ex);
            }


        }



        public static int InsertAuditLogsList(AuditLogsDto Audit)
        {

            int NewAudit = -1;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_InsertAuditLog", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            cmd.Parameters.AddWithValue("@UserId", Audit.UserId);
            cmd.Parameters.AddWithValue("@Action", Audit.Action);
            cmd.Parameters.AddWithValue("@EntityName", (object?)Audit.EntityName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EntityId", (object?)Audit.EntityId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldValues", (object?)Audit.OldValues ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewValues", (object?)Audit.NewValues ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IpAddress", (object?)Audit.IpAddress ?? DBNull.Value);



            object result = cmd.ExecuteScalar();

            if (result != null)
                NewAudit = Convert.ToInt32(result);

            return NewAudit;


        }







    }

}
