using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Data;

public static class QueryExtensions
{
    /// <summary>Usuarios que tienen el rol indicado, como consulta traducible a SQL.</summary>
    public static IQueryable<ApplicationUser> UsersInRole(this AppDbContext db, string role) =>
        from u in db.Users
        where (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where r.Name == role select ur.UserId).Contains(u.Id)
        select u;
}
