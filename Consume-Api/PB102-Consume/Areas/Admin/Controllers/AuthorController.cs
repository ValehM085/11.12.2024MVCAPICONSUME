using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PB102_Consume.Areas.Admin.ViewModels.Author;
using PB102_Consume.Areas.Admin.ViewModels.BookAuthor;
using PB102_Consume.Areas.Admin.ViewModels.Books;

namespace PB102_Consume.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AuthorController : Controller
    {
        private readonly string BaseURl = "https://localhost:7001";
        public async Task<IActionResult> Index()
        {

            IEnumerable<AuthorVM> authors = null;
            using (var httpClient = new HttpClient())
            {

                using (var response = await httpClient.GetAsync($"{BaseURl}/api/Author/GetAll"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    authors = JsonConvert.DeserializeObject<IEnumerable<AuthorVM>>(apiResponse);
                }
            }
            return View(authors);
        }
        [HttpGet]
        public async Task<IActionResult> AddBookToAuthor(int authorId)
        {
            AuthorVM author = null;
            ICollection<BookVM> books = null;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{BaseURl}/api/Author/getbyid/{authorId}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    author = JsonConvert.DeserializeObject<AuthorVM>(apiResponse);
                }
            }

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{BaseURl}/api/book/getall"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    books = JsonConvert.DeserializeObject<ICollection<BookVM>>(apiResponse);
                }
            }

            var viewObject = new BookAuthorVM
            {
                Author = author,
                Books = books
            };

            return View(viewObject);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBookToAuthor(int authorId,BookAuthorVM request)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{BaseURl}/api/author/AddBookToAuthor/{authorId}/{request.SelectedBookId}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            AuthorVM author = null;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{BaseURl}/api/author/GetById/{id}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    author = JsonConvert.DeserializeObject<AuthorVM>(apiResponse);
                }
            }
            return View(author);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.DeleteAsync($"{BaseURl}/api/author/delete/{id}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuthorCreateVM request)
        {
            using (var httpClient = new HttpClient())
            {
                var formData = new MultipartFormDataContent();

                formData.Add(new StringContent(request.Name), "Name");
                formData.Add(new StringContent(request.Surname), "Surname");
                formData.Add(new StringContent(request.Age.ToString()), "Age");

                if (request.UploadImage != null)
                {
                    var stream = request.UploadImage.OpenReadStream();
                    var fileContent = new StreamContent(stream);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(request.UploadImage.ContentType);
                    formData.Add(fileContent, "UploadImage", request.UploadImage.FileName);
                }

                using (var response = await httpClient.PostAsync($"{BaseURl}/api/author/create", formData))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                }
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            AuthorEditVM author = null;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{BaseURl}/api/author/GetById/{id}"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    author = JsonConvert.DeserializeObject<AuthorEditVM>(apiResponse);
                }
            }
            return View(author);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AuthorEditVM request)
        {
            using (var httpClient = new HttpClient())
            {
                var formData = new MultipartFormDataContent();

                formData.Add(new StringContent(request.Name), "Name");
                formData.Add(new StringContent(request.Surname), "Surname");
                formData.Add(new StringContent(request.Age.ToString()), "Age");

                if (request.UploadImage != null)
                {
                    var stream = request.UploadImage.OpenReadStream();
                    var fileContent = new StreamContent(stream);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(request.UploadImage.ContentType);
                    formData.Add(fileContent, "UploadImage", request.UploadImage.FileName);
                }

                using (var response = await httpClient.PutAsync($"{BaseURl}/api/author/edit/{id}", formData))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
