namespace Spotify.Models;

public class Usuario
{
    string Nome {get;set;}
    public DateTime DataNascimento {get;set;}
    public int Idade
    {
        get
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - DataNascimento.Year;

            if (DataNascimento.Date > hoje.AddYears(-idade)) idade--;
            
            return idade;
        }
    }

    public Usuario(string nome, DateTime dataNascimento)
    {
        Nome = nome;
        DataNascimento = dataNascimento;
    }

    public void TentarAssisir(Conteudo conteudo)
    {
        if(Idade >= conteudo.ClassificacaoIndicativa)
            conteudo.Reproduzir();
        else
            Console.WriteLine($"Acesso negado pela Idade para: {conteudo.Titulo}");
    }

}