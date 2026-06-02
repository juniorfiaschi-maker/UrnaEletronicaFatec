using Microsoft.AspNetCore.Mvc;

public class ApuracaoController : Controller
{
    private UrnaContext db;
    public ApuracaoController(UrnaContext db) { this.db = db; }
    private bool Logado() => HttpContext.Session.GetString("logado") == "true";

    public IActionResult Index()
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");

        ViewBag.VotosEspeciais = db.VotosEspeciais.ToList();

        var resultado = db.Candidatos
            .OrderBy(c => c.Cargo)
            .ThenByDescending(c => c.NumeroVotos)
            .ToList();

        return View(resultado);
    }

    public IActionResult Reiniciar()
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");

        foreach (var candidato in db.Candidatos)
            candidato.NumeroVotos = 0;

        foreach (var eleitor in db.Eleitores)
            eleitor.JaVotou = false;

        // Zera brancos e nulos
        foreach (var especial in db.VotosEspeciais)
        {
            especial.Brancos = 0;
            especial.Nulos = 0;
        }

        db.SaveChanges();

        ViewBag.Mensagem = "Votação reiniciada com sucesso!";
        ViewBag.VotosEspeciais = db.VotosEspeciais.ToList();

        var resultado = db.Candidatos
            .OrderBy(c => c.Cargo)
            .ThenByDescending(c => c.NumeroVotos)
            .ToList();

        return View("Index", resultado);
    }
}