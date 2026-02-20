namespace Spotify.Repositories;
using Spotify.Models;

public class Biblioteca
{
    List<Conteudo> ListaDeConteudos = [];

    public void Adicionar(Conteudo conteudo)
    {
        ListaDeConteudos.Add(conteudo);
    }

    public void BuscarConteudosNaLista()
    {
        foreach(var item in ListaDeConteudos)
            System.Console.WriteLine($"Titulo: {item.Titulo} | {item.AnoLancamento}");
    }
}