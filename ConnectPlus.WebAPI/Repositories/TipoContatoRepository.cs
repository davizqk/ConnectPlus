using ConnectPlus.WebAPI.BdContextConnect;
using ConnectPlus.WebAPI.Interfaces;
using ConnectPlus.WebAPI.Models;

namespace ConnectPlus.WebAPI.Repositories;

public class TipoContatoRepository : ITipoContatoRepository
{
    private readonly ConnectContext _context;
    public TipoContatoRepository(ConnectContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, TipoContato contato)
    {
        var tipoContato = _context.TipoContatos.Find(id);

        if (tipoContato != null)
        {
            tipoContato.Titulo = tipoContato.Titulo;

            _context.SaveChanges();
        }
    }

    public TipoContato BuscarPorID(Guid id)
    {
        return _context.TipoContatos.Find(id)!;
    }

    public void Cadastrar(TipoContato tipoContato)
    {
        _context.TipoContatos.Add(tipoContato);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var tipoContatoBuscado = _context.TipoContatos.Find(id);

        if (tipoContatoBuscado != null)
        {
            _context.TipoContatos.Remove(tipoContatoBuscado);
            _context.SaveChanges();
        }
    }

    public List<TipoContato> Listar()
    {
        return _context.TipoContatos.OrderBy(TipoContato => TipoContato.Titulo).ToList();
    }
}
