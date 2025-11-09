namespace galeriaWeselna;

// 1. Odbiór GuestID z poprzedniej strony
[QueryProperty(nameof(GuestId), "GuestId")]
public partial class MainCameraPage : ContentPage
{
    private string _guestId;
    public string GuestId
    {
        get => _guestId;
        set
        {
            _guestId = value;
            // Aktualizacja powitalnej wiadomoœci po otrzymaniu ID
            WelcomeLabel.Text = $"Witaj, {_guestId.Split('_')[1]}!"; // np. "Witaj, jan!"
        }
    }

    public MainCameraPage()
    {
        InitializeComponent();
    }

    private async void CaptureButton_Clicked(object sender, EventArgs e)
    {
        // 1. Sprawdzenie, czy mamy ID goœcia
        if (string.IsNullOrEmpty(GuestId))
        {
            StatusLabel.Text = "B³¹d: Brak identyfikatora goœcia. Zaloguj siê ponownie.";
            return;
        }

        // 2. Weryfikacja Uprawnieñ Aparatu (jak w Kroku 2)
        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                StatusLabel.Text = "Wymagane jest zezwolenie na dostêp do aparatu.";
                return;
            }
        }

        // 3. Uruchomienie Aparatu
        try
        {
            var photo = await MediaPicker.CapturePhotoAsync();

            if (photo != null)
            {
                // 4. Wizualna informacja o przesy³aniu
                LoadingIndicator.IsRunning = true;
                LoadingIndicator.IsVisible = true;
                StatusLabel.Text = "Przesy³anie zdjêcia na serwer...";

                // 5. Wysy³ka zdjêcia na serwer
                await UploadPhotoToServer(photo, GuestId);
            }
            else
            {
                StatusLabel.Text = "Anulowano robienie zdjêcia.";
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"B³¹d: {ex.Message}";
        }
        finally
        {
            // Resetowanie stanu interfejsu
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    // Funkcja do faktycznego przesy³ania zdjêcia
    private async Task UploadPhotoToServer(FileResult photo, string guestId)
    {
        // W tym miejscu musisz zaimplementowaæ po³¹czenie z Twoim serwerem API.
        // Bêdziesz potrzebowa³ biblioteki HttpClient do komunikacji.

        try
        {
            // Przygotowanie danych do wys³ania (Form Data)
            using (var content = new MultipartFormDataContent())
            {
                // Dodanie pliku jako strumieñ
                var fileStream = await photo.OpenReadAsync();
                content.Add(new StreamContent(fileStream), "file", photo.FileName);

                // Dodanie identyfikatora goœcia
                content.Add(new StringContent(guestId), "guestId");

                // UWAGA: Zast¹p ten URL adresem Twojego serwera API (np. Azure Function/AWS Lambda)
                using (var client = new HttpClient())
                {
                    var response = await client.PostAsync("ADRES_TWOJEGO_API/upload", content);
                        
                    if (response.IsSuccessStatusCode)
                    {
                        StatusLabel.TextColor = Color.FromRgb(34, 139, 34); // Zielony
                        StatusLabel.Text = $"Zdjêcie ({photo.FileName}) przes³ane pomyœlnie! Rób nastêpne!";
                    }
                    else
                    {
                        StatusLabel.TextColor = Color.FromRgb(255, 0, 0); // Czerwony
                        StatusLabel.Text = $"B³¹d serwera: {response.ReasonPhrase}. Spróbuj ponownie.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StatusLabel.TextColor = Color.FromRgb(255, 0, 0);
            StatusLabel.Text = $"B³¹d przesy³ania: {ex.Message}";
        }
    }
}