public class Candidato
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int Numero { get; set; }
    public string Partido { get; set; } = "";
    public Cargo Cargo { get; set; }
    public int NumeroVotos { get; set; }
}