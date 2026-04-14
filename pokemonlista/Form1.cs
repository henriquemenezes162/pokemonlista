using Newtonsoft.Json.Linq;
using System.Reflection.Emit;
using System.Windows.Forms;


namespace pokemonlista
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnanterior.Click += btnAnterior_Click;
            btnproximo.Click += btnProximo_Click;
            CarregarPokemon(1); // começa no Bulbasaur
            

        }

        int pokemonAtual = 1; // começa no Bulbasaur
        private async void CarregarPokemon(int id)
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"https://digi-api.com/api/v1/digimon/{id}";
                string response = await client.GetStringAsync(url);

                JObject pokemon = JObject.Parse(response);

                string nome = pokemon["name"].ToString();
                string imagem = pokemon["sprites"]["front_default"].ToString();



                lblnome.Text = $"{id} - {nome}";
                picpokemons.Load(imagem);

                pokemonAtual = id;
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (pokemonAtual > 1) // não deixa ir abaixo de Bulbasaur
            {
                CarregarPokemon(pokemonAtual - 1);
            }
            else
            {
                MessageBox.Show("Este é o primeiro Pokémon da Pokédex!");
            }

        }

        private void btnProximo_Click(object sender, EventArgs e)
        {

            if (pokemonAtual < 1025) // limite máximo atual
            {
                CarregarPokemon(pokemonAtual + 1);
            }
            else
            {
                MessageBox.Show("Você já chegou ao último Pokémon disponível na PokéAPI!");
            }


        }

        private void txtBusca_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (int.TryParse(txtbuscar.Text, out int id))
                {
                    CarregarPokemon(id);
                }
                else
                {
                    CarregarPokemonPorNome(txtbuscar.Text.ToLower());
                }
            }

        }
        private async void CarregarPokemonPorNome(string nome)
        {
            using (HttpClient client = new HttpClient())
            {

                string url = $"https://pokeapi.co/api/v2/pokemon/{nome}";
                string response = await client.GetStringAsync(url);

                JObject pokemon = JObject.Parse(response);

                int id = (int)pokemon["id"];
                string imagem = pokemon["sprites"]["front_default"].ToString();

                lblnome.Text = $"{id} - {nome}";
                picpokemon.Load(imagem);

                pokemonAtual = id;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
           
        }
    }
}
