using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioIndivi19795333
{
   
    public class Rectangulo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; } // Clave Primaria para la DB

        public double Base { get; set; }
        public double Altura { get; set; }

        // Propiedades calculadas: deben ser ignoradas por SQLite.NET
        [Ignore] 
        public double Superficie => Base * Altura;

        [Ignore] 
        public double Perimetro => 2 * (Base + Altura);

        // Propiedad para el Binding en el ListView
        [Ignore] // el Ignorar para que no intente crear columna en DB
        public string Descripcion
        {
            get
            {
                return $"ID: {Id} --- Superficie: {Superficie:F2} --- Perimeto: {Perimetro:F2}";
              
            }
        }
    }
}
