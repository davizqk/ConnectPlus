using ConnectPlus.WebAPI.Models;

namespace ConnectPlus.WebAPI.Interfaces;

public interface ITipoContatoRepository
{
    List<TipoContato> Listar();
    void Cadastrar(TipoContato tipoContato);
    void Atualizar(Guid id, TipoContato tipoContato);
    void Deletar(Guid id);
    TipoContato BuscarPorID(Guid id);
}
