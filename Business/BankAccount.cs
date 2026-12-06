using Repository.Entities;

namespace Business
{
    /// <summary>
    /// Gestion des comptes bancaires
    /// </summary>
    public class BankAccount: BalanceAccount
    {
        public static BankAccount New(AccountEntity item) => new BankAccount(item);

        /// <summary>
        /// Création d'un compte bancaire
        /// </summary>
        public static BankAccount Create(string label, string accountNo, int organismId, DateTime dtStart, DateTime dtEnd)
        {
            var baseaccount = BalanceAccount.Create(label, accountNo, organismId, dtStart, dtEnd, AccountType.Cheque);
            return new BankAccount(baseaccount.Item);
        }

        private BankAccount(AccountEntity item):base(item) 
        {
        }

    }
}
