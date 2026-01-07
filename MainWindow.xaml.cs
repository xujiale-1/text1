using Esri.ArcGISRuntime.Geometry;
using Esri.ArcGISRuntime.Mapping;
using Esri.ArcGISRuntime.Symbology;
using Esri.ArcGISRuntime.UI;
using Esri.ArcGISRuntime.UI.Controls;
using System.Windows;

namespace text1 
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeMap();
        }

        private async void InitializeMap()
        {
            try
            {
              
                var myMap = new Map(new Uri("https://www.geosceneonline.cn/geoscene/sharing/rest/content/items/fa4c3eaf6ddd42b29dda661b19fcf504"));

                
                var nanjingEnvelope = new Envelope(118.5, 31.8, 119, 32.2, SpatialReferences.Wgs84);
                myMap.InitialViewpoint = new Viewpoint(nanjingEnvelope);

                await myMap.LoadAsync();
                MyMapView.Map = myMap;

               
            }
            catch (Exception ex)
            {
                MessageBox.Show($"地图加载失败：{ex.Message}", "错误");
            }
        }
    }
}