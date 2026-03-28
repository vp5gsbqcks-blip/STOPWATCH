using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace STOPWATCH.ViewModels
{
    public class StopwatchViewModel : INotifyPropertyChanged
    {
        private IDispatcherTimer _timer;

        private double _elapsedSeconds;
        public double ElapsedSeconds
        {
            get => _elapsedSeconds;
            set
            {
                _elapsedSeconds = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FormattedTime));
            }
        }
        public string FormattedTime
        {
            get
            {
                int minutes = (int)(ElapsedSeconds / 60);
                double seconds = ElapsedSeconds % 60;

                return $"{minutes:D2}:{seconds:00.0}";
            }
        }
        private bool _isRunning;
        public bool IsRunning
        {
            get => _isRunning;
            set
            {
                _isRunning = value;
                OnPropertyChanged();
            }
        }

        public StopwatchViewModel()
        {
            _timer = Application.Current.Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(100); // 0.1 сек
            _timer.Tick += OnTimerTick;
        }
        private void OnTimerTick(object sender, EventArgs e)
        {
            ElapsedSeconds += 0.1;
        }
        public void Start()
        {
            if (!IsRunning)
            {
                _timer.Start();
                IsRunning = true;
            }
        }
        public void Stop()
        {
            if (IsRunning)
            {
                _timer.Stop();
                IsRunning = false;
            }
        }
        public void Reset()
        {
            _timer.Stop();
            IsRunning = false;
            ElapsedSeconds = 0;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

}
