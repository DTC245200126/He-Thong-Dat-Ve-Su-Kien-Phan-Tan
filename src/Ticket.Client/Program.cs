
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Encodings.Web;

using var http = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5100")
};

var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== HE THONG DAT VE SU KIEN =====");
    Console.WriteLine("1. Xem danh sach su kien");
    Console.WriteLine("2. Xem chi tiet su kien");
    Console.WriteLine("3. Dat ve su kien");
    Console.WriteLine("4. Kiem tra trang thai dat ve");
    Console.WriteLine("5. Xem lich su dat ve");
    Console.WriteLine("6. Thoat");
    Console.Write("Chon chuc nang: ");

    var choice = Console.ReadLine();

    if (choice == "6")
    {
        Console.WriteLine("Tam biet!");
        break;
    }

    try
    {
        switch (choice)
        {
            case "1":
                await ShowResponse("/events");
                break;

            case "2":
                Console.Write("Nhap ID su kien: ");
                if (int.TryParse(Console.ReadLine(), out int eventId) && eventId > 0)
                    await ShowResponse($"/events/{eventId}");
                else
                    Console.WriteLine("ID su kien khong hop le.");
                break;

            case "3":
                await CreateBooking();
                break;

            case "4":
                Console.Write("Nhap ID don dat ve: ");
                if (int.TryParse(Console.ReadLine(), out int bookingId) && bookingId > 0)
                    await ShowResponse($"/bookings/{bookingId}");
                else
                    Console.WriteLine("ID don dat ve khong hop le.");
                break;

            case "5":
                Console.Write("Nhap ID nguoi dung: ");
                if (int.TryParse(Console.ReadLine(), out int userId) && userId > 0)
                    await ShowResponse($"/users/{userId}/bookings");
                else
                    Console.WriteLine("ID nguoi dung khong hop le.");
                break;

            default:
                Console.WriteLine("Vui long chon tu 1 den 6.");
                break;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Loi ket noi API: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Co loi xay ra: {ex.Message}");
    }
}

async Task ShowResponse(string endpoint)
{
    using var response = await http.GetAsync(endpoint);

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"API tra ve loi: {(int)response.StatusCode}");
        return;
    }

    var json = await response.Content.ReadAsStringAsync();
    PrintJson(json);
}

async Task CreateBooking()
{
    Console.Write("Nhap ID su kien: ");
    if (!int.TryParse(Console.ReadLine(), out int eventId) || eventId <= 0)
    {
        Console.WriteLine("ID su kien khong hop le.");
        return;
    }

    Console.Write("Nhap ID nguoi dung: ");
    if (!int.TryParse(Console.ReadLine(), out int userId) || userId <= 0)
    {
        Console.WriteLine("ID nguoi dung khong hop le.");
        return;
    }

    Console.Write("Nhap so luong ve: ");
    if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
    {
        Console.WriteLine("So luong ve phai lon hon 0.");
        return;
    }

    var request = new
    {
        eventId,
        userId,
        quantity
    };

    using var response = await http.PostAsJsonAsync("/bookings", request);
    var json = await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"Dat ve that bai. Ma loi: {(int)response.StatusCode}");
        Console.WriteLine(json);
        return;
    }

    Console.WriteLine("Da gui yeu cau dat ve.");
    Console.WriteLine("Trang thai ban dau co the la Pending.");
    PrintJson(json);
}

void PrintJson(string json)
{
    try
    {
        using var document = JsonDocument.Parse(json);
        Console.WriteLine(
            JsonSerializer.Serialize(document.RootElement, jsonOptions)
        );
    }
    catch (JsonException)
    {
        Console.WriteLine(json);
    }
}
