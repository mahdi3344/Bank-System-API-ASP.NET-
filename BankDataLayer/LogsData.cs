using BankDataLayer;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDataLayer
{



    public class LogsDto
    {
        public LogsDto(int Id, int UserID, string Level, string Message, string Action, string IpAddress, string RequestPath, int StatusCode, DateTime CreatedAt)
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




        }



            public int Id { get; set; }
            public int UserID{ get; set; }
            public string Level { get; set; }
            public string Message { get; set; }
            public string? Action { get; set; }
            public string? IpAddress { get; set; }
            public string? RequestPath { get; set; }
            public int? StatusCode { get; set; }
            public DateTime CreatedAt { get; set; }
        

    }



    public static class LogsData
    {
        static string _connectionString =
           "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";




        public static int InsertLog(LogsDto log)
        {

            int NewInsertLog = -1;

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_InsertLog", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Level", log.Level);
            cmd.Parameters.AddWithValue("@Message", log.Message);
            cmd.Parameters.AddWithValue("@UserId", (object?)log.UserID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Action", (object?)log.Action ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IpAddress", (object?)log.IpAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@RequestPath", (object?)log.RequestPath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StatusCode", (object?)log.StatusCode ?? DBNull.Value);

            conn.Open();
          


            object result = cmd.ExecuteScalar();

            if (result != null)
                NewInsertLog = Convert.ToInt32(result);

            return NewInsertLog;


        }
        // ================= Get =================


        public static List<LogsDto> GetLogs()
        {
            var logsList = new List<LogsDto>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_GetLogs", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            
            conn.Open();




            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    logsList.Add(new LogsDto
                    (

                    reader.GetInt32(reader.GetOrdinal("Id")),
                    reader.GetInt32(reader.GetOrdinal("UserId")),
                    reader.GetString(reader.GetOrdinal("Level")),
                    reader.GetString(reader.GetOrdinal("Message")),
                    reader.GetString(reader.GetOrdinal("Action")),
                    reader.GetString(reader.GetOrdinal("IpAddress")),
                    reader.GetString(reader.GetOrdinal("RequestPath")),
                    reader.GetInt32(reader.GetOrdinal("StatusCode")),
                    reader.GetDateTime(reader.GetOrdinal("CreatedAt"))

                    ));
                }
            }

            return logsList;






        }







        public static List<LogsDto> GetLogsByUserId(int UserId)
        {
            var logsList = new List<LogsDto>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_GetLogs", conn);

            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.CommandType = CommandType.StoredProcedure;


            conn.Open();




            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    logsList.Add(new LogsDto
                    (

                    reader.GetInt32(reader.GetOrdinal("Id")),
                    reader.GetInt32(reader.GetOrdinal("UserId")),
                    reader.GetString(reader.GetOrdinal("Level")),
                    reader.GetString(reader.GetOrdinal("Message")),
                    reader.GetString(reader.GetOrdinal("Action")),
                    reader.GetString(reader.GetOrdinal("IpAddress")),
                    reader.GetString(reader.GetOrdinal("RequestPath")),
                    reader.GetInt32(reader.GetOrdinal("StatusCode")),
                    reader.GetDateTime(reader.GetOrdinal("CreatedAt"))

                    ));
                }
            }

            return logsList;






        }







    }

}





















