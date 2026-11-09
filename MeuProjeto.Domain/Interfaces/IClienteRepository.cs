using MeuProjeto.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeuProjeto.Domain.Interfaces;

public interface IClienteRepository
{

    //Task: Significa "uma tarefa que vai rodar
    //em segundo plano e me dar uma resposta quando terminar (assíncrona.)"
    Task AdicionarAsync(Usuarios usuarios);

    //Task<Cliente?>: Indica que a função é assíncrona e, quando terminar de rodar,
    //vai devolver um Cliente (ou null se o ID pesquisado não existir no banco).

    //Na Implementação (Repositório na Infrastructure): Quando você cria a classe
    //real que herda essa interface, o C# te obriga a usar exatamente o mesmo nome
    //e os mesmos parâmetros definidos na interface, porque a classe está "assinando
    //um contrato". Se na interface estiver AdicionarAsync, no repositório também terá
    //que estar AdicionarAsync.
    Task<Usuarios> ObterPorIdAsync(int id);
}
