using Microsoft.Data.SqlClient;
using System.Data;

namespace BankDataLayer
{

    public class CardDto
    {
        public CardDto(int Id, int AccountId, decimal Balance, string CardNumber, DateTime ExpiryDate, string CVV, bool IsActive)
        {
            this.Id = Id;
            this.AccountId = AccountId;
            this.Balance = Balance;
            this.CardNumber = CardNumber;
            this.ExpiryDate = ExpiryDate;
            this.CVV = CVV;
            this.IsAcitve = IsActive;


        }

        public int Id { get; set; }
        public int AccountId { get; set; }
        public decimal Balance { get; set; }
        public string CardNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string CVV { get; set; }
        public bool IsAcitve { get; set; }

    }


    public static class CardsData
    {
        static string _connectionString =
            "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";




        public static List<CardDto> GetAllCards()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAllFromCardsAndByAccountIdOrCardId", connection);
                var CardsList = new List<CardDto>();
                command.CommandType = CommandType.StoredProcedure;


                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CardsList.Add(new CardDto
                            (


                            reader.GetInt32(reader.GetOrdinal("Id")),
                            reader.GetInt32(reader.GetOrdinal("AccountId")),
                            reader.GetDecimal(reader.GetOrdinal("Balance")),
                            reader.GetString(reader.GetOrdinal("CardNumber")),

                            reader.GetDateTime(reader.GetOrdinal("ExpiryDate")),
                            reader.GetString(reader.GetOrdinal("CVV")),
                            reader.GetBoolean(reader.GetOrdinal("IsActive"))



                            ));
                    }
                }


                return CardsList;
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






        public static CardDto GetCardById(int cardId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAllFromCardsAndByAccountIdOrCardId", connection); // اسم SP الصحيح
                command.CommandType = CommandType.StoredProcedure;

                // إضافة الـ parameter
                command.Parameters.AddWithValue("@CardId", cardId);

                connection.Open();

                using var reader = command.ExecuteReader();
                if (reader.Read()) // لو فيه عنصر واحد فقط
                {
                    return new CardDto(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetInt32(reader.GetOrdinal("AccountId")),
                        reader.GetDecimal(reader.GetOrdinal("Balance")),
                        reader.GetString(reader.GetOrdinal("CardNumber")),
                        reader.GetDateTime(reader.GetOrdinal("ExpiryDate")),
                        reader.GetString(reader.GetOrdinal("CVV")),
                        reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    );
                }

                // لو مفيش كارت بنفس الـ Id
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting card by id.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while getting card by id.", ex);
            }
        }





        public static CardDto  GetCardByAccountId(int AccounId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAllFromCardsAndByAccountIdOrCardId", connection); // اسم SP الصحيح
                command.CommandType = CommandType.StoredProcedure;

                // إضافة الـ parameter
                command.Parameters.AddWithValue("@AccountId", AccounId);

                connection.Open();

                using var reader = command.ExecuteReader();
                if (reader.Read()) // لو فيه عنصر واحد فقط
                {
                    return new CardDto(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetInt32(reader.GetOrdinal("AccountId")),
                        reader.GetDecimal(reader.GetOrdinal("Balance")),
                        reader.GetString(reader.GetOrdinal("CardNumber")),
                        reader.GetDateTime(reader.GetOrdinal("ExpiryDate")),
                        reader.GetString(reader.GetOrdinal("CVV")),
                        reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    );
                }

                // لو مفيش كارت بنفس الـ Id
                return null;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting card by id.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while getting card by id.", ex);
            }
        }







        //sp_DeactivateUser

        public static bool DeactiveCardAccountId(int accountId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                string sql = @"
            UPDATE Cards 
            SET IsActive = 0 
            WHERE AccountId = @AccountId AND IsActive = 1"; // نحدث فقط الكروت الفعالة

                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@AccountId", accountId);

                int rowsAffected = command.ExecuteNonQuery();

                // true لو اتوقف كارت واحد أو أكثر، false لو مفيش كارت مفعل
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while deactivating the card.", ex);
            }
        }



        public static bool DeactivateCardById(int cardId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_DeactivateCard", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CardId", cardId);

                connection.Open();
                command.ExecuteNonQuery();
                return true; // لو وصل هنا → تم بنجاح
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("No card found with the specified Id"))
                    return false; // الكارت مش موجود
                throw; // أي خطأ آخر
            }
        }



        public static bool IsCardActiveByCardId(int cardId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SELECT IsActive FROM Cards WHERE Id = @CardId", connection);
                command.Parameters.AddWithValue("@CardId", cardId);

                connection.Open();
                var result = command.ExecuteScalar();

                if (result != null)
                    return Convert.ToBoolean(result);

                throw new Exception("Card not found.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking card status.", ex);
            }
        }


        public static bool IsCardActiveByAccountId(int AccountId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SELECT IsActive FROM Cards WHERE AccountId = @AccountId", connection);
                command.Parameters.AddWithValue("@AccountId", AccountId);

                connection.Open();
                var result = command.ExecuteScalar();

                if (result != null)
                    return Convert.ToBoolean(result);

                throw new Exception("Card not found.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error checking card status.", ex);
            }
        }

        public static bool DeactiveCardByAccountId(int accountId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                string sql = "UPDATE Cards SET IsActive = 0 WHERE AccountId = @AccountId AND IsActive = 1";
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@AccountId", accountId);

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0; // true لو اتوقف كارت واحد أو أكتر، false لو مفيش كارت مفعل
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while deactivating the card by account.", ex);
            }
        }

        public static bool ActiveCardByCardId(int CardId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                string sql = "UPDATE Cards SET IsActive = 1 WHERE Id = @CardId AND IsActive = 0";
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@CardId", CardId);

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0; // true لو اتوقف كارت واحد أو أكتر، false لو مفيش كارت مفعل
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while deactivating the card by account.", ex);
            }
        }

        public static bool ActiveCardByAccountId(int accountId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                string sql = "UPDATE Cards SET IsActive = 1 WHERE AccountId = @AccountId AND IsActive = 0";
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@AccountId", accountId);

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0; // true لو اتوقف كارت واحد أو أكتر، false لو مفيش كارت مفعل
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while deactivating the card by account.", ex);
            }
        }





        public static int AddNewCard(CardDto dto)
        {
            int NewCardId = -1;

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand("sp_AddNewCard", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@AccountId", dto.AccountId);
            command.Parameters.AddWithValue("@CardNumber", dto.CardNumber);
            command.Parameters.AddWithValue("@ExpiryDate", dto.ExpiryDate);
            command.Parameters.AddWithValue("@IsActive", dto.IsAcitve);
            command.Parameters.AddWithValue("@CVV", dto.CVV);


            connection.Open();

            object result = command.ExecuteScalar();

            if (result != null)
                NewCardId = Convert.ToInt32(result);

            return NewCardId;
        }





        public static bool IsExistById(int Id)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.Text;
                command.CommandText = @"
                SELECT COUNT(1)
                FROM Cards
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


        public static bool IsExistAccountId(int AccountId)
        {
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand())
            {
                command.Connection = connection;
                command.CommandType = CommandType.Text;
                command.CommandText = @"
                SELECT COUNT(1)
                FROM Cards
                WHERE AccountId = @Id
            ";

                command.Parameters.AddWithValue("@Id", AccountId);
                //command.Parameters.AddWithValue("@NationalId", nationalId.Trim());

                connection.Open();
                int count = (int)command.ExecuteScalar();

                connection.Close();
                return count > 0; // true = already exists
            }

        }















    }

}
