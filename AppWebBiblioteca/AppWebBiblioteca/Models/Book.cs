using System.ComponentModel.DataAnnotations;

namespace AppWebBiblioteca.Models
{
	public class Book
	{
        [Key]
        public int ISBN { get; set; }

		public string Titulo { get; set; }

  
        public decimal Precio { get; set; }

 
        public decimal Impuesto { get; set; }

        public string Editorial { get; set; }

        public string Foto { get; set; }

        public DateTime FechaRegistro { get; set; }

        public char Estado { get; set; }
    }
}
