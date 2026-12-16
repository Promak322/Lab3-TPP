using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;
using System.Text.Json;

namespace WebApiTests.StepDefinitions
{
    [Binding]
    public class RandomDogSteps
    {
        private readonly RandomDogApi api = new RandomDogApi();
        private RestResponse response;
        private string imageUrl;

        [Given(@"API RandomDog доступне")]
        public void GivenApiRandomDogAvailable()
        {
            Assert.That(api, Is.Not.Null);
        }

        [When(@"я надсилаю GET запит для отримання випадкового зображення")]
        public async Task WhenISendGetRequest()
        {
            response = await api.GetRandomDog();

            Assert.That(response, Is.Not.Null);

            var json = JsonDocument.Parse(response.Content!);
            imageUrl = json.RootElement.GetProperty("url").GetString()!;
        }

        [Then(@"статус відповіді має бути 200")]
        public void ThenStatusShouldBe200()
        {
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
        }

        [Then(@"відповідь повинна містити посилання на зображення")]
        public void ThenResponseShouldContainImageUrl()
        {
            Assert.That(imageUrl, Is.Not.Null.And.Not.Empty);
            Assert.That(Uri.IsWellFormedUriString(imageUrl, UriKind.Absolute), Is.True);
        }

        [Then(@"посилання повинно вести на файл зображення")]
        public void ThenUrlShouldLeadToImage()
        {
            var extension = Path.GetExtension(new Uri(imageUrl).AbsolutePath)
                .ToLowerInvariant();

            Assert.That(
                new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" },
                Does.Contain(extension)
            );
        }
    }
}