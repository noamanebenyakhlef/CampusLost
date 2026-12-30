using System.Diagnostics;
using CampusLost.Data;
using CampusLost.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusLost.Controllers
{
    public class ObjetController : Controller
    {
        private readonly CampusDbContext _context;

        public ObjetController(CampusDbContext context)
        {
            _context = context;
        }

        private void ChargerListesDeroulantes()
        {
            ViewBag.Types = new List<SelectListItem>
            {
                new SelectListItem { Text = "Perdu", Value = "Perdu" },
                new SelectListItem { Text = "Trouvé", Value = "Trouvé" }
            };

            ViewBag.Categories = new List<SelectListItem>
            {
                new SelectListItem { Text = "Électronique", Value = "Électronique" },
                new SelectListItem { Text = "Documents", Value = "Documents" },
                new SelectListItem { Text = "Clés", Value = "Clés" },
                new SelectListItem { Text = "Accessoires", Value = "Accessoires" },
                new SelectListItem { Text = "Autre", Value = "Autre" }
            };
        }

        public IActionResult Index()
        {
            var objets = _context.ObjetsSignales
                .OrderByDescending(o => o.DateSignalement)
                .ThenByDescending(o => o.Id)
                .ToList();

            ViewBag.Total = objets.Count;
            ViewBag.PerdusEnAttente = objets.Count(o => o.TypeDeclaration == "Perdu" && o.Statut == "En attente");
            ViewBag.TrouvesEnAttente = objets.Count(o => o.TypeDeclaration == "Trouvé" && o.Statut == "En attente");
            ViewBag.Restitues = objets.Count(o => o.Statut == "Restitué");

            return View(objets);
        }

        [Route("Objets/Detail/{id:int}")]
        public IActionResult Details(int id)
        {
            var objet = _context.ObjetsSignales.Find(id);
            if (objet == null)
            {
                return NotFound();
            }

            return View(objet);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ChargerListesDeroulantes();
            return View(new ObjetSignale());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("NomObjet,TypeDeclaration,Categorie,Lieu,Description,DateSignalement,Contact")] ObjetSignale objet)
        {
            objet.Statut = "En attente";

            if (!ModelState.IsValid)
            {
                ChargerListesDeroulantes();
                return View(objet);
            }

            _context.ObjetsSignales.Add(objet);
            _context.SaveChanges();

            TempData["Success"] = $"La déclaration « {objet.NomObjet} » a été ajoutée avec succès.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var objet = _context.ObjetsSignales.Find(id);
            if (objet == null)
            {
                return NotFound();
            }

            ChargerListesDeroulantes();
            return View(objet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("Id,NomObjet,TypeDeclaration,Categorie,Lieu,Description,DateSignalement,Contact,Statut")] ObjetSignale objet)
        {
            if (!ModelState.IsValid)
            {
                ChargerListesDeroulantes();
                return View(objet);
            }

            _context.ObjetsSignales.Update(objet);
            _context.SaveChanges();

            TempData["Success"] = $"La déclaration « {objet.NomObjet} » a été mise à jour.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Restituer(int id)
        {
            var objet = _context.ObjetsSignales.Find(id);
            if (objet == null)
            {
                return NotFound();
            }

            objet.Statut = "Restitué";
            _context.SaveChanges();

            TempData["Success"] = $"L'objet « {objet.NomObjet} » a été marqué comme restitué.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var objet = _context.ObjetsSignales.Find(id);
            if (objet == null)
            {
                return NotFound();
            }

            _context.ObjetsSignales.Remove(objet);
            _context.SaveChanges();

            TempData["Success"] = $"La déclaration « {objet.NomObjet} » a été supprimée.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Rechercher(string? motCle, string? type, string? categorie, bool enAttenteUniquement = false, string tri = "dateDesc")
        {
            ChargerListesDeroulantes();

            var requete = _context.ObjetsSignales.AsQueryable();

            if (!string.IsNullOrWhiteSpace(motCle))
            {
                var terme = motCle.Trim().ToLower();
                requete = requete.Where(o =>
                    o.NomObjet.ToLower().Contains(terme) ||
                    o.Lieu.ToLower().Contains(terme));
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                requete = requete.Where(o => o.TypeDeclaration == type);
            }

            if (!string.IsNullOrWhiteSpace(categorie))
            {
                requete = requete.Where(o => o.Categorie == categorie);
            }

            if (enAttenteUniquement)
            {
                requete = requete.Where(o => o.Statut == "En attente");
            }

            requete = tri switch
            {
                "nom" => requete.OrderBy(o => o.NomObjet),
                "categorie" => requete.OrderBy(o => o.Categorie),
                "dateAsc" => requete.OrderBy(o => o.DateSignalement),
                _ => requete.OrderByDescending(o => o.DateSignalement)
            };

            ViewBag.MotCle = motCle;
            ViewBag.Type = type;
            ViewBag.Categorie = categorie;
            ViewBag.EnAttenteUniquement = enAttenteUniquement;
            ViewBag.Tri = tri;

            return View(requete.ToList());
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
