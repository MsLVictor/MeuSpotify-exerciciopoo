using Spotify.Models;
using Spotify.Repositories;

var gerenciador = new Biblioteca();


Usuario usuario = new Usuario("Victor Leite", new DateTime(1996,11,25));

Podcast flow = new Podcast("Primeiro Podcast", new DateTime(2025,01,22), 15, "Igu2k");

gerenciador.Adicionar(flow);

gerenciador.BuscarConteudosNaLista();
