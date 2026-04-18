namespace PetClean.Models
{
    public abstract class Animal
    {
        public string Nome { get; protected set; }
        public int Idade { get; protected set; }

        public Animal(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }

        public abstract string Descricao();
    }
}
