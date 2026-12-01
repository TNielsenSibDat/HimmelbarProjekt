using HimmelbarProjekt.DB;

namespace HimmelbarProjekt.Repositories
{
    public class OrderRepository
    {

        IDatabaseFactory factory;
        public OrderRepository(IDatabaseFactory factory)
        {
            this.factory = factory;
        }


        //Metode til at hente alle orders (bruges til medarbejders ordreoversigt)


        //Metode til at hente alle orders baseret på gæsteid (bruges til gæsters historik)


        //Metode til at gemme order i databasen



    }
}
