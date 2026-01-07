using System.Windows;
using Esri.ArcGISRuntime;

namespace text1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ArcGISRuntimeEnvironment.ApiKey = "AAPTxy8BH1VEsoebNVZXo8HurLcg2IadxBa9T9b-qxmgk2CV-pUuBvFcCBqDrSX4uZFcJyLn21Ve3-JfV3xnqxhcAx0vvzbDYGFMXWJ8i3GWKLoc-JHMivYwz_cDKUcj7PB6WXdWXebLMi8PgD1W-n8hAP28qNigqssFgn9oGoaPZanernO_OGj2hn1822kKpqT1NYSaeJgq_HCsgoeK3RCeITiUVe2dIJnsvjZAmtqPgRM.AT1_A7N5EeTD";
        }
    }
}