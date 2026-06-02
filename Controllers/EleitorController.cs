using Microsoft.AspNetCore.Mvc;

public class EleitorController : Controller
{
    private UrnaContext db;
    public EleitorController(UrnaContext db) { this.db = db; }
    private bool Logado() => HttpContext.Session.GetString("logado") == "true";

    public IActionResult Index()
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");
        return View(db.Eleitores.ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!Logado()) return RedirectToAction("Login", "Mesario");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Eleitor eleitor)
    {
        db.Eleitores.Add(eleitor);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var e = db.Eleitores.Find(id);
        if (e != null) { db.Eleitores.Remove(e); db.SaveChanges(); }
        return RedirectToAction("Index");
    }
}