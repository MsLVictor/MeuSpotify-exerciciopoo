namespace Spotify.Models;

public abstract class Conteudo
{
    public string Titulo {get;set;}
    public DateTime AnoLancamento {get;set;}
    public int ClassificacaoIndicativa {get;set;}

    

    public Conteudo(string titulo, DateTime anoLancamento, int classificacaoIndicativa)
    {
        Titulo = titulo;
        AnoLancamento = anoLancamento;
        ClassificacaoIndicativa = classificacaoIndicativa;
    }

    public abstract void Reproduzir();

}
