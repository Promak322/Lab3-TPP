
using NUnit.Framework;
using TechTalk.SpecFlow;
using WebApiTests.Models;
using WebApiTests.Services;
using System.Threading.Tasks;

namespace WebApiTests.StepDefinitions
{
    [Binding]
    public class BookingSteps
    {
        private readonly BookingApi api = new BookingApi();

        private string token;
        private int bookingId;
        private Booking booking;

        // Перевіряємо доступність API та отримуємо токен
        [Given(@"API сервіс Restful Booker доступний")]
        public async Task GivenApiAvailable()
        {
            token = await api.GetToken();

            Assert.That(token, Is.Not.Null.And.Not.Empty);
        }

        // Створюємо нове бронювання
        [When(@"створюю нове бронювання")]
        public async Task WhenCreateBooking()
        {
            booking = new Booking
            {
                Firstname = "Ivan",
                Lastname = "Petrenko",
                Totalprice = 150,
                Depositpaid = true,
                Bookingdates = new BookingDates
                {
                    Checkin = "2026-12-01",
                    Checkout = "2026-12-05"
                },
                Additionalneeds = "Breakfast"
            };

            bookingId = await api.CreateBooking(booking);
        }

        // Перевіряємо створення бронювання
        [Then(@"бронювання успішно створено")]
        public void ThenBookingCreated()
        {
            Assert.That(bookingId, Is.GreaterThan(0));
        }

        // Отримуємо створене бронювання
        [When(@"отримую створене бронювання")]
        public async Task WhenGetBooking()
        {
            booking = await api.GetBooking(bookingId);
        }

        // Перевіряємо отримані дані
        [Then(@"дані бронювання відповідають створеним")]
        public void ThenBookingDataCorrect()
        {
            Assert.That(booking.Firstname, Is.EqualTo("Ivan"));
            Assert.That(booking.Lastname, Is.EqualTo("Petrenko"));
        }

        // Повністю оновлюємо бронювання
        [When(@"повністю оновлюю бронювання")]
        public async Task WhenUpdateBooking()
        {
            booking.Firstname = "Petro";
            booking.Lastname = "Ivanenko";
            booking.Totalprice = 200;

            await api.UpdateBooking(bookingId, token, booking);
        }

        // Перевіряємо повне оновлення
        [Then(@"дані бронювання успішно оновлено")]
        public async Task ThenBookingUpdated()
        {
            booking = await api.GetBooking(bookingId);

            Assert.That(booking.Firstname, Is.EqualTo("Petro"));
            Assert.That(booking.Lastname, Is.EqualTo("Ivanenko"));
            Assert.That(booking.Totalprice, Is.EqualTo(200));
        }

        // Частково оновлюємо бронювання
        [When(@"частково оновлюю бронювання")]
        public async Task WhenPartialUpdateBooking()
        {
            await api.PartialUpdateBooking(
                bookingId,
                token,
                new { additionalneeds = "Lunch" }
            );
        }

        // Перевіряємо часткове оновлення
        [Then(@"часткові зміни успішно збережено")]
        public async Task ThenPartialUpdateSaved()
        {
            booking = await api.GetBooking(bookingId);

            Assert.That(booking.Additionalneeds, Is.EqualTo("Lunch"));
        }

        // Видаляємо бронювання
        [When(@"видаляю бронювання")]
        public async Task WhenDeleteBooking()
        {
            await api.DeleteBooking(bookingId, token);
        }

        // Перевіряємо видалення бронювання
        [Then(@"бронювання успішно видалено")]
        public async Task ThenBookingDeleted()
        {
            var isDeleted = await api.IsBookingDeleted(bookingId);

            Assert.That(isDeleted, Is.True);
        }
    }
}
