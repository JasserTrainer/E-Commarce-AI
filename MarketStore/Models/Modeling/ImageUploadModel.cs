using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System;
using System.Net.Http.Headers;
using System.Threading.Tasks;

public class ImageUploadModel : PageModel
{
    [BindProperty]
    public IFormFile? PersonImage { get; set; }

    [BindProperty]
    public IFormFile? ShirtImage { get; set; }

    [BindProperty]
    public string? Alpha { get; set; }

    [BindProperty]
    public string? Beta { get; set; }

    public string? ResultImageBase64 { get; set; }

    public void OnGet()
    {
        ViewData["Title"] = "Image Upload";
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ViewData["Title"] = "Image Upload";

        if (PersonImage != null && ShirtImage != null)
        {
            using (var client = new HttpClient())
            {
                using (var formData = new MultipartFormDataContent())
                {
                    var personImageContent = new StreamContent(PersonImage.OpenReadStream());
                    personImageContent.Headers.ContentType = new MediaTypeHeaderValue(PersonImage.ContentType);
                    formData.Add(personImageContent, "person_image", PersonImage.FileName);

                    var shirtImageContent = new StreamContent(ShirtImage.OpenReadStream());
                    shirtImageContent.Headers.ContentType = new MediaTypeHeaderValue(ShirtImage.ContentType);
                    formData.Add(shirtImageContent, "shirt_image", ShirtImage.FileName);

                    formData.Add(new StringContent(Alpha ?? "0.5"), "alpha");
                    formData.Add(new StringContent(Beta ?? "0.5"), "beta");

                    var response = await client.PostAsync("http://localhost:8000/fit-shirt/", formData);
                    if (response.IsSuccessStatusCode)
                    {
                        var imageBytes = await response.Content.ReadAsByteArrayAsync();
                        ResultImageBase64 = Convert.ToBase64String(imageBytes);
                    }
                    else
                    {
                        // Handle failure (e.g., show an error message)
                    }
                }
            }
        }

        return Page();
    }
}
