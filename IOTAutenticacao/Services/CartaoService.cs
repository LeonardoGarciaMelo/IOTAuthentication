using Microsoft.EntityFrameworkCore;
using IOTAutenticacao.Data;
using IOTAutenticacao.Models;
using IOTAutenticacao.DTOs;

namespace IOTAutenticacao.Services;

/// <summary>
/// Serviço responsável por encapsular todas as regras de negócio 
/// relacionadas à validação, auditoria e cadastro de cartões RFID.
/// </summary>
public class CartaoService
{
    private readonly AppDbContext _db;

    public CartaoService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Registra um novo cartão no banco de dados, garantindo que não haja UIDs duplicados.
    /// </summary>
    /// <param name="dto">O DTO contendo os dados de cadastro.</param>
    /// <returns>Uma string contendo "Sucesso" ou uma mensagem de "Erro" detalhada.</returns>
    public async Task<string> CadastrarCartaoAsync(CartaoCadastroDTO dto)
    {
        var quantidadeCartoes = await _db.Cartoes.CountAsync(c => c.Uid == dto.Uid);

        if (quantidadeCartoes > 0)
            return "Erro: Este cartão já está cadastrado no sistema!";

        var novoCartao = new Cartao
        {
            Uid = dto.Uid,
            NomeDono = dto.NomeDono,
            Ativo = true
        };

        _db.Cartoes.Add(novoCartao);
        await _db.SaveChangesAsync();

        return "Sucesso";
    }

    /// <summary>
    /// Consulta o banco de dados para verificar se um UID existe e está ativo.
    /// Salva automaticamente uma auditoria (log) da tentativa na tabela de Histórico.
    /// </summary>
    /// <param name="uid">O código hexadecimal lido na catraca/porta.</param>
    /// <returns>Retorna o objeto Cartão se autorizado, ou null se negado/inexistente.</returns>
    public async Task<Cartao?> ValidarAcessoAsync(string uid)
    {
        var cartao = await _db.Cartoes.FirstOrDefaultAsync(c => c.Uid == uid);

        // Prepara o log de auditoria
        var historico = new HistoricoAcesso
        {
            UidCartao = uid,
            DataAcesso = DateTime.Now
        };

        if (cartao != null && cartao.Ativo)
        {
            historico.NomeUsuario = cartao.NomeDono;
            historico.StatusOperacao = "SUCESSO";
            _db.Historicos.Add(historico);
            await _db.SaveChangesAsync();

            return cartao;
        }

        // Se falhou, descobre o motivo para salvar no log
        historico.NomeUsuario = cartao?.NomeDono ?? "Desconhecido";
        historico.StatusOperacao = cartao == null ? "NAO_ENCONTRADO" : "NEGADO_INATIVO";

        _db.Historicos.Add(historico);
        await _db.SaveChangesAsync();

        return null;
    }
}
