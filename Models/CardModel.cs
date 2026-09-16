using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace MemoApp.Models
{
    public class CardModel : ObservableObject
    {
        public CardModel(int id, int pairId, string value)
        {
            Id = id;
            PairId = pairId;
            _value = value;
        }

        public int Id { get; }
        public int PairId { get; }

        private bool _selected;
        public bool Selected
        {
            get => _selected;
            set
            {
                SetProperty(ref _selected, value);
                OnPropertyChanged(nameof(DisplaySource));
            }
        }

        private bool _matched;
        public bool Matched
        {
            get => _matched;
            set
            {
                SetProperty(ref _matched, value);
                OnPropertyChanged(nameof(DisplaySource));
                OnPropertyChanged(nameof(Enabled));
            }
        }

        private string _value;
        public string Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        public string DisplaySource => (Selected || Matched) ? FrontImage : BackImage;

        private string _frontImage;
        public string FrontImage
        {
            get => _frontImage;
            set => SetProperty(ref _frontImage, value);
        }

        private string _backImage = "mlp_logo.svg";
        public string BackImage
        {
            get => _backImage;
            set => SetProperty(ref _backImage, value);
        }
        public bool Enabled => !Matched;
    }
}
