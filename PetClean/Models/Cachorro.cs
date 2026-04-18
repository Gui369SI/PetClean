namespace PetClean.Models
{
    public class Cachorro : Animal
    {
        public string Raca { get; private set; }

        public Cachorro(string nome, int idade, string raca) : base(nome, idade)
        {
            Raca = raca;
        }

        public override string Descricao()
        {
            return $"Cachorro: {Nome}, Idade: {Idade}, Raça: {Raca}";
        }
    }
}
