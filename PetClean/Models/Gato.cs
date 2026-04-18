namespace PetClean.Models
{
    public class Gato : Animal
    {
        public string CorPelo { get; private set; }

        public Gato(string nome, int idade, string corPelo) : base(nome, idade)
        {
            CorPelo = corPelo;
        }

        public override string Descricao()
        {
            return $"Gato: {Nome}, Idade: {Idade}, Cor do Pelo: {CorPelo}";
        }
    }
}
