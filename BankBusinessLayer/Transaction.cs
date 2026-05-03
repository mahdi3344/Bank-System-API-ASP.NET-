using BankDataLayer;
using System;
using System.Collections.Generic;

namespace BankSystem
{
    public class Transaction
    {
        // Properties
        public int Id { get; set; }
        public int CardId { get; set; }
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public int ATMId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string DescriptionATM { get; set; }

        // Property to get the corresponding DTO
        public TransactionsATMDto TATMDto
        {
            get
            {
                return new TransactionsATMDto(
                    Id,
                    CardId,
                    TransactionType,
                    Amount,
                    ATMId,
                    TransactionDate,
                    DescriptionATM
                );
            }
        }

        // Constructor from DTO
        public Transaction(TransactionsATMDto dto)
        {
            Id = dto.Id;
            CardId = dto.CardId;
            TransactionType = dto.TransactionType;
            Amount = dto.Amount;
            ATMId = dto.ATMId;
            TransactionDate = dto.TransactionDate;
            DescriptionATM = dto.DescriptionATM;
        }

        // Optional: Default constructor
        public Transaction() { }






        public static List<TransactionsATMDto> GetAll()
        {
            return TransactionsATMData.GetAllTransactions();
        }





    




    }
    }

