using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDataLayer
{

    public class ATMDto
    {
        public ATMDto(int Id, int CardId, bool IsActive, decimal DailyLimit,DateTime LastWithdrawDate, decimal PerTransactionLimit,decimal DailyWithdrawn,  int FailedAttempt, DateTime CreatedAt, DateTime LastUsedAt )
        {

            this.Id = Id;
            this.CardId = CardId;
            this.IsActive = IsActive;
            this.DailyLimit = DailyLimit;
            this.LastWithdrawDate = LastWithdrawDate;

            this.PerTransactionLimit = PerTransactionLimit;
            this.DailyWithdrawn = DailyWithdrawn;
            this.FailedAttempt = FailedAttempt;
            this.CreatedAt = CreatedAt;
            this.LastUsedAt = LastUsedAt;
          


        }

        public int Id { get; set; }
        public int CardId {  get; set; }
        public bool IsActive { get; set; }
        public decimal DailyLimit { get; set; }
        public decimal PerTransactionLimit { get; set; }
        public decimal DailyWithdrawn {  get; set; }
        public DateTime LastWithdrawDate { get; set; }


        
        public int FailedAttempt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUsedAt { get; set; }

    }




    public class ATMData
    {

        static string _connectionString =
           "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";






        public static List<ATMDto> GetAllATM()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAllATM", connection);

                command.CommandType = CommandType.StoredProcedure;
                var atmList = new List<ATMDto>();

                connection.Open();

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    atmList.Add(new ATMDto(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetInt32(reader.GetOrdinal("CardId")),
                        reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        reader.GetDecimal(reader.GetOrdinal("DailyLimit")),
                        reader.GetDateTime(reader.GetOrdinal("LastWithdrawDate")),

                        reader.GetDecimal(reader.GetOrdinal("DailyWithdrawn")),
                        reader.GetDecimal(reader.GetOrdinal("PerTransactionLimit")),
                        reader.GetInt32(reader.GetOrdinal("FailedAttempts")),
                        reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        reader.GetDateTime(reader.GetOrdinal("LastUsedAt"))
                     

                    ));
                }

                return atmList;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting ATM.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while getting ATM.", ex);
            }
        }





        //public static int AddNewATM(ATMDto dto)
        //{
        //    int NewATMID = -1;

        //    using SqlConnection connection = new SqlConnection(_connectionString);
        //    using SqlCommand command = new SqlCommand("sp_AddATMCard", connection);

        //    command.CommandType = CommandType.StoredProcedure;

        //    command.Parameters.AddWithValue("@CardNumber", dto.CardNumber);
          

        //    connection.Open();

        //    object result = command.ExecuteScalar();

        //    if (result != null)
        //        NewATMID = Convert.ToInt32(result);

        //    return NewATMID;
        //}













        public static string Withdraw(int cardId, decimal amount, int atmId )
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("[sp_WithdrawByATM]", connection);

            command.CommandType = CommandType.StoredProcedure;

            //command.Parameters.Add("@CardId", SqlDbType.Int).Value = cardId;
            //command.Parameters.Add("@Amount", SqlDbType.Decimal).Value = amount;
            //command.Parameters["@Amount"].Precision = 18;
            //command.Parameters["@Amount"].Scale = 2;

            command.Parameters.AddWithValue("@ATMId", atmId);
            command.Parameters.AddWithValue("@CardId", cardId);
            command.Parameters.AddWithValue("@Amount", amount);



            var messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(messageParam);

            connection.Open();
            command.ExecuteNonQuery();

            return messageParam.Value?.ToString() ?? "No message returned";
        }






        public static string Deposit(int cardId, decimal amount, int atmId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("[sp_DepositByATM]", connection);

            command.CommandType = CommandType.StoredProcedure;

            //command.Parameters.Add("@CardId", SqlDbType.Int).Value = cardId;

            //command.Parameters.Add("@Amount", SqlDbType.Decimal).Value = amount;
            //command.Parameters["@Amount"].Precision = 18;
            //command.Parameters["@Amount"].Scale = 2;

            //command.Parameters.Add("@ATMId", SqlDbType.Int)
            //    .Value = atmId.HasValue ? atmId.Value : (object)DBNull.Value;



            command.Parameters.AddWithValue("@ATMId", atmId);
            command.Parameters.AddWithValue("@CardId", cardId);
            command.Parameters.AddWithValue("@Amount", amount);



            var messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 200)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(messageParam);

            connection.Open();
            command.ExecuteNonQuery();

            return messageParam.Value?.ToString() ?? "No message returned";
        }




















    }
}
