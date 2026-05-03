using Microsoft.Data.SqlClient;
using System.Data;
using static BankDataLayer.UserData;


namespace BankDataLayer
{

    public class UserDto
    {
        public UserDto(int id, string fullName, string phoneNumber, string email,
                       string roleName , DateTime createdAt, string PasswordHash, int isActive=1)
        {
            Id = id;
            FullName = fullName;
            PhoneNumber = phoneNumber;
            Email = email;
            RoleName = roleName;
            CreatedAt = createdAt;
            IsActive = isActive;
            this.PasswordHash = PasswordHash;
           
        }

        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int IsActive { get; set; }
        public string PasswordHash { get; set; }




    }



    public class RefreshTokenDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string TokenHash { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public DateTime CreatedAt { get; set; }



        public static class RefreshTokenData
        {

            static string _connectionString =
                "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";



            public static void Add(int userId, string tokenHash, DateTime expiresAt)
            {
                using var con = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("sp_AddRefreshToken", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@TokenHash", tokenHash);
                cmd.Parameters.AddWithValue("@ExpiresAt", expiresAt);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            public static List<RefreshTokenDto> GetValidTokens()
            {
                var list = new List<RefreshTokenDto>();

                using var con = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("sp_GetValidRefreshTokens", con);

                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new RefreshTokenDto
                    {
                        Id = reader.GetInt32("Id"),
                        UserId = reader.GetInt32("UserId"),
                        TokenHash = reader.GetString("TokenHash"),
                        ExpiresAt = reader.GetDateTime("ExpiresAt"),
                        CreatedAt = reader.GetDateTime("CreatedAt"),
                        RevokedAt = reader["RevokedAt"] as DateTime?
                    });
                }

                return list;
            }

            public static void Revoke(int id)
            {
                using var con = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("sp_RevokeRefreshToken", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }



    }

    public static class UserData
    {
        static string _connectionString =
            "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";





        // Fix for CS1026 and CS1513 in GetAllUsers method
        public static List<UserDto> GetAllUsers()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAllUsers", connection);
                var UsersList = new List<UserDto>();
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        UsersList.Add(new UserDto
                        (
                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("FullName")),
                            reader.GetString(reader.GetOrdinal("PhoneNumber")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("RoleName")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                            reader.GetString(reader.GetOrdinal("PasswordHash"))
                        ));
                    }
                }

                return UsersList;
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




        public static UserDto GetById(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetUserByIdOrPhoneOrEmail", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserId", id);

                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new UserDto(


                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("FullName")),
                            reader.GetString(reader.GetOrdinal("PhoneNumber")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("RoleName")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                            reader.GetString(reader.GetOrdinal("PasswordHash"))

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




        public static UserDto GetByPhone(string phone)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetUserByPhone", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PhoneNumber", phone.Trim());
                //command.Parameters.AddWithValue("@UserId", DBNull.Value);
                //command.Parameters.AddWithValue("@PhoneNumber", phone);
                //command.Parameters.AddWithValue("@Email", DBNull.Value);


                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new UserDto(


                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("FullName")),
                            reader.GetString(reader.GetOrdinal("PhoneNumber")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("RoleName")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                            reader.GetString(reader.GetOrdinal("PasswordHash"))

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




        public static UserDto GetByEmail(string email)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetUserByIdOrPhoneOrEmail", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Email", email);

                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new UserDto(


                            reader.GetInt32(reader.GetOrdinal("UserId")),
                            reader.GetString(reader.GetOrdinal("FullName")),
                            reader.GetString(reader.GetOrdinal("PhoneNumber")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("RoleName")),
                            reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                            reader.GetString(reader.GetOrdinal("PasswordHash"))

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


        public static bool DeactivateUser(int Id, string reason)
        {
            try
            {

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_DeactivateUser", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserId", Id);
                command.Parameters.AddWithValue("@Reason", reason);


                connection.Open();
                command.ExecuteNonQuery(); // تنفيذ SP

                return true; // نجاح التحويل
            }
            catch (Exception ex)
            {
                // أي خطأ تاني
                throw new Exception("Unexpected error while getting user by id.", ex);
            }
            // أي خطأ آخر
            return false;
        }

    public static int AddNewUser(UserDto dto, string password)
        {
            int newUserId = -1;

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand("AddUser", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@FullName", dto.FullName);
            command.Parameters.AddWithValue("@Email", dto.Email);
            command.Parameters.AddWithValue("@PasswordHash", password);
            command.Parameters.AddWithValue("@PhoneNumber", dto.PhoneNumber);
            command.Parameters.AddWithValue("@RoleId", int.Parse(dto.RoleName));
            command.Parameters.AddWithValue("@IsActive", dto.IsActive);
            command.Parameters.AddWithValue("@CreatedAt", dto.CreatedAt);

            connection.Open();

            object result = command.ExecuteScalar();

            if (result != null)
                newUserId = Convert.ToInt32(result);

            return newUserId;
        }


        public static bool IsUserExist(int UserId)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.Text;
                command.CommandText = @"
                SELECT COUNT(1)
                FROM Users
                WHERE Id = @UserId 
            ";

                command.Parameters.AddWithValue("@UserId", UserId);
                //command.Parameters.AddWithValue("@NationalId", nationalId.Trim());

                connection.Open();
                int count = (int)command.ExecuteScalar();

                connection.Close();
                return count > 0; // true = already exists
            }


           
        }

























    }
}
