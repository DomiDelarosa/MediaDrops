namespace MediaDrops.Model
{
   public class DownloadResult
   {
      public bool Success { get; set; }

      public string Message { get; set; } = string.Empty;

      public string OutputFile { get; set; } = string.Empty;

      public TimeSpan ElapsedTime { get; set; }
   }
}