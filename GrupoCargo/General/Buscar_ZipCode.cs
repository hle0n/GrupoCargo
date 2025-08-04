using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace GrupoCargo.General
{
    public class Buscar_ZipCode
    {
        private static readonly HttpClient client = new HttpClient();
        public async Task getZipcode(string wZipCode)
        {
            string zipCode = wZipCode;
            string apiKey = "6tX4amDy6NmOxbdxmtEn2yExXhxhEc8S5wmw99PoSXFQRVKJVan3KnsusUEzKep9";
            string url = $"https://www.zipcodeapi.com/rest/{apiKey}/info.json/{zipCode}/degrees";

            //    string response = await client.GetStringAsync(url);
            //    Object json = Object.Parse(response);

            //    string city = json["city"]?.ToString();
            //    string state = json["state"]?.ToString();
        }
    }
}

