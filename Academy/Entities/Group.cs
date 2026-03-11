using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Entities;

public class Group
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public int CuratorId { get; set; }
    public Curator Curator { get; set; } = null!;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}