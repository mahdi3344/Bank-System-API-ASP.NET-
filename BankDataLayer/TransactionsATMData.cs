using Microsoft.Data.SqlClient;
using System.Data;

namespace BankSystem
{


    public class TransactionsATMDto
    {
        public TransactionsATMDto(int Id, int CardId, string TransactionType, decimal Amount, int ATMId, DateTime TransactionDate, string DescriptionATM)
        {

            this.Id = Id;
            this.CardId = CardId;
            this.TransactionType = TransactionType;
            this.Amount = Amount;
            this.ATMId = ATMId;
            this.TransactionDate = TransactionDate;
            this.DescriptionATM = DescriptionATM;



        }

        public int Id { get; set; }
        public int CardId { get; set; }
        public string TransactionType { get; set; }

        public decimal Amount { get; set; }
        public int ATMId { get; set; }
        public DateTime TransactionDate { get; set; }

        public string DescriptionATM { get; set; }



    }





    public class TransactionsATMData
    {

        static string _connectionString =
           "Server=localhost;Database=BankDB;User Id=Mahdi_Abdellatif;Password=12345;Encrypt=False;TrustServerCertificate=True;";




        public static List<TransactionsATMDto> GetAllTransactions()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SELECT * FROM [TransactionsATM]", connection);

                command.CommandType = CommandType.Text;
                var transactionsList = new List<TransactionsATMDto>();

                connection.Open();

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {

                    int? atmId = reader.IsDBNull(reader.GetOrdinal("ATMId"))
                        ? (int?)null
                        : reader.GetInt32(reader.GetOrdinal("ATMId"));

                    string description = reader.IsDBNull(reader.GetOrdinal("Description"))
                        ? ""
                        : reader.GetString(reader.GetOrdinal("Description"));

                    transactionsList.Add(new TransactionsATMDto(
                        reader.GetInt32(reader.GetOrdinal("Id")),
                        reader.GetInt32(reader.GetOrdinal("CardId")),
                        reader.GetString(reader.GetOrdinal("TransactionType")),
                        reader.GetDecimal(reader.GetOrdinal("Amount")),
                        atmId ?? 0,
                        reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
                        description
                    ));
                }

                return transactionsList;
            }
            catch (SqlException ex)
            {
                throw new Exception("Database error while getting transactionsList.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error while getting transactionsList.", ex);
            }
        }













    }
}






