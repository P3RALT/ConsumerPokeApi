using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Digite o nome do Pokémon: ");
        string nome = Console.ReadLine()?.ToLower();

        using HttpClient client = new HttpClient();

        string url = $"https://pokeapi.co/api/v2/pokemon/{nome}";

        try
        {
            HttpResponseMessage response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();

                var pokemon = JsonSerializer.Deserialize<Pokemon>(json);

                Console.WriteLine("\n=== DADOS DO POKÉMON ===");
                Console.WriteLine($"Id: {pokemon.id}");
                Console.WriteLine($"Nome: {pokemon.name}");
                Console.WriteLine($"Altura: {pokemon.height}");
                Console.WriteLine($"Peso: {pokemon.weight}");
            }
            else
            {
                Console.WriteLine("Pokémon não encontrado 😢");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
    }
}

// Classe para mapear JSON
public class Pokemon
{
    public int id { get; set; }
    public string name { get; set; }
    public int height { get; set; }
    public int weight { get; set; }
}