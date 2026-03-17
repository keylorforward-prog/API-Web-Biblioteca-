using Microsoft.AspNetCore.Mvc;
//referencia capa modelo
using AppWebBiblioteca.Models;

//referencia package Newtonsoft
using Newtonsoft;
using Newtonsoft.Json;


namespace AppWebBiblioteca.Controllers
{
	public class BooksController : Controller
	{
		private APIServices aPI = null;
		private HttpClient _client = null;

		/// <summary>
		/// Constructor por omision del controller
		/// </summary>
        public BooksController()
        {
			//Se crea la instancia con la referencia de la API
				aPI = new APIServices();

			//Se inicia el protocolo HttpClient
			_client = aPI.StartAPIBiblioteca();
        }

		[HttpGet]
        public IActionResult Index()
		{
			//Variable para almacenar toda la información de libros
			List<Book> listado = new List<Book>();

			//Se utiliza el endpoint publico en la API
			HttpResponseMessage response = _client.GetAsync("Libros/List").Result;

			//Se verifica si la respuesta del endpoint es correcta
			if (response.IsSuccessStatusCode)
			{
				//Se realiza la lectura de datos en formato JSON
				var result = response.Content.ReadAsStringAsync().Result;

				//Convertir los datos en una lista de objetos
				listado = JsonConvert.DeserializeObject<List<Book>>(result);
			}
			 //se retorna la view con los datos de todos los libros
			return View( listado );
		}


		//Programación del miércoles, 05 -11-2025 hora 19.13
		//Método encargado de almacenar un libro
		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([Bind]Book temp)
		{
			try
			{    //se consume el EndPoint para guardar se envia el object con la información
				HttpResponseMessage httpResponse = 
					await _client.PutAsJsonAsync<Book>("/Libros/Save", temp);
				
				//Se verifica que la transacción es correcta
				if (httpResponse.IsSuccessStatusCode)
				{
					return RedirectToAction("Index");
				}
				else
				
					return View(temp);
				}
			catch (Exception ex)
			{
			 return View(temp);
			}
		}

		//Métodos encargados para eliminar los datos de un libro especifico
		[HttpGet]
		public IActionResult Delete(int ID)
		{
			//se busca el libro a eliminar
			Book aux = SearchID(ID);
			return View(aux);//se envia el object con los datos al front-end
		}


		public Book  SearchID(int pISBN)
		{
			try
			{
				Book temp = null; //almacenar los datos del libro
				//EndPoint para buscar los datos
				HttpResponseMessage httpResponse =  _client.GetAsync($"/Libros/Search?pISBN={pISBN}").Result;
				//Se verifica si la respuesta es correcta
				if (httpResponse.IsSuccessStatusCode)
				{
					//se realiza la lectura de los datos en la API Web
					var result = httpResponse.Content.ReadAsStringAsync().Result;

					//Se convertir los datos en un object
					temp = JsonConvert.DeserializeObject<Book>(result);
				}
				return temp;  //se retorna el object 
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		[HttpPost] //enviar datos al back-end
		[ActionName("Delete")] //El nombre del método
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Deleted(int id)
		{
			HttpResponseMessage httpResponse = await _client.DeleteAsync($"/Libros/Delete?pISBN={id}");

			return RedirectToAction("Index");
	   }


		///Programación del día 13-11-2025 19.20
		[HttpGet]
		public  IActionResult Details(int id)
		{
			//Variable de tipo object para almacenar los datos
			Book temp = null;

			HttpResponseMessage httpResponse =  _client.GetAsync($"/Libros/Search?pISBN={id}").Result;

			if (httpResponse.IsSuccessStatusCode)
			{
				//Lectura de datos en formato JSON en string
				var result = httpResponse.Content.ReadAsStringAsync().Result;

				//Convertir los datos en un objetc
				temp = JsonConvert.DeserializeObject<Book>(result);
			}
			return View(temp);
		}

		//Métodos para el proceso de modificar
		[HttpGet]
		public  IActionResult Edit(int id)
		{
			Book temp = null;

			HttpResponseMessage responseMessage = _client.GetAsync($"/Libros/Search?pISBN={id}").Result;

			//Code 201 Response (todo correcto)
			if (responseMessage.IsSuccessStatusCode)
			{
				//Lectura de datos en formato JSON
				var result = responseMessage.Content.ReadAsStringAsync().Result;

				temp = JsonConvert.DeserializeObject<Book>(result);
			}

			return View(temp);
		}

		[HttpPost]
		public async Task<IActionResult> Edit([Bind]Book temp)
		{    //se utiliza el método modificar publico en la API
			HttpResponseMessage responseMessage = await _client.PostAsJsonAsync<Book>("/Libros/Update", temp);

			//Se revisa que todo fue correcto
			if (responseMessage.IsSuccessStatusCode)
			{   //Se redirección a la view de listado libros
				return RedirectToAction("Index");
			}
			else
			{    //En caso que no se logró se ubica nuevamente al usuario dentro del formulario modificar
				return View(temp);
			}
		}

	}//cierre controller 
} //cierre namespaces
