using Microsoft.AspNetCore.Mvc;

public class VotacaoController : Controller
{
    private UrnaContext db;
    public VotacaoController(UrnaContext db) { this.db = db; }
    private bool Logado() => HttpContext.Session.GetString("logado") == "true";

    public IActionResult Index()
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");
        return View();
    }

    [HttpPost]
    public IActionResult BuscarEleitor(string cpf)
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");

        var eleitor = db.Eleitores.FirstOrDefault(e => e.CPF == cpf);
        if (eleitor == null)
        {
            ViewBag.Erro = "Eleitor não encontrado.";
            return View("Index");
        }
        if (eleitor.JaVotou)
        {
            ViewBag.Erro = "Eleitor já votou.";
            return View("Index");
        }

        ViewBag.Candidatos = db.Candidatos.ToList();
        return View("Votar", eleitor);
    }

    [HttpPost]
    public IActionResult RegistrarVoto(int eleitorId, int numeroVereador,
    int numeroPrefeito, int numeroGovernador)
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");

        var eleitor = db.Eleitores.Find(eleitorId);
        if (eleitor == null || eleitor.JaVotou)
            return RedirectToAction("Index");

        RegistrarVotoCargo(numeroVereador, Cargo.VEREADOR);
        RegistrarVotoCargo(numeroPrefeito, Cargo.PREFEITO);
        RegistrarVotoCargo(numeroGovernador, Cargo.GOVERNADOR);

        eleitor.JaVotou = true;
        db.SaveChanges();

        ViewBag.Mensagem = "Voto registrado com sucesso!";
        return View("Index");
    }

    private void RegistrarVotoCargo(int numero, Cargo cargo)
    {
        var especial = db.VotosEspeciais.FirstOrDefault(v => v.Cargo == cargo);

        // Voto em branco
        if (numero == 0)
        {
            if (especial != null) especial.Brancos++;
            return;
        }

        // Busca candidato pelo número e cargo
        var candidato = db.Candidatos
            .FirstOrDefault(c => c.Numero == numero && c.Cargo == cargo);

        if (candidato != null)
        {
            candidato.NumeroVotos++;
        }
        else
        {
            // Número não encontrado = voto nulo
            if (especial != null) especial.Nulos++;
        }
    }
}