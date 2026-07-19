using MediaDrops.Model;
using MediaDrops.Services;

namespace MediaDrops.Controllers
{
   public class SettingsController
   {
      private readonly SettingsService _settingsService;

      public SettingsController(SettingsService settingsService)
      {
         _settingsService = settingsService;
      }

      public Settings Load()
      {
         return _settingsService.Load();
      }

      public void Save(Settings settings)
      {
         _settingsService.Save(settings);
      }
   }
}