namespace BankLibrary
{
    public class BankTransaction
    {
        private readonly DateTime transactionDate;
        private readonly decimal transactionAmount;

        public DateTime TransactionDate
        {
            get { return transactionDate; }
        }

        public decimal TransactionAmount
        {
            get { return transactionAmount; }
        }

        public BankTransaction(decimal amount)
        {
            transactionDate = DateTime.Now;
            transactionAmount = amount;
        }

        public override string ToString()
        {
            return $"Дата транзакции: {transactionDate}, Сумма транзакции: {transactionAmount}";
        }
    }
}
