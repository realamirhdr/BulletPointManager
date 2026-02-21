using System.ComponentModel.DataAnnotations.Schema;
using NpgsqlTypes;

namespace BulletPointManager.Models;

public class BulletPoint
{
    public int Id { get; set; }
    public string Statement { get; set; }
    public string NormalizedStatement { get; set; }
    [Column(TypeName = "tsvector")]
    public NpgsqlTsVector SearchVector { get; set; }

}