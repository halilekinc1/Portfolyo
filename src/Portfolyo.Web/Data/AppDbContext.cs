using Microsoft.EntityFrameworkCore;
using Portfolyo.Web.Models;

namespace Portfolyo.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<Education> Educations => Set<Education>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Hobby> Hobbies => Set<Hobby>();
    public DbSet<Conference> Conferences => Set<Conference>();
}
