using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDataLayer
{


    public class CustomerDto
    {
        public CustomerDto(int id, int UserId, string NationalId, string Address, DateTime BirthDate)
        {
            this.Id = id;
            this.UserId = UserId;
            this.NationalId = NationalId;
            this.Address = Address;
            this.BirthDate = BirthDate;

        }

        public int Id { get; set; }
        public int UserId { get; set; }
        public string NationalId { get; set; }
        public string Address { get; set; }
        public DateTime BirthDate { get; set; }

    }


    public static class CustomerData
    {
        static string _connectionString =
            "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";




        public static List<CustomerDto> GetAllCustomers()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAllCustomers", connection);
                var CustomersList = new List<CustomerDto>();
                command.CommandType = CommandType.StoredProcedure;


                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CustomersList.Add(new CustomerDto
                            (


                            reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("NationalId")),
                            reader.GetString(reader.GetOrdinal("Address")),
                            reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))



                            ));
                    }
                }


                return CustomersList;
            }


            catch (SqlException ex)
            {
                // خطأ من SQL (Stored Procedure / Connection / Query)
                throw new Exception("Database error while getting Customer by id.", ex);
            }
            catch (Exception ex)
            {
                // أي خطأ تاني
                throw new Exception("Unexpected error while getting Customer by id.", ex);
            }
        }








        public static CustomerDto GetById(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetCustomerByIdOrUserIdOrNationalIdl", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new CustomerDto(


                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetInt32(reader.GetOrdinal("UserId")),
                        reader.GetString(reader.GetOrdinal("NationalId")),
                        reader.GetString(reader.GetOrdinal("Address")),
                        reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))




                    );
                }

                return null;
            }
            catch (SqlException ex)
            {
                // خطأ من SQL (Stored Procedure / Connection / Query)
                throw new Exception("Database error while getting Customer by id.", ex);
            }
            catch (Exception ex)
            {
                // أي خطأ تاني
                throw new Exception("Unexpected error while getting Customer by id.", ex);
            }
        }




        public static CustomerDto GetByUserId(int UserId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetCustomerByIdOrUserIdOrNationalIdl", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserId", UserId);
                //command.Parameters.AddWithValue("@UserId", DBNull.Value);
                //command.Parameters.AddWithValue("@PhoneNumber", phone);
                //command.Parameters.AddWithValue("@Email", DBNull.Value);


                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new CustomerDto(


                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetInt32(reader.GetOrdinal("UserId")),
                        reader.GetString(reader.GetOrdinal("NationalId")),
                        reader.GetString(reader.GetOrdinal("Address")),
                        reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))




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




        public static CustomerDto GetByNationalId(string NationalId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetCustomerByIdOrUserIdOrNationalIdl", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@NationalId", NationalId);

                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new CustomerDto(

                           reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetInt32(reader.GetOrdinal("UserId")),
                        reader.GetString(reader.GetOrdinal("NationalId")),
                        reader.GetString(reader.GetOrdinal("Address")),
                        reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))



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





        //sp_DeactivateUser




        public static int AddNewCustomer(CustomerDto dto)
        {
            int NewCustomerId = -1;

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand("AddCustomer", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@UserId", dto.UserId);
            command.Parameters.AddWithValue("@NationalId", dto.NationalId);
            command.Parameters.AddWithValue("@Address", dto.Address);
            command.Parameters.AddWithValue("@DateOfBirth", dto.BirthDate);

            connection.Open();

            object result = command.ExecuteScalar();

            if (result != null)
                NewCustomerId = Convert.ToInt32(result);

            return NewCustomerId;
        }



        public static bool NationalIdExist(string NationalId)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.Text;
                command.CommandText = @"
                SELECT COUNT(1)
                FROM Customers
                WHERE NationalId = @NationalId
            ";

                command.Parameters.AddWithValue("@NationalId", NationalId);
                //command.Parameters.AddWithValue("@NationalId", nationalId.Trim());

                connection.Open();
                int count = (int)command.ExecuteScalar();

                connection.Close();
                return count > 0; // true = already exists
            }

        }


        public static bool IsExistById(int Id )
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.Text;
                command.CommandText = @"
                SELECT COUNT(1)
                FROM Customers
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






    }
}
