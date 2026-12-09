using DoctorPraca.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.VMclass
{
    public class RateTypeScheduleViewModel : INotifyPropertyChanged
    {
        public RateType RateType { get; set; } = null!;

        private string _monday = "";
        public string Monday
        {
            get => _monday;
            set => SetProperty(ref _monday, value);
        }

        private string _tuesday = "";
        public string Tuesday
        {
            get => _tuesday;
            set => SetProperty(ref _tuesday, value);
        }

        private string _wednesday = "";
        public string Wednesday
        {
            get => _wednesday;
            set => SetProperty(ref _wednesday, value);
        }

        private string _thursday = "";
        public string Thursday
        {
            get => _thursday;
            set => SetProperty(ref _thursday, value);
        }

        private string _friday = "";
        public string Friday
        {
            get => _friday;
            set => SetProperty(ref _friday, value);
        }

        private string _saturday = "";
        public string Saturday
        {
            get => _saturday;
            set => SetProperty(ref _saturday, value);
        }

        private string _sunday = "";
        public string Sunday
        {
            get => _sunday;
            set => SetProperty(ref _sunday, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        private void SetProperty<T>(
            ref T field,
            T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;
            OnPropertyChanged(propertyName);
        }
    }
}
