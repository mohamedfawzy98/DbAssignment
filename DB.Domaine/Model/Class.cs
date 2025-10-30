using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Domaine.Model
{
    public class Class : IEntity
    {
        public string Name { get; set; } = null!;
        public string Teatcher { get; set; } = null!;
        public string? Description { get; set; }
        public int Id { get; set; }
    }
}
