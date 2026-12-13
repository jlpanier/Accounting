using SQLite;
using System.ComponentModel;


namespace Repository.Entities
{
    [Table("DECLARATIONS")]
    public partial class DeclarationEntity : BaseEntity, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler? PropertyChanged;
        private void NotifyPropertyChanged(String propertyName)
        {
            IsDirty = true;
            PropertyChangedEventHandler? handler = PropertyChanged;
            if (null != handler)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        [Ignore]
        public bool IsDirty { get; set; }

        #endregion

        [PrimaryKey, AutoIncrement]
        [Column("Id")]
        public int Id
        {
            get { return _Id; }
            set
            {
                if (_Id != value)
                {
                    _Id = value;
                    NotifyPropertyChanged(nameof(Id));
                }
            }
        }
        private int _Id;

        [Column("Year")]
        public int Year
        {
            get { return _year; }
            set
            {
                if (_year != value)
                {
                    _year = value;
                    NotifyPropertyChanged(nameof(Year));
                }
            }
        }
        private int _year;

        [Column("Declaration")]
        public string Declaration
        {
            get { return _declaration; }
            set
            {
                if (_declaration != value)
                {
                    _declaration = value;
                    NotifyPropertyChanged(nameof(Declaration));
                }
            }
        }
        private string _declaration = "";

        [Indexed]
        [Column("Reference")]
        public string Reference
        {
            get { return _reference; }
            set
            {
                if (_reference != value)
                {
                    _reference = value;
                    NotifyPropertyChanged(nameof(Reference));
                }
            }
        }
        private string _reference = "";

        [Column("Note")]
        public string Note
        {
            get { return _note; }
            set
            {
                if (_note != value)
                {
                    _note = value;
                    NotifyPropertyChanged(nameof(Note));
                }
            }
        }
        private string _note = "";

        [Column("Country")]
        public string CodeCountry
        {
            get { return _codeCountry; }
            set
            {
                if (_codeCountry  != value)
                {
                    _codeCountry = value;
                    NotifyPropertyChanged(nameof(CodeCountry));
                }
            }
        }
        private string _codeCountry = "";

        [Column("OrganismId")]
        public int OrganismId
        {
            get { return _organismId; }
            set
            {
                if (_organismId != value)
                {
                    _organismId = value;
                    NotifyPropertyChanged(nameof(OrganismId));
                }
            }
        }
        private int _organismId;

        [Column("BankAccountId")]
        public int BankAccountId
        {
            get { return _bankAccountId; }
            set
            {
                if (_bankAccountId != value)
                {
                    _bankAccountId = value;
                    NotifyPropertyChanged(nameof(BankAccountId));
                }
            }
        }
        private int _bankAccountId;

        [Column("Amount")]
        public double Amount
        {
            get { return _amount; }
            set
            {
                if (_amount != value)
                {
                    _amount = value;
                    NotifyPropertyChanged(nameof(Amount));
                }
            }
        }
        private double _amount;

        [Column("DateMaj")]
        public DateTime DateMaj
        {
            get { return _datemaj; }
            set
            {
                if (_datemaj != value)
                {
                    _datemaj = value;
                    NotifyPropertyChanged(nameof(DateMaj));
                }
            }
        }
        private DateTime _datemaj;
    }
}
