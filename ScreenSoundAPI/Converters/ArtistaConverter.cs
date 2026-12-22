using ScreenSound.Shared.DTOs.Responses;
using ScreenSound.Shared.Modelos.Modelos;

namespace ScreenSound.API.Converters;

internal class ArtistaConverter
{
    internal static ICollection<ArtistaResponse> EntityListToResponseList(IEnumerable<Artista> listaDeArtistas)
    {
        return [.. listaDeArtistas.Select(a => EntityToResponse(a))];
    }

    internal static ArtistaResponse EntityToResponse(Artista artista)
    {
        return new ArtistaResponse(artista.Id, artista.Nome, artista.Bio, artista.FotoPerfil) 
        { 
            Classificacao = artista.Avaliacoes.Count != 0 ? artista.Avaliacoes.Average(a => a.Nota) : 0
        };
    }
}
