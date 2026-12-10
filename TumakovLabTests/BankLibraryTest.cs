
#define DEBUG_ACCOUNT
using BankLibrary;
namespace TumakovLabTests
{ 
    public class BankLibraryTest
    {
        [Fact]
        public void PutMoney_ValidAmount_IncreasesBalanceAndAddsTransaction()
        {
            // Arrange
            var accountFabric = new AccountFabric();
            var account = accountFabric.CreateBankAccount(AccountType.Текущий, 1000m, "Иван Иванов");

            // Act
            account.PutMoney(500m);

            // Assert
            Assert.Equal(1500m, account.Balance);
            Assert.Equal(500m, account[0].TransactionAmount);
        }

        [Fact]
        public void TakeMoney_SufficientFunds_DecreasesBalanceAndAddsNegativeTransaction()
        {
            // Arrange
            var accountFabric = new AccountFabric();
            var account = accountFabric.CreateBankAccount(AccountType.Сберегательный, 1000m, "Анна Смирнова");

            // Act
            account.TakeMoney(400m);

            // Assert
            Assert.Equal(600m, account.Balance);
            Assert.Equal(-400m, account[0].TransactionAmount);
        }

        [Fact]
        public void TakeMoney_InsufficientFunds_DoesNotChangeBalance()
        {
            // Arrange
            var accountFabric = new AccountFabric();
            var account = accountFabric.CreateBankAccount(AccountType.Текущий, 300m, "Петр Петров");

            // Act
            account.TakeMoney(500m);

            // Assert
            Assert.Equal(300m, account.Balance);
            Assert.Throws<IndexOutOfRangeException>(() => account[0]); // Транзакция не добавилась
        }

        [Fact]
        public void TransferMoney_ValidAmount_UpdatesBothAccounts()
        {
            // Arrange
            var accountFabric = new AccountFabric();
            var source = accountFabric.CreateBankAccount(AccountType.Текущий, 2000m, "Отправитель");
            var target = accountFabric.CreateBankAccount(AccountType.Сберегательный, 500m, "Получатель");

            // Act
            source.TransferMoney(target, 700m);

            // Assert
            Assert.Equal(1300m, source.Balance);
            Assert.Equal(1200m, target.Balance);
        }

        [Fact]
        public void Indexer_OutOfRange_ThrowsIndexOutOfRangeException()
        {
            // Arrange
            var accountFabric = new AccountFabric();
            var account = accountFabric.CreateBankAccount(AccountType.Текущий, 100m, "Тестовый клиент");
            account.PutMoney(100m);

            // Act & Assert
            Assert.Throws<IndexOutOfRangeException>(() => account[-1]);
            Assert.Throws<IndexOutOfRangeException>(() => account[1]);
        }

        [Fact]
        public void EqualityOperators_DifferentAccounts_ReturnFalse()
        {
            // Arrange
            var accountFabric = new AccountFabric();
            var acc1 = accountFabric.CreateBankAccount(AccountType.Текущий, 1000m, "Иван");
            var acc2 = accountFabric.CreateBankAccount(AccountType.Текущий, 1000m, "Иван");

            // Act & Assert (номера счетов разные, поэтому объекты не равны)
            Assert.False(acc1 == acc2);
            Assert.True(acc1 != acc2);
            Assert.False(acc1.Equals(acc2));
        }

        [Fact]
        public void DumpToScreen_WhenDebugDefined_OutputsFullAccountDetails()
        {
            // Arrange
            var originalOut = Console.Out;
            using var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            var accountFabric = new AccountFabric();
            var account = accountFabric.CreateBankAccount(AccountType.Текущий, 2500m, "Алексей Соколов");
            account.PutMoney(500m); // Баланс станет 3000, операций в истории: 1

            try
            {
                // Act
                account.DumpToScreen();

                // Assert
                string output = stringWriter.ToString();

                Assert.Contains("Информация о счёте:", output);
                Assert.Contains($"Account Number: {account.AccNumber}", output);
                Assert.Contains("Balance: 3000 руб.", output);
                Assert.Contains("Account Owner: Алексей Соколов", output);
                Assert.Contains("Количество операций в истории: 1", output);
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }
    }
}
