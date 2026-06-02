using Microsoft.AspNetCore.Mvc;

public class MesarioController : Controller
{
    private UrnaContext db;
    public MesarioController(UrnaContext db) { this.db = db; }

    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("logado") != "true")
            return RedirectToAction("Login");
        return View(db.Mesarios.ToList());
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string usuario, string senha)
    {
        var mesario = db.Mesarios.FirstOrDefault(m =>
            m.Usuario == usuario && m.Senha == senha);

        if (mesario != null)
        {
            HttpContext.Session.SetString("logado", "true");
            HttpContext.Session.SetString("nomeMesario", mesario.Nome);
            return RedirectToAction("Index", "Candidato");
        }

        ViewBag.Erro = "Usuário ou senha inválidos.";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (HttpContext.Session.GetString("logado") != "true")
            return RedirectToAction("Login");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Mesario mesario)
    {
        db.Mesarios.Add(mesario);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var m = db.Mesarios.Find(id);
        if (m != null) { db.Mesarios.Remove(m); db.SaveChanges(); }
        return RedirectToAction("Index");
    }
}