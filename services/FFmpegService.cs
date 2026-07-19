using MediaDrops.Model;

namespace MediaDrops.Services
{
   public class FFmpegService
   {
      private readonly ProcessService _processService;
      private readonly Settings _settings;

      public FFmpegService(ProcessService processService, Settings settings)
      {
         _processService = processService;
         _settings = settings;
      }

      public async Task<(int ExitCode, string Output, string Error)> ExecuteAsync(string arguments)
      {
         return await _processService.ExecuteAsync(
             _settings.FFmpegPath,
             arguments);
      }
   }
}