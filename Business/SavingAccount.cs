using Repository.Entities;

namespace Business
{
    /// <summary>
    /// Gestion des comptes bancaires
    /// </summary>
    public class SavingAccount: BalanceAccount
    {
        /// <summary>
        /// Création d'un compte bancaire
        /// </summary>
        public static SavingAccount Create(string label, string accountNo, int organismId, DateTime dtStart, DateTime dtEnd)
        {
            var baseaccount = BalanceAccount.Create(label, accountNo, organismId, dtStart, dtEnd, AccountType.Saving);
            return new SavingAccount(baseaccount.Item);
        }

        private SavingAccount(AccountEntity item):base(item) 
        {
        }

        public static SavingAccount New(AccountEntity item) => new SavingAccount(item);
    }
}
