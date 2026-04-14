using CadastroTutor.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CadastroTutor.Controllers
{
    public class TutorController : Controller
    {
        // GET: TutorController
        public ActionResult Index()
        {
            var lista = LerLista();
            return View(lista);
        }

        private List<Tutor> LerLista()
        {
            string pessoasJson = HttpContext.Session.GetString("tutor");

            if (string.IsNullOrEmpty(pessoasJson))
                return IniciarLista();

            return JsonConvert.DeserializeObject<List<Tutor>>(pessoasJson);
        }

        private List<Tutor> IniciarLista()
        {

            List<Tutor> lista = Tutor.Lista ?? new List<Tutor>();
            AtualizarLista(lista);
            return lista;
        }

        private void AtualizarLista(List<Tutor> lista)
        {
            string pessoasJson = JsonConvert.SerializeObject(lista);
            HttpContext.Session.SetString("tutor", pessoasJson);
        }

        // GET: TutorController/Details/5
        public ActionResult Details(int index)
        {
            var lista = LerLista();
            return View(lista[index]);
        }

        // GET: TutorController/Create
        public ActionResult Create()
        {
            return View(new Tutor());
        }

        // POST: TutorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Tutor tutor)
        {
            try
            {
                var lista = LerLista();
                lista.Add(tutor);
                AtualizarLista(lista);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TutorController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(LerLista()[id]);
        }

        // POST: TutorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Tutor tutor)
        {
            try
            {
                var lista = LerLista();
                lista[id] = tutor;
                AtualizarLista(lista);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: TutorController/Delete/5
        public ActionResult Delete(int id)
        {
            var lista = LerLista();
            return View(lista[id]);
        }

        // POST: TutorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var lista = LerLista();
                lista.RemoveAt(id);
                AtualizarLista(lista);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
