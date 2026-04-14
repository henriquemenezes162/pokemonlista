using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;



  

    class Program
    {
        static async Task Main(string[] args)
        {
            using (HttpClient client = new HttpClient())
            {
                for (int id = 152; id <= 251; id++)
                {
                    string url = $"https://pokeapi.co/api/v2/pokemon/{id}";
                    string response = await client.GetStringAsync(url);

                    JObject pokemon = JObject.Parse(response);

                    string nome = pokemon["name"].ToString();
                    string imagem = pokemon["sprites"]["front_default"].ToString();

                    Console.WriteLine($"{id} - {nome} - {imagem}");
                }
            }
        }
    }

