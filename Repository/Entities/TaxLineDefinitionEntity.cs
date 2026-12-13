using SQLite;
using System.ComponentModel;


namespace Repository.Entities
{
    [Table("TAXDEFINITIONS")]
    public partial class TaxLineDefinitionEntity : BaseEntity, INotifyPropertyChanged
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

        [Column("Description")]
        public string Description
        {
            get { return _description; }
            set
            {
                if (_description != value)
                {
                    _description = value;
                    NotifyPropertyChanged(nameof(Description));
                }
            }
        }
        private string _description = "";

        [Column("Support")]
        public string Support
        {
            get { return _support; }
            set
            {
                if (_support != value)
                {
                    _support = value;
                    NotifyPropertyChanged(nameof(Support));
                }
            }
        }
        private string _support = "";

        [Column("LineType")]
        public int LineType
        {
            get { return _lineType; }
            set
            {
                if (_lineType != value)
                {
                    _lineType = value;
                    NotifyPropertyChanged(nameof(LineType));
                }
            }
        }
        private int _lineType = -1;

        [Column("ReadOnly")]
        public bool ReadOnly
        {
            get { return _readOnly; }
            set
            {
                if (_readOnly != value)
                {
                    _readOnly = value;
                    NotifyPropertyChanged(nameof(ReadOnly));
                }
            }
        }
        private bool _readOnly = true;

        [Column("LineOrder")]
        public int Order
        {
            get { return _order; }
            set
            {
                if (_order != value)
                {
                    _order = value;
                    NotifyPropertyChanged(nameof(Order));
                }
            }
        }
        private int _order;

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
