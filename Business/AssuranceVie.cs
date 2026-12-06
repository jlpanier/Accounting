using Repository.Entities;

namespace Business
{
    /// <summary>
    /// Gestion des comptes bancaires
    /// </summary>
    public class AssuranceVie: BalanceAccount
    {
        public static AssuranceVie New(AccountEntity item) => new AssuranceVie(item);

        /// <summary>
        /// Création d'un compte bancaire
        /// </summary>
        public static AssuranceVie Create(string label, string accountNo, int organismId,  DateTime dtStart, DateTime dtEnd)
        {
            var baseaccount = BalanceAccount.Create(label, accountNo, organismId, dtStart, dtEnd, AccountType.AssuranceVie);
            return new AssuranceVie(baseaccount.Item);
        }
        private AssuranceVie(AccountEntity item):base(item) 
        {
        }

    }
}
