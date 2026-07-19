namespace MediaDrops.Model
{
   public class DownloadHistory
   {
      public DateTime DownloadDate { get; set; }

      public string Url { get; set; } = string.Empty;

      public string OutputFile { get; set; } = string.Empty;

      public bool Success { get; set; }
   }
}