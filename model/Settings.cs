namespace MediaDrops.Model
{
   public class Settings
   {
      public string YtDlpPath { get; set; } = string.Empty;

      public string FFmpegPath { get; set; } = string.Empty;

      public string DownloadFolder { get; set; } = string.Empty;

      public bool UpdateYtDlpOnStartup { get; set; }

      public bool UseBrowserCookies { get; set; }

      public bool ShowConsole { get; set; }
   }
}