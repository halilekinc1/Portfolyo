namespace Portfolyo.Web.Areas.Admin;

public static class SectionNames
{
    public static string For(string? controller) => controller switch
    {
        "Experience" => "Deneyimler",
        "Education" => "Eğitim",
        "Skill" => "Yetenekler",
        "Hobby" => "Hobiler",
        "Conference" => "Konferanslar",
        _ => controller ?? ""
    };
}
