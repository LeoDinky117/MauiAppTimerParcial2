namespace MauiAppTimerParcial2;

public partial class MainPage : ContentPage
{

	private System.Timers.Timer? _timer;
	private TimeSpan? _alarmTime;

	public MainPage()
	{
		InitializeComponent();
		StartOclock();
	}

    private void btnSetAlarm_Clicked(object sender, EventArgs e)
	{
		_alarmTime = AlarmTimePicker.Time;
		AlarmStatusLabel.Text = $"Alarma configurada para las {_alarmTime.Value.Hours:D2}:{_alarmTime.Value.Minutes:D2}";

	}
	private async void ShowAlarmAlert()
	{
		await DisplayAlert("Alarma", "¡Es hora de despertar!", "OK");
		AlarmStatusLabel.Text = "Alarma activada";
	}
	private async void StartOclock()
	{
		_timer = new System.Timers.Timer(1000);
		_timer.Elapsed += (s, e) =>
		{
			MainThread.BeginInvokeOnMainThread(async () =>
			{
				TimeLabel.Text=DateTime.Now.ToString("hh:mm:ss");

				//Comprobar si la alarma esta configurada y si coincide con la hora actual
				if(_alarmTime.HasValue && DateTime.Now.Hour == _alarmTime.Value.Hours && DateTime.Now.Minute == _alarmTime.Value.Minutes)
				{
					_alarmTime = null; //Reinicia la alarma
					_timer.Stop();
					ShowAlarmAlert();
				}
			});
		};
		_timer.Start();
	}
	
}
