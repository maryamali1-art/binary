using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace json
{
    internal class Transaction
    {
        public string TransactionId { get; set; }
        public DateTime Date { get; set; }
        public float Amount { get; set; }
        public string Type { get; set; }

        public Transaction(string transactionId, DateTime date, float amount, string type)
        {
            TransactionId = transactionId;
            Date = date;
            Amount = amount;
            Type = type;
        }
        public Transaction Create(string transactionId, DateTime date, float amount, string type)
        {
            return new Transaction(transactionId, date, amount, type);
        }

    }
}


