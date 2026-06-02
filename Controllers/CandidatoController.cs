using Microsoft.AspNetCore.Mvc;

public class CandidatoController : Controller
{
    private UrnaContext db;
    public CandidatoController(UrnaContext db) { this.db = db; }
    private bool Logado() => HttpContext.Session.GetString("logado") == "true";

    public IActionResult Index()
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");
        return View(db.Candidatos.ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Candidato candidato)
    {
        db.Candidatos.Add(candidato);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var c = db.Candidatos.Find(id);
        if (c != null) { db.Candidatos.Remove(c); db.SaveChanges(); }
        return RedirectToAction("Index");
    }
}