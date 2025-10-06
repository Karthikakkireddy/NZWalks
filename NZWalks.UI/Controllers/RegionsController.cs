using Microsoft.AspNetCore.Mvc;
using NZWalks.UI.Models;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace NZWalks.UI.Controllers
{
    public class RegionsController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

       
        public RegionsController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<RegionsDTO> response = new List<RegionsDTO>();
            try
            {
                var client = httpClientFactory.CreateClient();
                var httpResponseMessage = await client.GetAsync("http://localhost:5129/api/Regions");
                httpResponseMessage.EnsureSuccessStatusCode();
                response.AddRange(await httpResponseMessage.Content.ReadFromJsonAsync<IEnumerable<RegionsDTO>>());
            }
            catch (Exception)
            {

                throw;
            }
            return View(response);
        }

        [HttpGet]
        public IActionResult Add() 
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Add(AddRegionVIewModel model)
        {
            var client = httpClientFactory.CreateClient();
            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri("http://localhost:5129/api/Regions"),
                Content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")
            };
            var httpResponseMessage =  await client.SendAsync(httpRequestMessage);

            httpResponseMessage.EnsureSuccessStatusCode();

            var response = await httpResponseMessage.Content.ReadFromJsonAsync<RegionsDTO>();

            if (response != null) 
            {
                return RedirectToAction("Index", "Regions");
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var client = httpClientFactory.CreateClient();

            var response =  await client.GetFromJsonAsync<RegionsDTO>($"http://localhost:5129/api/Regions/{id.ToString()}");
            if (response != null) 
            {
                return View(response);
            }
             
            return View(); 
        }

        [HttpPost]
        public async Task<IActionResult> Edit(RegionsDTO regionsDTO)
        {
            var client = httpClientFactory.CreateClient();

            var httpRequestMessage = new HttpRequestMessage()
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri($"http://localhost:5129/api/Regions/{regionsDTO.Id}"),
                Content = new StringContent(JsonSerializer.Serialize(regionsDTO), Encoding.UTF8, "application/json")
            };


            var httpResponseMessage =  await client.SendAsync(httpRequestMessage);

            httpResponseMessage.EnsureSuccessStatusCode();

            var response = await httpResponseMessage.Content.ReadFromJsonAsync<RegionsDTO>();

            if (response != null) 
            {
                return RedirectToAction("Edit", "Regions");
            }
            return View();
        }

    }
}
