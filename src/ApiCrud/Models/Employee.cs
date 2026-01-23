namespace ApiCrud.Models
{
    public class Employe
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public decimal Salaire { get; set; }
        public string Departement { get; set; }
        public DateTime DateEmbauche { get; set; }
    }
}
