using System.ComponentModel.DataAnnotations;

namespace Portfolyo.Web.Models;

public interface IEntity
{
    int Id { get; set; }
}

public class Profile : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad gerekli."), StringLength(80), Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = "";

    [StringLength(120), Display(Name = "Unvan")]
    public string? Title { get; set; }

    [StringLength(120), Display(Name = "Konum")]
    public string? Location { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin."), StringLength(120), Display(Name = "E-posta")]
    public string? Email { get; set; }

    [StringLength(2000), Display(Name = "Hakkımda")]
    public string? About { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin."), StringLength(200), Display(Name = "GitHub adresi")]
    public string? GitHubUrl { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin."), StringLength(200), Display(Name = "LinkedIn adresi")]
    public string? LinkedInUrl { get; set; }

    public string? PhotoPath { get; set; }
}

public class Experience : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Pozisyon gerekli."), StringLength(100), Display(Name = "Pozisyon")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Kurum gerekli."), StringLength(100), Display(Name = "Kurum")]
    public string Company { get; set; } = "";

    [StringLength(1000), Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Tarih gerekli."), StringLength(50), Display(Name = "Tarih")]
    public string Period { get; set; } = "";

    [Display(Name = "Sıra")]
    public int SortOrder { get; set; }
}

public class Education : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Okul gerekli."), StringLength(100), Display(Name = "Okul")]
    public string School { get; set; } = "";

    [StringLength(100), Display(Name = "Bölüm")]
    public string? Department { get; set; }

    [StringLength(500), Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Tarih gerekli."), StringLength(50), Display(Name = "Tarih")]
    public string Period { get; set; } = "";

    [Display(Name = "Sıra")]
    public int SortOrder { get; set; }
}

public class Skill : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Yetenek adı gerekli."), StringLength(50), Display(Name = "Yetenek")]
    public string Name { get; set; } = "";

    [Display(Name = "Sıra")]
    public int SortOrder { get; set; }
}

public class Hobby : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Açıklama gerekli."), StringLength(500), Display(Name = "Hobi")]
    public string Description { get; set; } = "";

    [Display(Name = "Sıra")]
    public int SortOrder { get; set; }
}

public class Conference : IEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad gerekli."), StringLength(150), Display(Name = "Konferans / sertifika")]
    public string Name { get; set; } = "";

    [StringLength(50), Display(Name = "Tarih")]
    public string? Period { get; set; }

    [Display(Name = "Sıra")]
    public int SortOrder { get; set; }
}

public class HomeViewModel
{
    public Profile Profile { get; set; } = new();
    public List<Experience> Experiences { get; set; } = [];
    public List<Education> Educations { get; set; } = [];
    public List<Skill> Skills { get; set; } = [];
    public List<Hobby> Hobbies { get; set; } = [];
    public List<Conference> Conferences { get; set; } = [];
}
