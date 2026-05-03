using Microsoft.Data.SqlClient;
using System.Data;


namespace BankDataLayer
{

    public class TransferDTO
    {
        public TransferDTO(int UserId, string FullName, decimal TotalTransfer, decimal TotalDeposit, decimal TotalWithdraw)
        {

            this.UserId = UserId;
            this.FullName = FullName;
            this.TotalTransfer = TotalTransfer;
            this.TotalDeposit = TotalDeposit;
            this.TotalWithdraw = TotalWithdraw;

        }

        public int UserId { get; set; }
        public string FullName { get; set; }
        public decimal TotalTransfer { get; set; }
        public decimal TotalDeposit { get; set; }
        public decimal TotalWithdraw { get; set; }


    }

    // this is for transfer details for each user and all users in the system

    public class TransferDetailsDTO
    {
        public TransferDetailsDTO(int Id, int fromAccoutId, int toAccountId, decimal Amount, string TransactionType, string Status, DateTime CreatedAt)
        {

            this.Id = Id;
            this.FromAccountId = fromAccoutId;
            this.ToAccountId = toAccountId;
            this.Amount = Amount;
            this.TransactionType = TransactionType;
            this.Status = Status;
            this.CreatedAt = CreatedAt;

        }

        public int Id { get; set; }
        public int FromAccountId { get; set; }

        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

    } 
    public static class TransferData
    {
        static string _connectionString =
            "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";



        public static bool transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_Transfer", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromAccountId", fromAccountId);
                command.Parameters.AddWithValue("@ToAccountId", toAccountId);
                command.Parameters.AddWithValue("@Amount", amount);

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





        public static bool Deposit(int To, decimal amount)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("[sp_Deposit]", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ToAccountId", To);
                //command.Parameters.AddWithValue("@ToAccountId", toAccountId);
                command.Parameters.AddWithValue("@Amount", amount);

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





        public static bool Withdraw(int from , decimal amount)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_Withdraw", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromAccountId", from);
                //command.Parameters.AddWithValue("@ToAccountId", toAccountId);
                command.Parameters.AddWithValue("@Amount", amount);

                connection.Open();
                command.ExecuteNonQuery(); // تنفيذ SP

                return true; // نجاح التحويل
            }
            catch (Exception ex)
            {
                // أي خطأ تاني
                throw new Exception("Unexpected error while getting withdraw .", ex);
            }
            // أي خطأ آخر
            return false;

        }





        public static List<TransferDTO> GetSummaryTransfer()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UserTransactionSummary", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = DBNull.Value;

                List<TransferDTO> transferedList = new();

                connection.Open();
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    decimal totalTransferred = reader.IsDBNull(reader.GetOrdinal("TotalTransferred"))
                        ? 0
                        : reader.GetDecimal(reader.GetOrdinal("TotalTransferred"));

                    decimal totalDeposited = reader.IsDBNull(reader.GetOrdinal("TotalDeposited"))
                        ? 0
                        : reader.GetDecimal(reader.GetOrdinal("TotalDeposited"));

                    decimal totalWithdrawn = reader.IsDBNull(reader.GetOrdinal("TotalWithdrawn"))
                        ? 0
                        : reader.GetDecimal(reader.GetOrdinal("TotalWithdrawn"));

                    transferedList.Add(new TransferDTO(
                        reader.GetInt32(reader.GetOrdinal("UserId")),
                        reader.GetString(reader.GetOrdinal("FullName")),
                        totalTransferred,
                        totalDeposited,
                        totalWithdrawn
                    ));
                }

                return transferedList;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting Transfer summary data", ex);
            }
        }





        public static TransferDTO? GetSummaryTransferForUser(int UserId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UserTransactionSummary", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = UserId;

                connection.Open();
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    decimal totalTransferred = reader.IsDBNull(reader.GetOrdinal("TotalTransferred"))
                        ? 0
                        : reader.GetDecimal(reader.GetOrdinal("TotalTransferred"));

                    decimal totalDeposited = reader.IsDBNull(reader.GetOrdinal("TotalDeposited"))
                        ? 0
                        : reader.GetDecimal(reader.GetOrdinal("TotalDeposited"));

                    decimal totalWithdrawn = reader.IsDBNull(reader.GetOrdinal("TotalWithdrawn"))
                        ? 0
                        : reader.GetDecimal(reader.GetOrdinal("TotalWithdrawn"));

                    return new TransferDTO(
                        reader.GetInt32(reader.GetOrdinal("UserId")),
                        reader.GetString(reader.GetOrdinal("FullName")),
                        totalTransferred,
                        totalDeposited,
                        totalWithdrawn
                    );
                }

                return null; 
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting Transfer summary data", ex);
            }
        }






        public static List<TransferDetailsDTO> GetTransferDetails()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_AccountTransactionDetails", connection);

                command.CommandType = CommandType.StoredProcedure;

                List<TransferDetailsDTO> transferedList = new();

                connection.Open();
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int FromAccountId = reader.IsDBNull(reader.GetOrdinal("FromAccountId"))
                        ? 0
                        : reader.GetInt32(reader.GetOrdinal("FromAccountId"));

                    int ToAccountId = reader.IsDBNull(reader.GetOrdinal("ToAccountId"))
                        ? 0
                        : reader.GetInt32(reader.GetOrdinal("ToAccountId"));

                    transferedList.Add(new TransferDetailsDTO(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                         FromAccountId,
                        ToAccountId,
                        reader.GetDecimal(reader.GetOrdinal("Amount")),
                        reader.GetString(reader.GetOrdinal("TransactionType")),
                        reader.GetString(reader.GetOrdinal("Status")),
                        reader.GetDateTime(reader.GetOrdinal("CreatedAt"))



                    ));
                }

                return transferedList;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting Transfer summary data", ex);
            }
        }




        public static List<TransferDetailsDTO> GetTransferDetailsForUser(int AccountId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_AccountTransactionDetails", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@AccountId", SqlDbType.Int).Value = AccountId;

                List<TransferDetailsDTO> transferedList = new();

                connection.Open();
                using var reader = command.ExecuteReader();



                while (reader.Read())
                {
                    int FromAccountId = reader.IsDBNull(reader.GetOrdinal("FromAccountId"))
                        ? 0
                        : reader.GetInt32(reader.GetOrdinal("FromAccountId"));

                    int ToAccountId = reader.IsDBNull(reader.GetOrdinal("ToAccountId"))
                        ? 0
                        : reader.GetInt32(reader.GetOrdinal("ToAccountId"));

                    transferedList.Add(new TransferDetailsDTO(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                         FromAccountId,
                        ToAccountId,
                        reader.GetDecimal(reader.GetOrdinal("Amount")),
                        reader.GetString(reader.GetOrdinal("TransactionType")),
                        reader.GetString(reader.GetOrdinal("Status")),
                        reader.GetDateTime(reader.GetOrdinal("CreatedAt"))



                    ));
                }


                return transferedList;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting Transfer summary data", ex);
            }
        }




    }
}
