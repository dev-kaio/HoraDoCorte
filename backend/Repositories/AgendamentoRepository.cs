using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly BarbeariaDbContext _context;

    public AgendamentoRepository(BarbeariaDbContext context)
    {
        _context = context;
    }

    public async Task<Agendamento?> GetByIdAsync(int id)
    {
        return await _context.Agendamentos.FindAsync(id);
    }

    public async Task<List<Agendamento>> GetByBarbeiroAndDateAsync(int barbeiroId, DateTime date)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        return await _context.Agendamentos
            .AsNoTracking()
            .Where(a => a.BarbeiroId == barbeiroId && a.DataHora >= start && a.DataHora < end)
            .ToListAsync();
    }

    public async Task AddAsync(Agendamento agendamento)
    {
        await _context.Agendamentos.AddAsync(agendamento);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Agendamento agendamento)
    {
        _context.Agendamentos.Update(agendamento);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Agendamentos.FindAsync(id);
        if (entity is not null)
        {
            _context.Agendamentos.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}