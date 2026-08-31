namespace MauiApp1
{
	public partial class MainPage : ContentPage
	{
		int count = 0;

		AudioService mAudioService;

		public MainPage()
		{
			InitializeComponent();
		}

		private void OnCounterClicked(object? sender, EventArgs e)
		{
			if ( mAudioService == null)
				mAudioService = new AudioService();

			mAudioService.StartRecording();
		}
	}
}
