using RestSharp;

namespace WebApiTests
{
    public class RandomDogApi
    {
        private readonly RestClient client =
            new RestClient("https://random.dog");

        public async Task<RestResponse> GetRandomDog()
        {
            var request = new RestRequest("/woof.json", Method.Get);
            request.AddHeader("Accept", "application/json");

            return await client.ExecuteAsync(request);
        }
    }
}