using System.IO;
using System.Text.Json;
using JogoTextual.Dominio;

public class PersistenciaJogo
{
    private readonly string caminhoArquivo;

    /// <summary>Inicializa a persistência usando o caminho informado.</summary>
    public PersistenciaJogo(string caminhoArquivo = "savegame.json")
    {
        this.caminhoArquivo = caminhoArquivo;
    }

    public void Salvar()
    {
        string json = JsonSerializer.Serialize(new {
            CartuchosDisparados = Estatisticas.CartuchosDisparados,
            Acertos = Estatisticas.Acertos,
            Suicidios = Estatisticas.Suicidios,
            MLsCervejaBebidos = Estatisticas.MLsCervejaBebidos,
            CigarrosFumados = Estatisticas.CigarrosFumados,
            PartidasGanhas = Estatisticas.PartidasGanhas,
        });

        File.WriteAllText(caminhoArquivo, json);
    }

    public void Carregar()
    {
        if (!File.Exists(caminhoArquivo)) {
            return;
        }

        string json = File.ReadAllText(caminhoArquivo);
        using JsonDocument doc = JsonDocument.Parse(json);

        var data = doc.RootElement;

        Estatisticas.CartuchosDisparados = data.GetProperty("CartuchosDisparados").GetInt32();
        Estatisticas.Acertos = data.GetProperty("Acertos").GetInt32();
        Estatisticas.Suicidios = data.GetProperty("Suicidios").GetInt32();
        Estatisticas.MLsCervejaBebidos = data.GetProperty("MLsCervejaBebidos").GetInt32();
        Estatisticas.CigarrosFumados = data.GetProperty("CigarrosFumados").GetInt32();
        Estatisticas.PartidasGanhas = data.GetProperty("PartidasGanhas").GetInt32();
    }
}