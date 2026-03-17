using System.ComponentModel.DataAnnotations; //Como se agg automaticamente ??? 

namespace AppWebBiblioteca.Models
{
    public class User //Clase usuario para la seguridad 
    {
        [Key]
        [Required(ErrorMessage ="No se permite el Email en blanco")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage="No se permite en blanco")]
        [DataType(DataType.Text)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Debe digitar el Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        
        public DateTime CreateDate { get; set; }

        public char status { get; set; }

    }//Cierre Class
}//Cierre Namespace
