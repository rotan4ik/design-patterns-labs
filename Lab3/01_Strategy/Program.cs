using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

// Новый способ: 1) создайте наследник PaymentStrategy; 2) внедрите нужный шлюз;
// 3) передайте стратегию в Order.Use; 4) проверьте успех и ошибки тестовым шлюзом.
bool liveTest = args.Contains("--sber-sandbox");
using var client = liveTest
    ? new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
    : new HttpClient(new FakeSberHandler());
var sber = new SberbankOnline(new SberSandboxGateway(client,
    liveTest ? Required("SBER_SANDBOX_USER") : "demo",
    liveTest ? Required("SBER_SANDBOX_PASSWORD") : "demo",
    liveTest ? Required("SBER_SANDBOX_RETURN_URL") : "https://example.test/return"));
var demo = new DemoGateway();
var order = new Order(1500m, new Card(demo));
PaymentStrategy[] strategies = liveTest ? [sber] : [new Card(demo), new PayPal(demo),
    new Cash(), new TransferOnDelivery(), sber];

foreach (var strategy in strategies)
{
    order.Use(strategy);
    Console.WriteLine(await order.PayAsync());
}

static string Required(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
    ? value : throw new InvalidOperationException($"Для песочницы задайте переменную {name}.");

abstract class PaymentStrategy
{
    public abstract Task<string> ProcessPayment(decimal amount);
}
interface IPaymentGateway
{
    Task<string> RegisterAsync(string provider, decimal amount);
}
sealed class DemoGateway : IPaymentGateway
{
    public Task<string> RegisterAsync(string provider, decimal amount) =>
        Task.FromResult($"{provider}: {amount} руб. (имитация)");
}
sealed class Card(IPaymentGateway gateway) : PaymentStrategy
{
    public override Task<string> ProcessPayment(decimal amount) => gateway.RegisterAsync("Карта", amount);
}
sealed class PayPal(IPaymentGateway gateway) : PaymentStrategy
{
    public override Task<string> ProcessPayment(decimal amount) => gateway.RegisterAsync("PayPal", amount);
}
sealed class Cash : PaymentStrategy
{
    public override Task<string> ProcessPayment(decimal amount) =>
        Task.FromResult($"К оплате наличными при получении: {amount} руб.");
}
sealed class TransferOnDelivery : PaymentStrategy
{
    public override Task<string> ProcessPayment(decimal amount) =>
        Task.FromResult($"К переводу при получении: {amount} руб.");
}
sealed class SberbankOnline(IPaymentGateway gateway) : PaymentStrategy
{
    public override Task<string> ProcessPayment(decimal amount) =>
        gateway.RegisterAsync("Сбербанк Онлайн", amount);
}
sealed class Order(decimal amount, PaymentStrategy strategy)
{
    public void Use(PaymentStrategy replacement) =>
        strategy = replacement ?? throw new ArgumentNullException(nameof(replacement));
    public Task<string> PayAsync() => amount > 0 ? strategy.ProcessPayment(amount)
        : throw new InvalidOperationException("Сумма должна быть положительной.");
}

sealed class SberSandboxGateway(HttpClient client, string user, string password, string returnUrl) : IPaymentGateway
{
    // Только тестовый эндпоинт. Регистрация заказа не означает, что он оплачен.
    // https://developers.sber.ru/docs/ru/sberpay-sdk/signup/sign-up-ecom
    private static readonly Uri Endpoint = new("https://ecomift.sberbank.ru/ecomm/gw/partner/api/v1/register.do");

    public async Task<string> RegisterAsync(string provider, decimal amount)
    {
        if (!Uri.TryCreate(returnUrl, UriKind.Absolute, out var callback) || callback.Scheme != "https")
            throw new InvalidOperationException("Нужен HTTPS-адрес возврата.");
        var kopeks = checked((long)decimal.Round(amount * 100, 0, MidpointRounding.AwayFromZero));
        if (kopeks <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        using var response = await client.PostAsJsonAsync(Endpoint, new {
            userName = user, password, orderNumber = Guid.NewGuid().ToString("N"),
            amount = kopeks, currency = "643", returnUrl
        });
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStreamAsync());
        var result = json.RootElement;
        if (result.TryGetProperty("errorCode", out var error) && error.ToString() != "0")
            throw new InvalidOperationException($"Шлюз отклонил регистрацию (код {error}).");
        if (!result.TryGetProperty("orderId", out var id) ||
            !result.TryGetProperty("formUrl", out var form) ||
            !Uri.TryCreate(form.GetString(), UriKind.Absolute, out var paymentPage) ||
            paymentPage.Scheme != "https")
            throw new InvalidOperationException("Шлюз не вернул данные зарегистрированного заказа.");
        return $"{provider}: заказ {id} зарегистрирован в тестовом шлюзе, ещё не оплачен. {paymentPage}";
    }
}

sealed class FakeSberHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        using var json = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(token));
        if (request.Method != HttpMethod.Post || request.RequestUri?.Host != "ecomift.sberbank.ru"
            || json.RootElement.GetProperty("amount").GetInt64() != 150000
            || !json.RootElement.TryGetProperty("orderNumber", out _))
            throw new InvalidOperationException("Тестовый запрос к шлюзу сформирован неверно.");
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { orderId = "demo-001", formUrl = "https://example.test/payment/demo-001" })
        };
    }
}