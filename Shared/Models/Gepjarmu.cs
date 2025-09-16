using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using global::FlottaMonitor.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace FlottaMonitor.Shared.Models
{
    public class Gepjarmu
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A rendszám megadása kötelező")]
        [StringLength(10, ErrorMessage = "A rendszám maximum 10 karakter lehet")]
        public string Rendszam { get; set; } = string.Empty;

        [Required(ErrorMessage = "A típus megadása kötelező")]
        public string Tipus { get; set; } = string.Empty; // e.g., "Dózer", "Teherautó"

        [Required]
        public Allapot Allapot { get; set; } = Allapot.Uzemkepes;

        public DateTime BeszerzesDatuma { get; set; } = DateTime.Now;

        public DateTime UtolsoSzerviz { get; set; } = DateTime.Now;

        public string? Megjegyzes { get; set; } = string.Empty;
    }
}
