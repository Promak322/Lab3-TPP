
using RestSharp;
using WebApiTests.Models;
using System.Threading.Tasks;
using System.Text.Json;

namespace WebApiTests.Services
{
    public class BookingApi
    {
        private readonly RestClient client;

        public BookingApi()
        {
            // Створюємо клієнт для роботи з Restful Booker API
            client = new RestClient("https://restful-booker.herokuapp.com");
        }

        // Отримуємо токен авторизації
        public async Task<string> GetToken()
        {
            var request = new RestRequest("auth", Method.Post);

            request.AddJsonBody(new
            {
                username = "admin",
                password = "password123"
            });

            var response = await client.ExecuteAsync(request);

            var result = JsonDocument.Parse(response.Content);
            return result.RootElement.GetProperty("token").GetString();
        }

        // Створюємо нове бронювання
        public async Task<int> CreateBooking(Booking booking)
        {
            var request = new RestRequest("booking", Method.Post);

            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(booking);

            var response = await client.ExecuteAsync(request);

            request.AddHeader("Accept", "application/json");
            request.AddHeader("Content-Type", "application/json");

            if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Content))
            {
                throw new Exception(
                    $"Помилка створення бронювання. " +
                    $"Статус: {response.StatusCode}. " +
                    $"Відповідь сервера: {response.Content}");
            }

            var result = JsonDocument.Parse(response.Content);
            return result.RootElement.GetProperty("bookingid").GetInt32();
        }

           

        // Повністю оновлюємо бронювання
        public async Task UpdateBooking(int id, string token, Booking booking)
        {
            var request = new RestRequest($"booking/{id}", Method.Put);
            request.AddHeader("Cookie", $"token={token}");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(booking);

            await client.ExecuteAsync(request);
        }

        // Частково оновлюємо бронювання
        public async Task PartialUpdateBooking(int id, string token, object changes)
        {
            var request = new RestRequest($"booking/{id}", Method.Patch);
            request.AddHeader("Cookie", $"token={token}");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(changes);

            await client.ExecuteAsync(request);
        }

        // Видаляємо бронювання
        public async Task DeleteBooking(int id, string token)
        {
            var request = new RestRequest($"booking/{id}", Method.Delete);
            request.AddHeader("Cookie", $"token={token}");

            await client.ExecuteAsync(request);
        }

        public async Task<Booking> GetBooking(int bookingId)
        {
            var request = new RestRequest($"booking/{bookingId}", Method.Get);

            request.AddHeader("Accept", "application/json");

            var response = await client.ExecuteAsync(request);

            if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Content))
            {
                throw new Exception(
                    $"Помилка отримання бронювання. " +
                    $"Статус: {response.StatusCode}. " +
                    $"Відповідь: {response.Content}");
            }

            return JsonSerializer.Deserialize<Booking>(response.Content);
        }
        // Перевіряємо, чи бронювання видалене
        public async Task<bool> IsBookingDeleted(int bookingId)
        {
            var request = new RestRequest($"booking/{bookingId}", Method.Get);

            var response = await client.ExecuteAsync(request);

            return response.StatusCode == System.Net.HttpStatusCode.NotFound;
        }
    }
}
