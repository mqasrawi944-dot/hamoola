using Hamoola.Data;
using Hamoola.Models;
using Hamoola.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hamoola.Controllers;

[Authorize]
public class FilesController(AppDbContext db, FileStorage files) : BaseController
{
    /// <summary>الوثيقة بيشوفها صاحبها أو المدير بس.</summary>
    [HttpGet("/Files/{id:int}"), ResponseCache(NoStore = true, Duration = 0)]
    public async Task<IActionResult> Get(int id)
    {
        var d = await db.Documents.FindAsync(id);
        if (d is null || (d.UserId != UserId && !User.IsInRole(Roles.Owner))) return NotFound();
        var path = files.FullPath(d.StoredName);
        return System.IO.File.Exists(path) ? PhysicalFile(path, d.ContentType) : NotFound();
    }
}
