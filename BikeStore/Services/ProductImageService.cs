using System;
using System.Collections.Generic;

namespace BikeStore.Web.Services
{
   

    public class ProductImageService : IProductImageService
    {
        private readonly string _basePath = "/Content/images/bikes/";

        private static readonly List<KeyValuePair<string, string>> Map = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("Electra Cruiser", "Electra_Cruiser.jpeg"),
            new KeyValuePair<string, string>("Electra Townie", "Electra_Cruiser 1.jpeg"),
            new KeyValuePair<string, string>("Haro mountain", "Haro_mountain_bike.jpeg"),
            new KeyValuePair<string, string>("Haro", "Haro_Bikes1.jpeg"),
            new KeyValuePair<string, string>("Heller", "Heller_bike1.jpeg"),
            new KeyValuePair<string, string>("Heller", "Heller_bike2.jpeg"),
            new KeyValuePair<string, string>("Pure Cycles", "Pure_Cycles1.jpeg"),
            new KeyValuePair<string, string>("Pure Cycles", "Pure_Cycles2.jpeg"),
            new KeyValuePair<string, string>("Ritchey", "Ritchey_bike2.jpeg"),
            new KeyValuePair<string, string>("Riychey", "Riychey_bike1.jpeg"),
            new KeyValuePair<string, string>("Strider balance", "Strider_balance_bike1.jpeg"),
            new KeyValuePair<string, string>("Strider sport", "Strider_sport_bike.jpeg"),
            new KeyValuePair<string, string>("Sun Bicycles retro", "Sun_bicycles_retro.jpeg"),
            new KeyValuePair<string, string>("Sun Bicycles", "Sun_Bicycles1.jpeg"),
            new KeyValuePair<string, string>("Surly Preamble", "Surly_preamble_bike.jpeg"),
            new KeyValuePair<string, string>("Surly", "Surly_bike.jpeg"),
            new KeyValuePair<string, string>("Trek Marlin", "Trek_Marlin_bike.jpeg"),
            new KeyValuePair<string, string>("Trek X-Caliber", "Trek_Xcaliber_bike.jpeg")
        };

        public string ResolveImage(string productName, string brandName)
        {
            string combined = (brandName + " " + productName).Trim();

            foreach (var kv in Map)
            {
                if (combined.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    productName.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return _basePath + kv.Value;
                }
            }

            // Default fallback image
            return _basePath + "Haro_mountain_bike.jpeg";
        }
    }
}
