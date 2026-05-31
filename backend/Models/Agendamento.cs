public class Agendamento
{
    public int Id { get; set; }
    public int BarbeiroId { get; set; }
    public int ClienteId { get; set; }
    public DateTime DataHora { get; set; }
    public string? Status { get; set; }
}