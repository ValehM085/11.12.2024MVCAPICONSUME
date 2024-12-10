using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using PB102_Consume.Areas.Admin.ViewModels.Cities;
using PB102_Consume.Areas.Admin.ViewModels.Countries;
using System.Text;

namespace PB102_Consume.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CityController : Controller
    {
        private readonly string BaseURl = "https://localhost:7001";
        public async Task<IActionResult> Index()
        {
            IEnumerable<CityVM> cities = null;
            using (var httpClient = new HttpClient())
            { 
                using (var response = await httpClient.GetAsync($"{BaseURl}/api/City/GetAll"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    cities = JsonConvert.DeserializeObject<IEnumerable<CityVM>>(apiResponse);
                }
            }
            return View(cities);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new CityCreateVM();

            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetStringAsync($"{BaseURl}/api/country/getall");
                var countries = JsonConvert.DeserializeObject<List<CountryVM>>(response);

                viewModel.Countries = countries.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();
            }

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CityCreateVM request)
        {
            if (!ModelState.IsValid)
            {
                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetStringAsync($"{BaseURl}/api/country/getall");
                    var countries = JsonConvert.DeserializeObject<List<CountryVM>>(response);
                    request.Countries = countries.Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList();
                }

                return View(request);
            }

            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PostAsync($"{BaseURl}/api/city/create", content))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.DeleteAsync($"{BaseURl}/api/city/delete/" + id))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            CityEditVM viewModel = new CityEditVM();

            using (var httpClient = new HttpClient())
            {
                var cityResponse = await httpClient.GetStringAsync($"{BaseURl}/api/city/getbyid/" + id);
                var city = JsonConvert.DeserializeObject<CityVM>(cityResponse);

                var countryResponse = await httpClient.GetStringAsync($"{BaseURl}/api/country/getall");
                var countries = JsonConvert.DeserializeObject<List<CountryVM>>(countryResponse);

                viewModel.Id = city.Id;
                viewModel.Name = city.Name;
                viewModel.Countries = countries.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                }).ToList();
            }

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CityEditVM request)
        {
            if (!ModelState.IsValid)
            {
                using (var httpClient = new HttpClient())
                {
                    var countryResponse = await httpClient.GetStringAsync($"{BaseURl}/api/country/getall");
                    var countries = JsonConvert.DeserializeObject<List<CountryVM>>(countryResponse);
                    request.Countries = countries.Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList();
                }

                return View(request);
            }

            using (var httpClient = new HttpClient())
            {
                StringContent content = new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json");

                using (var response = await httpClient.PutAsync($"{BaseURl}/api/city/edit/{id}", content))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        ModelState.AddModelError(string.Empty, "API error: Failed to update city.");
                        return View(request);
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            CityVM city = null;
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{BaseURl}/api/city/getbyid/" + id))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    city = JsonConvert.DeserializeObject<CityVM>(apiResponse);
                }
            }

            return View(city);
        }
    }
}
