public interface IAgendamentoRepository
{
    Task<Agendamento?> GetByIdAsync(int id);
    Task<List<Agendamento>> GetByBarbeiroAndDateAsync(int barbeiroId, DateTime date);
    Task AddAsync(Agendamento agendamento);
    Task UpdateAsync(Agendamento agendamento);
    Task DeleteAsync(int id);
}