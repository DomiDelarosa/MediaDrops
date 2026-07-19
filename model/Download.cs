namespace MediaDrops.Model
{
   public class Download
   {
      public string URL { get; set; } = string.Empty;

      public string OutPutPath { get; set; } = string.Empty;

      public MediaFormat Format { get; set; }

      public string Quality { get; set; } = "Best";

      public bool DownloadAudio { get; set; }

      public bool DownloadVideo { get; set; }

      public bool EmbedThumbnail { get; set; }

      public bool AddMetaData { get; set; }

      public bool OverwriteFile { get; set; }
   }
}