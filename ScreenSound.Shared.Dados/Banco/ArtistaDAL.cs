using Microsoft.EntityFrameworkCore;
using ScreenSound.Shared.Modelos.Modelos;

namespace ScreenSound.Shared.Dados.Banco;

public class ArtistaDAL : DAL<Artista>
{
    public ArtistaDAL(ScreenSoundContext context) 
        : base(context) { }

    public Artista? RecuperarComAvaliacao(int Id)
    {
        var artista = _context.Artistas
            .Include(a => a.Avaliacoes)
            .FirstOrDefault(a => a.Id == Id);

        return artista;
    }
}
