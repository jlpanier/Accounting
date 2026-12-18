using Common;
using static Business.BaseAccount;

namespace Main.ViewModels
{
    public class AccountTypeItem : BaseViewModel
    {
        public readonly AccountType Type;

        public string Code => Type.GetCodeValue();

        public string Display => Type.GetStringValue();

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected!=value)
                {
                    _isSelected = value;
                    NotifyPropertyChanged(nameof(IsSelected));
                }
            }
        }
        private bool _isSelected;

        public AccountTypeItem(AccountType type)
        {
            Type = type;
        }
    }
}
