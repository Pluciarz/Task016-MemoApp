using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using MemoApp.Data;
using MemoApp.Models;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System.Linq;
using System.Threading;
using Microsoft.Maui.Controls;

namespace MemoApp.ViewModels
{
    public partial class MemoryViewModel : ObservableObject
    {

        public ObservableCollection<MemoApp.Models.CardModel> Cards { get; } = new();

        [ObservableProperty]
        private GameLevel? _level;

        [ObservableProperty]
        private TimeSpan _elapsed;

        [ObservableProperty]
        private int _attempts;

        public string ElapsedText => $"Czas gry: {Elapsed:mm\\:ss}";
        public string AttemptsText => $"Liczba prób: {Attempts}";

        partial void OnElapsedChanged(TimeSpan value)
        {
            OnPropertyChanged(nameof(ElapsedText));
        }

        partial void OnAttemptsChanged(int value)
        {
            OnPropertyChanged(nameof(AttemptsText));
        }

        private DateTime _startTime;
        private PeriodicTimer _timer;
        private Task _timerTask;
        private bool _finished;

        private readonly List<CardModel> _currentlySelected = new();

        partial void OnLevelChanged(GameLevel? value)
        {
            if (value.HasValue && Cards.Count == 0)
            {
                InitializeCards(value.Value);
            }
        }

        private void InitializeCards(GameLevel level)
        {
            _finished = true;
            try { _timer?.Dispose(); } catch { }
            _currentlySelected.Clear();
            Cards.Clear();
            int pairs = level switch
            {
                GameLevel.Łatwy => 4,
                GameLevel.Średni => 6,
                _ => 8
            };
            int poolSize = 8;
            var pool = Enumerable.Range(1, poolSize).ToList();
            var rnd = new Random();
            var selectedPairIds = pool.OrderBy(_ => rnd.Next()).Take(pairs).ToList();

            var duplicated = selectedPairIds.Concat(selectedPairIds).OrderBy(_ => rnd.Next()).ToList();

            for (int i = 0; i < duplicated.Count; i++)
            {
                var pid = duplicated[i];
                var cm = new CardModel(i, pid, pid.ToString());
                cm.FrontImage = $"card_{pid}.png";
                cm.BackImage = "mlp_logo.png";
                Cards.Add(cm);
            }

            Attempts = 0;
            Elapsed = TimeSpan.Zero;
            _finished = false;

            _startTime = DateTime.Now;
            _timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
            _timerTask = TimerLoop();
        }

        private async Task TimerLoop()
        {
            while (!_finished)
            {
                await _timer.WaitForNextTickAsync();
                if (!_finished)
                {
                    Elapsed = DateTime.Now - _startTime;
                }
            }
        }

        [RelayCommand(CanExecute = nameof(CanSelect), AllowConcurrentExecutions = true)]
        private async Task SelectCardAsync(MemoApp.Models.CardModel card)
        {
            if (card == null || card.Matched || card.Selected || !CanSelect())
                return;

            card.Selected = true;
            _currentlySelected.Add(card);

            if (_currentlySelected.Count == 2)
            {
                Attempts++;
                var first = _currentlySelected[0];
                var second = _currentlySelected[1];

                if (first.Value == second.Value)
                {
                    first.Matched = true;
                    second.Matched = true;
                    _currentlySelected.Clear();
                    CheckFinished();
                }
                else
                {
                    await Task.Delay(1000);
                    first.Selected = false;
                    second.Selected = false;
                    _currentlySelected.Clear();
                }
            }
        }

        private bool CanSelect() => _currentlySelected.Count < 2;

        private void CheckFinished()
        {
            if (Cards.All(c => c.Matched))
            {
                _finished = true;
                try { _timer?.Dispose(); } catch { }

                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    var message = $"Ukończyłeś grę w {Elapsed:mm\\:ss} przy {Attempts} próbach.";
                    var restart = await Application.Current.MainPage.DisplayAlert("Koniec gry!", message, "Zacznij od początku", "Wróć do menu");
                    if (restart)
                    {
                        if (Level.HasValue)
                        {
                            InitializeCards(Level.Value);
                        }
                    }
                    else
                    {
                        await Shell.Current.GoToAsync("..");
                    }
                });
            }
        }

        [RelayCommand]
        private void RestartGame()
        {
            if (Level.HasValue)
            {
                InitializeCards(Level.Value);
            }
        }


    }
}
