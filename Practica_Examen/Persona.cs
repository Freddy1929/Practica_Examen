using System;
// ... (otros usings)

namespace Practica_Examen
{
    public class Persona
    {
        // EF Core usará esto como Primary Key
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;

        public Persona() { }
    }
}