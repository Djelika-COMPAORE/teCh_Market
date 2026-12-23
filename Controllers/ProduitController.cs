using eCommerce2.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace eCommerce2.Controllers
{
    public class ProduitController : Controller
    {
        ecomContext context = new ecomContext();
        // GET: Produit
      public ActionResult ListeProduit()
        {
            return View("ListeProduit", context.Produits.ToList());
        }

        public ActionResult AjouterAuPanier(int id)
        {
            var panier = Session["panier"] as List<int> ?? new List<int>();
            panier.Add(id);
            Session["panier"] = panier;
            return RedirectToAction("Panier");
        }

        public ActionResult Panier()
        {
            var ids = Session["panier"] as List<int> ?? new List<int>();
            var produits = context.Produits.Where(p => ids.Contains(p.IdProduit)).ToList();
            return View("Panier", produits);
        }

        public ActionResult RetirerDuPanier(int id)
        {
            var panier = Session["panier"] as List<int>;
            if (panier != null)
            {
                panier.RemoveAll(x => x == id);
            }
            return RedirectToAction("Panier");
        }
        public ActionResult AfficherProduit(int id)
        {
            Produit p = new Produit();
            p = context.Produits.Find(id);
            if (p != null)
                return View("AfficherProduit", p);
            else return HttpNotFound();
        }

        public ActionResult AjouterProduit()
        {
            Produit p = new Produit();
            return View("AjouterProduit", p);
        }
        [HttpPost]
        public ActionResult AjouterProduit(Produit p)
        {
            if (ModelState.IsValid)
            {
                context.Produits.Add(p);
                context.SaveChanges();
                return RedirectToAction("ListeProduit");
            }
            else return View("AjouterProduit");
        }

        public ActionResult ListeSuppression() 
        {
            return View("ListeSuppression", context.Produits.ToList());
        }

        public ActionResult Supprimer(int id)
        {
            Produit p = new Produit();
            p = context.Produits.Find(id);
            if (p != null)
                return View("Supprimer", p);
            else
                return HttpNotFound();
        }

        [HttpPost, ActionName("Supprimer")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmerSuppression(int id)
        {
            Produit p = new Produit();
            p = context.Produits.Find(id);
            if (p != null)
            {
                context.Produits.Remove(p);
                context.SaveChanges();
                return RedirectToAction("ListeSuppression");
            }
            return HttpNotFound();
        }

        public ActionResult ListeModification()
        {
            return View("ListeModification", context.Produits.ToList());
        }

        public ActionResult Modifier(int id)
        {
            Produit p = new Produit();
            p = context.Produits.Find(id);
            if (p != null)
                return View("Modifier", p);
            else
                return HttpNotFound();
        }

        [HttpPost, ActionName("Modifier")]
        [ValidateAntiForgeryToken]
        public ActionResult Modifier(Produit p)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    context.Entry(p).State = EntityState.Modified;
                    context.SaveChanges();
                    return View("ListeProduit", context.Produits.ToList());
                }
                else return View("Modifier", p);
            }
            catch
            {
                return View("Modifier", p);
            }

        }
    }
}