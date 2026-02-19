using System.ComponentModel.DataAnnotations.Schema;
using NpgsqlTypes;

namespace BulletPointManager;

public class BulletPoint
{
    public int Id { get; set; }
    public string Statement { get; set; }

    [Column(TypeName = "tsvector")]
    public NpgsqlTsVector SearchVector { get; set; }

}