using Microsoft.EntityFrameworkCore;
using MyBarber.Infrastructure.Auth;

namespace MyBarber.Infrastructure.Salon;

/// <summary>Seeds the starting service catalogue, barbers and salon info when the tables are empty.</summary>
public static class SalonSeeder
{
    /// <summary>Inserts default catalogue data if none exists.</summary>
    public static async Task SeedAsync(AuthDbContext db, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(db);

        if (!await db.SalonSettings.AnyAsync(ct))
        {
            db.SalonSettings.Add(new SalonSettingsEntity
            {
                Id = 1,
                Name = "MY BARBER SHOP",
                Tagline = "L'art du rasage et de la coiffure masculine d'exception",
                Address = "142 Boulevard d'Anfa, Casablanca",
                Phone = "+212 522 88 99 00",
                Whatsapp = "+212 661 00 11 22",
                OpeningHours = "Mardi - Dimanche : 10h00 - 21h00 (Fermé Lundi)",
                Instagram = "@mybarbershop_officiel"
            });
        }

        var existing = (await db.Services.Select(item => item.Name).ToListAsync(ct)).ToHashSet();
        db.Services.AddRange(DefaultServices().Where(item => !existing.Contains(item.Name)));

        if (!await db.Barbers.AnyAsync(ct))
        {
            db.Barbers.AddRange(
                Brb("Karim 'The Razor' Amrani", "Master Barber & Fondateur", 4.9, 142, "10 ans d'expérience", "Dégradés complexes & Rasage traditionnel", "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=400&auto=format&fit=crop&q=80", true),
                Brb("Yassine Mansouri", "Barbier Styliste Senior", 4.8, 98, "7 ans d'expérience", "Sculpture de barbe & Soins premium", "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&auto=format&fit=crop&q=80", true),
                Brb("Mehdi Tazi", "Artiste Coiffeur", 4.9, 86, "5 ans d'expérience", "Coupes modernes & Texturisations", "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=400&auto=format&fit=crop&q=80", true),
                Brb("Hamza El Idrissi", "Barbier Junior", 4.7, 45, "3 ans d'expérience", "Contours & Coupes classiques", "https://images.unsplash.com/photo-1519085360753-af0119f7cbe7?w=400&auto=format&fit=crop&q=80", false));
        }

        await db.SaveChangesAsync(ct);
    }

    private static IEnumerable<ServiceEntity> DefaultServices() =>
    [
        Svc("Coupe Classique & Finition", "Coupe", 90, 35, "Shampoing, coupe sur mesure aux ciseaux et tondeuse, finition au rasoir et coiffage.", true, "cut-outline"),
        Svc("Dégradé Américain (Fade)", "Coupe", 110, 45, "Dégradé à blanc millimétré (low, mid, taper ou high fade) avec contours ultra précis.", true, "cut-outline"),
        Svc("Taille de Barbe & Serviette Chaude", "Barbe", 70, 30, "Sculpture de la barbe, rasage traditionnel avec serviette chaude, application d'huile nourrissante.", true, "color-wand-outline"),
        Svc("Pack VIP : Coupe + Barbe + Soin", "Combo", 160, 65, "L'expérience complète : coupe personnalisée, soin de barbe complet, serviette chaude et masque visage purifiant.", true, "sparkles-outline"),
        Svc("Soin Visage Black Mask & Vapeur", "Soin", 80, 25, "Bain de vapeur à l'ozone pour ouvrir les pores, masque noir purifiant anti-points noirs et hydratation.", false, "water-outline"),
        Svc("Coloration & Camouflage Barbe", "Barbe", 85, 30, "Camouflage naturel des poils blancs pour une barbe dense, uniforme et rajeunie.", false, "color-palette-outline"),
        Svc("Coupe Enfant (-12 ans)", "Coupe", 60, 25, "Coupe tendance et soignée adaptée aux plus jeunes dans une ambiance détendue.", false, "happy-outline"),
        Svc("Rasage Traditionnel Tête", "Soin", 75, 30, "Rasage complet du crâne au rasoir droit, serviette chaude et baume apaisant.", false, "cut-outline"),
        Svc("Shampoing & Massage Crânien", "Soin", 50, 20, "Shampoing premium suivi d'un massage relaxant du cuir chevelu.", false, "water-outline"),
        Svc("Coupe + Barbe", "Combo", 130, 55, "Coupe personnalisée et taille de barbe avec finitions au rasoir.", true, "sparkles-outline"),
        Svc("Soin Capillaire Kératine", "Soin", 150, 50, "Traitement profond à la kératine pour cheveux nourris, brillants et disciplinés.", false, "sparkles-outline"),
        Svc("Contours & Finitions", "Coupe", 40, 15, "Remise en forme rapide des contours, nuque et pattes entre deux coupes.", false, "cut-outline"),
        Svc("Épilation Nez & Oreilles", "Soin", 30, 10, "Épilation à la cire douce, rapide et soignée.", false, "color-wand-outline"),
        Svc("Coloration Cheveux", "Coupe", 120, 45, "Couleur naturelle ou fantaisie appliquée avec des produits professionnels.", false, "color-palette-outline"),
        Svc("Pack Marié", "Combo", 300, 120, "Coupe, barbe, soin visage et coiffage pour le grand jour.", false, "sparkles-outline"),
    ];

    private static ServiceEntity Svc(string name, string cat, decimal price, int min, string desc, bool popular, string icon) =>
        new() { Id = Guid.NewGuid(), Name = name, Category = cat, Price = price, DurationMinutes = min, Description = desc, Popular = popular, IconName = icon };

    private static BarberEntity Brb(string name, string role, double rating, int reviews, string exp, string spec, string avatar, bool today) =>
        new() { Id = Guid.NewGuid(), Name = name, Role = role, Rating = rating, ReviewCount = reviews, Experience = exp, Specialty = spec, Avatar = avatar, AvailableToday = today };
}
