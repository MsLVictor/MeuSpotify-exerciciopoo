namespace Spotify.Models;

public class Podcast : Conteudo
{
    public string Apresentador {get;set;}

    public Podcast(string titulo, DateTime anoLancamento, int classificacaoIndicativa, string apresentador) : base(titulo, anoLancamento, classificacaoIndicativa)
    {
        Apresentador = apresentador;
    }

    public override void Reproduzir()
    {
        System.Console.WriteLine($"Podcast: {Titulo} | Apresentador: {Apresentador}");
    }

}
