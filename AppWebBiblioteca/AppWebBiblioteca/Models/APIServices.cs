namespace AppWebBiblioteca.Models
{
	public class APIServices
	{

		public HttpClient StartAPIBiblioteca()
		{
			//Object para manejar la referencia con la API
			HttpClient client = new HttpClient();
			
			//Direccion base donde está publicada la API 
			client.BaseAddress = new Uri("http://apibibliotecaprof.somee.com/");

			//Se retorna el Object
			return client;
		}

	}
}
