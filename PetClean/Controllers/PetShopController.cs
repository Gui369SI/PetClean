using Microsoft.AspNetCore.Mvc;
using PetClean.Models;

namespace PetClean.Controllers
{
    public class PetShopController : Controller
    {
        private static PetShop petShop = new PetShop(); // Mantém os registros durante a execução

        public IActionResult Index()
        {
            return View(petShop);
        }

        [HttpPost]
        public IActionResult CalcularPreco(int tipoAnimal, int servico)
        {
            double preco = 0;

            switch (servico)
            {
                case 1:
                    preco = (tipoAnimal == 1) ? 30.00 : 25.00;
                    break;
                case 2:
                    preco = (tipoAnimal == 1) ? 50.00 : 40.00;
                    break;
                case 3:
                    preco = (tipoAnimal == 1) ? 70.00 : 60.00;
                    break;
                default:
                    ViewBag.MensagemErro = "Opção de serviço inválida.";
                    return View("Index", petShop);
            }

            ViewBag.PrecoCalculado = preco;
            ViewBag.TipoAnimal = tipoAnimal;
            ViewBag.Servico = servico;

            return View("Index", petShop);
        }

        [HttpPost]
        public IActionResult AdicionarAnimal(string nome, int idade, string caracteristica, int tipoAnimal, int servico, double precoServico)
        {
            if (tipoAnimal == 1)
            {
                var cachorro = new Cachorro(nome, idade, caracteristica);
                petShop.AdicionarAnimal(cachorro);
                ViewBag.AnimalRegistrado = cachorro;
            }
            else if (tipoAnimal == 2)
            {
                var gato = new Gato(nome, idade, caracteristica);
                petShop.AdicionarAnimal(gato);
                ViewBag.AnimalRegistrado = gato;
            }
            else
            {
                ViewBag.MensagemErro = "Tipo de animal inválido.";
                return View("Index", petShop);
            }

            ViewBag.PrecoServico = precoServico;
            return View("Index", petShop);
        }

        [HttpPost]
        public IActionResult RemoverAnimal(string nome)
        {
            var animalParaRemover = petShop.Animais.FirstOrDefault(a => a.Nome == nome);

            if (animalParaRemover != null)
            {
                petShop.Animais.Remove(animalParaRemover);
            }
            else
            {
                ViewBag.MensagemErro = "Animal não encontrado na lista.";
            }

            return View("Index", petShop);
        }
    }
}
