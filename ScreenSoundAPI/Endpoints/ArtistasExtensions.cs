using Microsoft.AspNetCore.Mvc;
using ScreenSound.API.Converters;
using ScreenSound.Shared.Dados.Banco;
using ScreenSound.Shared.DTOs.Requests.Artista;
using ScreenSound.Shared.DTOs.Responses;
using ScreenSound.Shared.Modelos.Modelos;
using System.Security.Claims;

namespace ScreenSound.API.Endpoints;

public static class ArtistasExtensions
{
    public static void AddEndpointsArtistas(this WebApplication app)
    {
        var artistasGroup = app.MapGroup("/artistas")
            .RequireAuthorization()
            .WithTags("Artistas");

        artistasGroup.MapGet("/", ([FromServices] ArtistaDAL dal) =>
        {
            var artistas = dal.Listar();

            var response = ArtistaConverter.EntityListToResponseList(artistas);
            return Results.Ok(response);
        });

        artistasGroup.MapGet("/{nome}", ([FromServices] ArtistaDAL dal, string nome) =>
        {
            var artista = dal.RecuperarPor(a => a.Nome.ToUpper().Equals(nome.ToUpper()));

            if (artista is null)
                return Results.NotFound();

            var response = ArtistaConverter.EntityToResponse(artista);
            return Results.Ok(response);
        });

        artistasGroup.MapPost("/", async ([FromServices] ArtistaDAL dal, [FromServices] IHostEnvironment env, [FromBody] ArtistaRequest artistaRequest) =>
        {
            var nome = artistaRequest.Nome.Trim();
            var imagemArtista = DateTime.Now.ToString("ddMMyyyyhhss") + "." + nome + ".jpeg";

            var path = Path.Combine(env.ContentRootPath, "wwwroot", "FotosPerfil", imagemArtista);

            using var ms = new MemoryStream(Convert.FromBase64String(artistaRequest.FotoPerfil!));
            using var fs = new FileStream(path, FileMode.Create);

            await ms.CopyToAsync(fs);

            var artista = new Artista(artistaRequest.Nome, artistaRequest.Bio)
            {
                FotoPerfil = $"/FotosPerfil/{imagemArtista}"
            };

            dal.Adicionar(artista);

            var response = ArtistaConverter.EntityToResponse(artista);
            return Results.Created($"/Artistas/{response.Id}", response);
        });

        artistasGroup.MapPut("/{id}", ([FromServices] ArtistaDAL dal, int id, [FromBody] ArtistaRequestEdit artistaRequestEdit) =>
        {
            if (id != artistaRequestEdit.Id)
                return Results.BadRequest();

            var artistaExistente = dal.RecuperarPor(a => a.Id == id);
            if (artistaExistente is null)
                return Results.NotFound();

            artistaExistente.Nome = artistaRequestEdit.Nome;
            artistaExistente.Bio = artistaRequestEdit.Bio;

            dal.Atualizar(artistaExistente);

            var response = ArtistaConverter.EntityToResponse(artistaExistente);
            return Results.Ok(response);
        });

        artistasGroup.MapDelete("/{id}", ([FromServices] ArtistaDAL dal, int id) =>
        {
            var artista = dal.RecuperarPor(a => a.Id == id);
            if (artista is null)
                return Results.NotFound();

            dal.Deletar(artista);
            return Results.NoContent();
        });

        artistasGroup.MapPost("/avaliacao", (
            HttpContext context,
            [FromBody] AvaliacaoArtistaRequest avaliacaoArtistaRequest,
            [FromServices] ArtistaDAL artistaDal,
            [FromServices] DAL<PessoaComAcesso> pessoaDAL
            ) =>
        {
            var artista = artistaDal.RecuperarComAvaliacao(avaliacaoArtistaRequest.ArtistaId);

            if (artista is null)
                return Results.NotFound();

            var email = context.User.Claims.
                FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value
                ?? throw new InvalidOperationException("Pessoa não autenticada.");

            var pessoa = pessoaDAL.
                RecuperarPor(p => p.Email!.Equals(email)) 
                ?? throw new InvalidOperationException("Pessoa não autenticada.");

            var avaliacao = artista.Avaliacoes.FirstOrDefault(a => a.PessoaId == pessoa.Id);

            if (avaliacao is null)
            {
                artista.AdicionarAvaliacao(pessoa.Id, avaliacaoArtistaRequest.Nota);
            }
            else
            {
                avaliacao.Nota = Math.Clamp(avaliacaoArtistaRequest.Nota, 1, 5);
            }
            
            artistaDal.Atualizar(artista);
            return Results.Created();
        });

        artistasGroup.MapGet("artistas/{id}/avaliacao", (
            HttpContext context,
            int id,
            [FromServices] ArtistaDAL artistaDAL,
            [FromServices] DAL<PessoaComAcesso> pessoaDAL
            ) =>
        {
            var artista = artistaDAL.RecuperarComAvaliacao(id);

            if (artista is null)
                return Results.NotFound();

            var email = context.User.Claims.
                FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value
                ?? throw new InvalidOperationException("Pessoa não autenticada.");

            var pessoa = pessoaDAL.
                RecuperarPor(p => p.Email!.Equals(email)) 
                ?? throw new InvalidOperationException("Pessoa não autenticada.");

            var avaliacao = artista.Avaliacoes.FirstOrDefault(a => a.PessoaId == pessoa.Id);

            if (avaliacao is null)
                return Results.NotFound();

            var response = new AvaliacaoArtistaResponse(avaliacao.ArtistaId, avaliacao.Nota);
            return Results.Ok(response);
        });
    }
}
