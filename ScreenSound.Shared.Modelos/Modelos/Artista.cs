namespace ScreenSound.Shared.Modelos.Modelos;

public class Artista : Base
{
    public string Nome { get; set; } = string.Empty;
    public string FotoPerfil { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public virtual ICollection<Musica> Musicas { get; set; } = [];
    public virtual ICollection<AvaliacaoArtista> Avaliacoes { get; set; } = [];

    public Artista() { }

    public Artista(string nome, string bio)
    {
        Nome = nome;
        Bio = bio;
    }

    public void AdicionarMusica(Musica musica)
    {
        Musicas.Add(musica);
    }

    public void AdicionarAvaliacao(int pessoaId, int nota)
    {
        //nota = Math.Min(Math.Max(nota, 1), 5); // Garante que a nota esteja entre 1 e 5
        nota = Math.Clamp(nota, 1, 5); // Garante que a nota esteja entre 1 e 5

        Avaliacoes.Add(new AvaliacaoArtista { 
            ArtistaId = this.Id, 
            PessoaId = pessoaId, 
            Nota = nota 
        });
    }

    public void ExibirDiscografia()
    {
        Console.WriteLine($"Discografia do artista {Nome}");
        foreach (var musica in Musicas)
        {
            Console.WriteLine($"Música: {musica.Nome} - Ano de lançamento: {musica.AnoLancamento}");
        }
    }

    public override string ToString()
    {
        return $@"Id: {Id}
            Nome: {Nome}
            Foto de Perfil: {FotoPerfil}
            Bio: {Bio}";
    }
}