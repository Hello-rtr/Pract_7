using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace parct7_ver2
{
    public class Pacient : INotifyPropertyChanged
    {
        private string _name = "";
        private string _midname = "";
        private string _lastName = "";
        private string _birthday = "";
        private string _lastAppoitment = "";
        private string _doctor = "";
        private string _diagnos = "";
        private string _recomendation = "";


        public int PacientId
        {
            get;
            set;
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Midname
        {
            get => _midname;
            set
            {
                if (_midname != value)
                {
                    _midname = value;
                    OnPropertyChanged();
                }
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Birthday
        {
            get => _birthday;
            set
            {
                if (_birthday != value)
                {
                    _birthday = value;
                    OnPropertyChanged();
                }
            }
        }

        public string LastAppoitment
        {
            get => _lastAppoitment;
            set
            {
                if (_lastAppoitment != value)
                {
                    _lastAppoitment = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Doctor
        {
            get => _doctor;
            set
            {
                if (_doctor != value)
                {
                    _doctor = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Diagnos
        {
            get => _diagnos;
            set
            {
                if (_diagnos != value)
                {
                    _diagnos = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Recomendation
        {
            get => _recomendation;
            set
            {
                if (_recomendation != value)
                {
                    _recomendation = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

    }
}
