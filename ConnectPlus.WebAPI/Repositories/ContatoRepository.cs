
using ConnectPlus.Interfaces;
using ConnectPlus.WebAPI.BdContextConnect;
using ConnectPlus.WebAPI.DTO;
using ConnectPlus.WebAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ConnectPlus.Repositories;

public class ContatoRepository : IContatoRepository
{
    private readonly ConnectContext _context;
    
    public ContatoRepository(ConnectContext context)
    { 
        _context = context;
    }

    public void Atualizar(Guid id, Contato contatoAtualizado)
    {
        var contatoBuscado = _context.Contatos.Find(id);

        if (contatoBuscado == null)
        {
            // Atualiza apenas se vier valor válido
            contatoBuscado.Nome = String.IsNullOrWhiteSpace(contatoAtualizado.Nome)
                ? contatoBuscado.Nome : contatoAtualizado.Nome;
            contatoBuscado.FormaContato = String.IsNullOrWhiteSpace(contatoAtualizado.FormaContato)
                ? contatoBuscado.FormaContato : contatoAtualizado.FormaContato;
            contatoBuscado.Imagem = contatoAtualizado.Imagem ?? contatoBuscado.Imagem;
            contatoBuscado.IdTipoContato = contatoAtualizado.IdTipoContato ?? contatoBuscado.IdTipoContato;

            _context.Contatos.Update(contatoBuscado);
            _context.SaveChanges();
        }
    }

    public Contato BuscarPorID(Guid id)
    {
        return _context.Contatos.Find(id)!;
    }

    public void Cadastrar(Contato contato)
    {
        _context.Contatos.Add(contato);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var contatoBuscado = _context.Contatos.Find(id);

        if (contatoBuscado != null)
        {
            _context.Contatos.Remove(contatoBuscado);
            _context.SaveChanges();
        }
    }

    public List<Contato> Listar()
    {
        return _context.Contatos.OrderBy(Contato => Contato.Nome).ToList();
    }
}
