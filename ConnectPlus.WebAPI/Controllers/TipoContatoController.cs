using ConnectPlus.WebAPI.DTO;
using ConnectPlus.WebAPI.Interfaces;
using ConnectPlus.WebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConnectPlus.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TipoContatoController : ControllerBase
{
    private readonly ITipoContatoRepository _tipoContatoRepository;
    public TipoContatoController(ITipoContatoRepository tipoContatoRepository)
    {
        _tipoContatoRepository = tipoContatoRepository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_tipoContatoRepository.Listar());
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpGet("{id}")]

    public IActionResult BuscarPorId(Guid id)
    {
        try
        {
            return Ok(_tipoContatoRepository.BuscarPorID(id));
        }
        catch (Exception erro)
        {

            return BadRequest(erro.Message);
        }

    }

    [HttpPost]
    public IActionResult Cadastrar(TipoContatoDTO tipoDeContato)
    {
        try
        {
            var NovotipoDeContato = new TipoContato
            {
                Titulo = tipoDeContato.Titulo!
            };

            _tipoContatoRepository.Cadastrar(NovotipoDeContato);
            return StatusCode(201, NovotipoDeContato);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }


    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(Guid id, TipoContatoDTO tipoDeContato)
    {
        try
        {
            var tipoDeContatoAtualizado = new TipoContato
            {
                Titulo = tipoDeContato.Titulo!
            };

            _tipoContatoRepository.Atualizar(id, tipoDeContatoAtualizado);
            return StatusCode(204, tipoDeContato);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Deletar(Guid id)
    {
        try
        {
            _tipoContatoRepository.Deletar(id);
            return NoContent();  // Retorna status code 204 para indicar que a operação foi bem-sucedida, mas não há conteúdo para retornar
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}
