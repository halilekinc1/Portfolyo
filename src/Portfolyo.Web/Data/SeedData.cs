using Portfolyo.Web.Models;

namespace Portfolyo.Web.Data;

/// <summary>
/// Fills an empty database with placeholder content so the site is not blank on first run.
/// Everything here is meant to be replaced from the admin panel.
/// </summary>
public static class SeedData
{
    public static void Fill(AppDbContext db)
    {
        if (db.Profiles.Any())
        {
            return;
        }

        db.Profiles.Add(new Profile
        {
            FullName = "Ad Soyad",
            Title = "Oyun ve .NET Geliştirici",
            Location = "Şehir, Türkiye",
            Email = "ornek@ornek.com",
            About = "Bu metin örnektir. Kendinizi birkaç cümleyle anlatın: ne yapıyorsunuz, nelerle çalışıyorsunuz, ne arıyorsunuz. Admin panelindeki Profil sayfasından değiştirebilirsiniz.",
            GitHubUrl = "https://github.com/"
        });

        db.Experiences.AddRange(
            new Experience { Title = "Örnek pozisyon", Company = "Örnek kurum", Period = "2025 - Günümüz", Description = "Bu kayıt örnektir. Admin panelinden düzenleyin veya silin.", SortOrder = 1 },
            new Experience { Title = "Örnek pozisyon 2", Company = "Örnek kurum 2", Period = "2023 - 2025", Description = "Bu kayıt örnektir.", SortOrder = 2 });

        db.Educations.Add(new Education { School = "Örnek Üniversite", Department = "Örnek Bölüm", Period = "2022 - 2026", Description = "Bu kayıt örnektir.", SortOrder = 1 });

        string[] skills = ["C#", "ASP.NET Core", "Entity Framework Core", "SQL", "Windows Forms", "Unity", "Git"];
        db.Skills.AddRange(skills.Select((name, i) => new Skill { Name = name, SortOrder = i + 1 }));

        db.Hobbies.AddRange(
            new Hobby { Description = "Oyun geliştirme", SortOrder = 1 },
            new Hobby { Description = "Örnek hobi: admin panelinden değiştirin.", SortOrder = 2 });

        db.Conferences.Add(new Conference { Name = "Örnek sertifika veya konferans", Period = "2025", SortOrder = 1 });

        db.SaveChanges();
    }
}
