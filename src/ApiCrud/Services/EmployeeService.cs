using ApiCrud.Data;
using ApiCrud.Models;

namespace ApiCrud.Services;

public class EmployeService
{
    // Injection de dépendance : on reçoit le DbContext
    private readonly ApplicationDbContext _context;

    public EmployeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Employe> ObtenerTousLesEmployes()
    {
        return _context.Employes
            .OrderBy(e => e.Nom)
            .ToList();
    }

    public Employe ObtenerEmployeParId(int id)
    {
        return _context.Employes.FirstOrDefault(e => e.Id == id);
    }

    public Employe CreerEmploye(Employe nouvelEmploye)
    {
        if (string.IsNullOrEmpty(nouvelEmploye.Nom))
            throw new Exception("Le nom est obligatoire");

        _context.Employes.Add(nouvelEmploye);
        _context.SaveChanges();

        return nouvelEmploye;
    }

    public Employe ModifierEmploye(int id, Employe employeMisAJour)
    {
        var employe = _context.Employes.FirstOrDefault(e => e.Id == id);

        if (employe == null)
            throw new Exception("Employé non trouvé");

        employe.Nom = employeMisAJour.Nom;
        employe.Email = employeMisAJour.Email;
        employe.Salaire = employeMisAJour.Salaire;

        _context.SaveChanges();
        return employe;
    }

    public void SupprimerEmploye(int id)
    {
        var employe = _context.Employes.FirstOrDefault(e => e.Id == id);

        if (employe == null)
            throw new Exception("Employé non trouvé");

        _context.Employes.Remove(employe);
        _context.SaveChanges();
    }
}
