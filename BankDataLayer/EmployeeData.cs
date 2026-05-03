using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDataLayer
{
   

        public class EmployeeDto
        {
            public EmployeeDto(int Id, int UserId , string JotTitle , decimal Salary , DateTime HireDate)
            {

                this.Id = Id;
                this.UserId = UserId;
                this.JobTitle = JotTitle;
                this.HireDate = HireDate;
                this.Salary = Salary;
            }

            public int Id { get; set; }
            public int UserId { get; set; }
            public string JobTitle { get; set; }
            public decimal Salary { get; set; }
            public DateTime HireDate { get; set; }


        }



        public static class EmployeeData
        {
            static string _connectionString =
                "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";




            public static List<EmployeeDto> GetAllEmployees()
            {
                try
                {

                    using var connection = new SqlConnection(_connectionString);
                    using var command = new SqlCommand("sp_GetAllEmployees", connection);
                    var EmployeeList = new List<EmployeeDto>();
                    command.CommandType = CommandType.StoredProcedure;


                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmployeeList.Add(new EmployeeDto
                            (


                            reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("JobTitle")),

                            reader.GetDecimal(reader.GetOrdinal("Salary")),
                          
                            reader.GetDateTime(reader.GetOrdinal("HireDate"))



                            ));
                        }
                    }


                    return EmployeeList;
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








            public static EmployeeDto GetById(int id)
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    using var command = new SqlCommand("sp_GetEmployeeByIdOrUserId", connection);

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Id", id);

                    connection.Open();

                    using var reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        return new EmployeeDto(

                             reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("JobTitle")),

                            reader.GetDecimal(reader.GetOrdinal("Salary")),

                            reader.GetDateTime(reader.GetOrdinal("HireDate"))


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




            public static EmployeeDto GetByUserId(int UserId )
            {
                try
                {
                    using var connection = new SqlConnection(_connectionString);
                    using var command = new SqlCommand("sp_GetEmployeeByIdOrUserId", connection);

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserId", UserId);

                    connection.Open();

                    using var reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        return new EmployeeDto(

                             reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("JobTitle")),

                            reader.GetDecimal(reader.GetOrdinal("Salary")),

                            reader.GetDateTime(reader.GetOrdinal("HireDate"))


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












            public static bool IsUserIdExist(int UserId)
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandType = CommandType.Text;
                    command.CommandText = @"
                SELECT COUNT(1)
                FROM Employees
                WHERE UserId = @UserId 
            ";

                    command.Parameters.AddWithValue("@UserId", UserId);
                    //command.Parameters.AddWithValue("@NationalId", nationalId.Trim());

                    connection.Open();
                    int count = (int)command.ExecuteScalar();

                    connection.Close();
                    return count > 0; // true = already exists
                }



            }

            public static bool IsIdExist(int Id)
            {
                using (var connection = new SqlConnection(_connectionString))
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandType = CommandType.Text;
                    command.CommandText = @"
                SELECT COUNT(1)
                FROM Employees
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

            public static int AddEmployee(EmployeeDto dto)
            {
                int newEmployeeId = -1;

                using SqlConnection connection = new SqlConnection(_connectionString);
                using SqlCommand command = new SqlCommand("sp_AddEmployee", connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@UserId", dto.UserId);
                command.Parameters.AddWithValue("@JobTitle", dto.JobTitle);
                command.Parameters.AddWithValue("@Salary", dto.Salary);
                command.Parameters.AddWithValue("@HireDate", dto.HireDate);


                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                    newEmployeeId = Convert.ToInt32(result);

                return newEmployeeId;
            }


















    }
    }









