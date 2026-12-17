
namespace HospitalFlow.Domain
{ 
    public class Pokémon : PokemonGenerator 
    {
        public string name;
        public string status;

        Random Rnd = new Random();
        public Pokémon(string nam , string sick)
        {
            if (CheckPokemonName(nam) == false)
            {
                throw new ArgumentException("Il nome del Pokémon non è valido.");
            }
            else {
                name = nam;
                status = sick;
            }
        }
    }
}
