using Microsoft.EntityFrameworkCore;
using ScreenSound.Shared.Modelos.Modelos;

namespace ScreenSound.Shared.Dados.Banco;

public class ArtistaDAL : DAL<Artista>
{
    public ArtistaDAL(ScreenSoundContext context) 
        : base(context) { }

    public IEnumerable<Artista> ListarComAvaliacao()
    {
        var artistas = _context.Artistas
            .Include(a => a.Avaliacoes)
            .ToList();

        return artistas;
    }

    public Artista? RecuperarPorIdComAvaliacao(int id)
    {
        var artista = _context.Artistas
            .Include(a => a.Avaliacoes)
            .FirstOrDefault(a => a.Id == id);

        return artista;
    }

    public Artista? RecuperarNomeComAvaliacao(string nome)
    {
        var artista = _context.Artistas
            .Include(a => a.Avaliacoes)
            .FirstOrDefault(a => a.Nome == nome);
        return artista;
    }
}
