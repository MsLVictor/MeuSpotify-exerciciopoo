namespace Spotify.Models;

public class Musica : Conteudo
{
    public string Artista {get;set;}

    public Musica(string titulo, DateTime anoLancamento, int classificacaoIndicativa, string artista) : base(titulo, anoLancamento, classificacaoIndicativa)
    {
        Artista = artista;
    }

    public override void Reproduzir()
    {
        System.Console.WriteLine($"Som: {Titulo} | Artista: {Artista}");
    }
}
