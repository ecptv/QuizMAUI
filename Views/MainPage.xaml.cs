using QuizMAUI.ViewModels;

namespace QuizMAUI.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;

    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
        StartAccelerometer();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        StopAccelerometer();
    }

    // ─── ACCELEROMETRU (senzor shake) ────────────────────────────

    private void StartAccelerometer()
    {
        if (Accelerometer.Default.IsSupported && !Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.ReadingChanged += OnAccelerometerChanged;
            Accelerometer.Default.Start(SensorSpeed.Game);
        }
    }

    private void StopAccelerometer()
    {
        if (Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.ReadingChanged -= OnAccelerometerChanged;
            Accelerometer.Default.Stop();
        }
    }

    private DateTime _lastShake = DateTime.MinValue;

    private void OnAccelerometerChanged(object? sender, AccelerometerChangedEventArgs e)
    {
        var v = e.Reading.Acceleration;
        double magnitude = Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);

        // Shake detectat daca magnitude > 2.5g (calibrat pentru scuturare)
        if (magnitude > 2.5 && (DateTime.Now - _lastShake).TotalSeconds > 2)
        {
            _lastShake = DateTime.Now;
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                bool start = await DisplayAlert(
                    "📳 Scuturare detectată!",
                    "Pornești un quiz cu întrebări aleatoare?",
                    "Da!", "Nu");

                if (start)
                {
                    _vm.SelectedCategory = "Toate";
                    await _vm.StartQuizCommand.ExecuteAsync(null);
                }
            });
        }
    }
}
