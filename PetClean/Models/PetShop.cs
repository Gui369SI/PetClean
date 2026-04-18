namespace PetClean.Models
{
        public class PetShop
        {
            // Propriedade pública para garantir acesso na View
            public List<Animal> Animais { get; private set; }

            public PetShop()
            {
                Animais = new List<Animal>();
            }

            // Método para adicionar animais à lista
            public void AdicionarAnimal(Animal animal)
            {
                Animais.Add(animal);
            }

            // Método opcional para obter todos os animais cadastrados
            public IEnumerable<Animal> ObterAnimais()
            {
                return Animais;
            }
        }
    }