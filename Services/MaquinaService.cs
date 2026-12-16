using Microsoft.EntityFrameworkCore;
using MudBlazor;
using NovoControle.Components.Models;
using NovoControle.Data;

namespace NovoControle.Services;

public class MaquinaService
{
    private readonly ApplicationDbContext _context;

    public MaquinaService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Maquina>> ObterTodas()
    {
        return await _context.Maquinas
            .AsNoTracking()
            .OrderBy(x => x.Patrimonio)
            .ToListAsync();
    }

    public async Task<Maquina?> ObterPorId(int id)
    {
        return await _context.Maquinas
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> PatrimonioExiste(string patrimonio)
    {
        return await _context.Maquinas
            .AnyAsync(x => x.Patrimonio == patrimonio);
    }

    public async Task<bool> ServiceTagExiste(string? serviceTag)
    {
        if (string.IsNullOrWhiteSpace(serviceTag))
            return false;

        return await _context.Maquinas
            .AnyAsync(x => x.ServiceTag == serviceTag);
    }

    private static void ConverterParaMaiusculo(Maquina maquina)
    {
        maquina.Patrimonio = maquina.Patrimonio?.Trim().ToUpperInvariant() ?? "";
        maquina.Hostname = maquina.Hostname?.Trim().ToUpperInvariant() ?? "";
        maquina.ServiceTag = maquina.ServiceTag?.Trim().ToUpperInvariant();
        maquina.Usuario = maquina.Usuario?.Trim().ToUpperInvariant() ?? "";
        maquina.Setor = maquina.Setor?.Trim().ToUpperInvariant() ?? "";
        maquina.Unidade = maquina.Unidade?.Trim().ToUpperInvariant() ?? "";
        maquina.Modelo = maquina.Modelo?.Trim().ToUpperInvariant() ?? "";
        maquina.Analista = maquina.Analista?.Trim().ToUpperInvariant() ?? "";
    }

    public async Task Adicionar(Maquina maquina)
    {

        ConverterParaMaiusculo(maquina);
        maquina.Patrimonio = maquina.Patrimonio.Trim().ToUpper();
        maquina.Hostname = maquina.Hostname.Trim().ToUpper();
        maquina.Setor = maquina.Setor.Trim().ToUpper();
        maquina.Unidade = maquina.Unidade.Trim();

        if (!string.IsNullOrWhiteSpace(maquina.ServiceTag))
            maquina.ServiceTag = maquina.ServiceTag.Trim().ToUpper();

        if (await PatrimonioExiste(maquina.Patrimonio))
            throw new Exception("Patrimônio já cadastrado.");

        if (await HostnameExiste(maquina.Hostname))
            throw new Exception("Hostname já cadastrado.");

        if (!string.IsNullOrWhiteSpace(maquina.ServiceTag))
        {
            if (await ServiceTagExiste(maquina.ServiceTag))
                throw new Exception("Service Tag já cadastrada.");
        }


        maquina.DataCadastro = DateTime.Now;

        _context.Maquinas.Add(maquina);

        await _context.SaveChangesAsync();
    }

    public async Task<bool> HostnameExiste(string hostname)
    {
        return await _context.Maquinas
            .AnyAsync(x => x.Hostname == hostname);
    }

    public async Task Atualizar(Maquina maquina)
    {

        ConverterParaMaiusculo(maquina);
        maquina.DataUltimaAtualizacao = DateTime.Now;

        _context.Maquinas.Update(maquina);

        await _context.SaveChangesAsync();
    }

    public async Task Inativar(int id)
    {
        var maquina = await _context.Maquinas.FindAsync(id);

        if (maquina == null)
            return;

        maquina.Ativo = false;
        maquina.DataUltimaAtualizacao = DateTime.Now;

        await _context.SaveChangesAsync();
    }
}