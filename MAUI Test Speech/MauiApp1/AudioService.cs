using System;
using System.Diagnostics;
using System.Globalization;
using CommunityToolkit.Maui.Media;

namespace MauiApp1
{
	public class AudioService : IDisposable
	{
		public virtual event EventHandler<string> AudioInputReceived;
		public virtual event EventHandler<bool> AudioInputStatusChanged;

		public virtual bool IsListening => SpeechToText.Default.CurrentState == SpeechToTextState.Listening;

		public AudioService()
		{
			SpeechToText.Default.StateChanged += SpeechToText_StateChanged;
			SpeechToText.Default.RecognitionResultCompleted += SpeechToText_RecognitionResultCompleted;
		}

		public virtual void Dispose()
		{
			SpeechToText.Default.StateChanged -= SpeechToText_StateChanged;
			SpeechToText.Default.RecognitionResultCompleted -= SpeechToText_RecognitionResultCompleted;
		}

		protected virtual void SpeechToText_StateChanged(object sender, SpeechToTextStateChangedEventArgs e)
		{
			try
			{
				Debug.WriteLine( e.State );
				AudioInputStatusChanged?.Invoke( this, IsListening );
			}
			catch ( Exception ex )
			{
				ex.ToString();
			}
		}

		protected virtual void SpeechToText_RecognitionResultCompleted(object sender, SpeechToTextRecognitionResultCompletedEventArgs e)
		{
			try
			{
				if ( e.RecognitionResult.IsSuccessful )
					AudioInputReceived?.Invoke( this, e.RecognitionResult.Text );
				else
					e.RecognitionResult.Exception.ToString();
			}
			catch ( Exception ex )
			{
				ex.ToString();
			}
		}

		public virtual async void StartRecording()
		{
			try
			{
				//if ( await SpeechToText.Default.RequestPermissions() )
				{
					if ( IsListening )
						await SpeechToText.Default.StopListenAsync();

					await SpeechToText.Default.StartListenAsync( new SpeechToTextOptions() { Culture = CultureInfo.InstalledUICulture, ShouldReportPartialResults = false } );
				}
			}
			catch ( Exception ex )
			{
				ex.ToString();
			}
		}

		public virtual async void StopRecording()
		{
			await SpeechToText.Default.StopListenAsync();
		}
	}
}
