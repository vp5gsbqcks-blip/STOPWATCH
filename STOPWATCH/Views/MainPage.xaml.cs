using STOPWATCH.ViewModels;

namespace STOPWATCH;
    public partial class MainPage : ContentPage
{
    private StopwatchViewModel vm;
    public MainPage()
    {
        InitializeComponent();
        vm = BindingContext as StopwatchViewModel;
    }
    private void OnStartClicked(object sender, EventArgs e)
    {
        vm.Start();
    }
    private void OnStopClicked(object sender, EventArgs e)
    {
        vm.Stop();
    }
    private void OnResetClicked(object sender, EventArgs e)
    {
        vm.Reset();
    }


}
