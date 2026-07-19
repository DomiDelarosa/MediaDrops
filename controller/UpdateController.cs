using MediaDrops.Services;

namespace MediaDrops.Controllers
{
   public class UpdateController
   {
      private readonly YtDlpService _ytDlpService;

      public UpdateController(YtDlpService ytDlpService)
      {
         _ytDlpService = ytDlpService;
      }

      public async Task<bool> UpdateAsync()
      {
         var result = await _ytDlpService.UpdateAsync();

         return result.ExitCode == 0;
      }
   }
}