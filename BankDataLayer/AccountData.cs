using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace BankDataLayer
{
   
    
    public class AccountDto
    {
            public AccountDto(int Id, string AccountNumber, int CustomerId, decimal Balance, string AccountType, bool IsActive, DateTime CreatedDate)
        {

            this.Id = Id;
            this.AccountNumber = AccountNumber;
            this.CustomerId = CustomerId;
            this.Balance = Balance;
            this.AccountType = AccountType;
            this.IsActive = IsActive;
            this.CreatedDate = CreatedDate;
        }

            public int Id { get; set; }
            public string AccountNumber { get; set; }
            public int CustomerId { get; set; }
            public decimal Balance { get; set; }
            public string AccountType { get; set; }
        public bool IsActive   { get; set; }
        public DateTime CreatedDate { get; set; }



    }



    public static class AccountData
    {
            static string _connectionString =
                "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";



        public static List<AccountDto> GetAllAccounts()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAllAccounts", connection);

                var accountsList = new List<AccountDto>();
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        accountsList.Add(new AccountDto(
                            reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetString(reader.GetOrdinal("AccountNumber")),
                            reader.GetInt32(reader.GetOrdinal("CustomerId")),
                            reader.GetDecimal(reader.GetOrdinal("Balance")),
                            reader.GetString(reader.GetOrdinal("AccountType")),
                            reader.GetBoolean(reader.GetOrdinal("IsActive")) ,
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                        ));
                    }
                }

                return accountsList;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while getting all accounts.", ex);
            }
        }




            public static AccountDto GetById(int id)
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    using var command = new SqlCommand("sp_GetAcountByIdOrAccountNumberOrCustomerId", connection);

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Id", id);

                    connection.Open();

                    using var reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        return new AccountDto(

                           reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetString(reader.GetOrdinal("AccountNumber")),
                            reader.GetInt32(reader.GetOrdinal("CustomerId")),
                            reader.GetDecimal(reader.GetOrdinal("Balance")),
                            reader.GetString(reader.GetOrdinal("AccountType")),
                            reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt"))

                        );
                    }

                    return null;
                }
                catch (SqlException ex)
                {
                    // خطأ من SQL (Stored Procedure / Connection / Query)
                    throw new Exception("Database error while getting user by id.", ex);
                }
                catch (Exception ex)
                {
                    // أي خطأ تاني
                    throw new Exception("Unexpected error while getting user by id.", ex);
                }
            }




            public static AccountDto GetByCustomerId(int CustomerId)
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    using var command = new SqlCommand("sp_GetAcountByIdOrAccountNumberOrCustomerId", connection);

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerId", CustomerId);

                    connection.Open();

                    using var reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        return new AccountDto(
                            reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetString(reader.GetOrdinal("AccountNumber")),
                            reader.GetInt32(reader.GetOrdinal("CustomerId")),
                            reader.GetDecimal(reader.GetOrdinal("Balance")),
                            reader.GetString(reader.GetOrdinal("AccountType")),
                            reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                        );
                    }

                    return null;
                }
                catch (SqlException ex)
                {
                    // خطأ من SQL (Stored Procedure / Connection / Query)
                    throw new Exception("Database error while getting user by id.", ex);
                }
                catch (Exception ex)
                {
                    // أي خطأ تاني
                    throw new Exception("Unexpected error while getting user by id.", ex);
                }
            }




        public static AccountDto GetByAccountNumber(string AccountNumber)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAcountByIdOrAccountNumberOrCustomerId", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@AccountNumber", AccountNumber);

                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new AccountDto(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetString(reader.GetOrdinal("AccountNumber")),
                        reader.GetInt32(reader.GetOrdinal("CustomerId")),
                        reader.GetDecimal(reader.GetOrdinal("Balance")),
                        reader.GetString(reader.GetOrdinal("AccountType")),
                        reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                    );
                }

                return null;
            }
            catch (SqlException ex)
            {
                // خطأ من SQL (Stored Procedure / Connection / Query)
                throw new Exception("Database error while getting user by id.", ex);
            }
            catch (Exception ex)
            {
                // أي خطأ تاني
                throw new Exception("Unexpected error while getting user by id.", ex);
            }
        }






        





        public static bool IsAccountNumberExist(string AccountNumber)
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandType = CommandType.Text;
                    command.CommandText = @"
                SELECT COUNT(1)
                FROM Accounts
                WHERE AccountNumber = @AccountNumber 
            ";

                    command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
                    //command.Parameters.AddWithValue("@NationalId", nationalId.Trim());

                    connection.Open();
                    int count = (int)command.ExecuteScalar();

                    connection.Close();
                    return count > 0; // true = already exists
                }



        }

        public static bool CheckExistById(int Id)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.Text;
                command.CommandText = @"
                SELECT COUNT(1)
                FROM Accounts
                WHERE Id = @Id 
            ";

                command.Parameters.AddWithValue("@Id", Id);
                //command.Parameters.AddWithValue("@NationalId", nationalId.Trim());

                connection.Open();
                int count = (int)command.ExecuteScalar();

                connection.Close();
                return count > 0; // true = already exists
            }



        }

        public static int AddAccount(AccountDto dto)
            {
                int NewAccountId = -1;

                using SqlConnection connection = new SqlConnection(_connectionString);
                using SqlCommand command = new SqlCommand("AddAccount", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@CustomerId", dto.CustomerId);
                command.Parameters.AddWithValue("@AccountNumber", dto.AccountNumber);
                command.Parameters.AddWithValue("@Balance", dto.Balance);
                command.Parameters.AddWithValue("@AccountType", dto.AccountType);
                command.Parameters.AddWithValue("@IsActive", dto.IsActive);
                command.Parameters.AddWithValue("@CreatedAt", dto.CreatedDate);



                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                NewAccountId = Convert.ToInt32(result);

                return NewAccountId;
            }















  }
    }



