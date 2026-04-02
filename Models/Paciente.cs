using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEFTER_app.Models
{
    internal class Paciente
    {
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public String Dni { get; set; } = string.Empty;
        public bool Sexo { get; set; } = false; /// 0: Femenino, 1: Masculino
        public DateTime FechaNacimiento { get; set; } = DateTime.MinValue;
        public int Edad { get; set; } = 0;
        public string Hcl { get; set; } = string.Empty;
        public float Peso { get; set; } = 0;
        public float Talla { get; set; } = 0;
    }
}
