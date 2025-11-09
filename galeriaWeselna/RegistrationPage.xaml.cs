namespace galeriaWeselna
{
    public partial class RegistrationPage : ContentPage
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }

        private async void TakePhotoButton_Clicked(object sender, EventArgs e)
        {   
            // 1. Walidacja danych
            string name = NameEntry.Text?.Trim();
            string email = EmailEntry.Text?.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                StatusLabel.Text = "Proszę wypełnić Imię i Nazwisko oraz Adres E-mail.";
                return;
            }

            // 2. Weryfikacja Uprawnień
            var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    StatusLabel.Text = "Wymagane jest zezwolenie na dostęp do aparatu.";
                    return;
                }
            }

            // 3. Uruchomienie Aparatu
            try
            {
                // Opcje: używamy aparatu z przodu, jeśli dostępny.
                var photo = await MediaPicker.CapturePhotoAsync(new MediaPickerOptions
                {
                    Title = "Zrób wyraźne zdjęcie twarzy"
                });

                if (photo != null)
                {
                    StatusLabel.Text = "Zdjęcie zrobione. Trwa wysyłanie do weryfikacji...";

                    // *** 4. Kluczowy Krok: Przesłanie Danych na Serwer ***
                    // Ta funkcja będzie obsługiwać logikę backendową (Krok B1 i B2 z planu)
                    await SendRegistrationDataToServer(name, email, photo);
                }
                else
                {
                    StatusLabel.Text = "Anulowano robienie zdjęcia.";
                }
            }
            catch (Exception ex)
            {
                // Zmień tę linię, aby wyświetlała bardziej dokładny błąd
                StatusLabel.Text = $"Błąd podczas robienia zdjęcia: {ex.Message}";
                // lub, jeśli to dotyczy tylko problemów z aparatem:
                // StatusLabel.Text = $"Błąd podczas robienia zdjęcia: {ex.Message}";
            }
        }

        // Funkcja do wysyłania danych do Twojego API/Backendu
        private async Task SendRegistrationDataToServer(string name, string email, FileResult photo)
        {
            // ... (Walidacja/HttpClient i inna logika)
            using (var content = new MultipartFormDataContent())
            {
                // Krok: Dodanie wszystkich wymaganych danych do komunikatu serwera
                content.Add(new StringContent(name), "name");
                content.Add(new StringContent(email), "email");
                content.Add(new StreamContent(await photo.OpenReadAsync()), "file", photo.FileName);

                // UWAGA: Serwer musi obsłużyć te dane, zapisać je w bazie danych i zwrócić GuestID.

                // ... (Wysłanie i odebranie guestId)

                string guestId = "gosc_przykladowy_12345";
                await Shell.Current.GoToAsync($"{nameof(MainCameraPage)}?GuestId={guestId}");
            }
        }
    }
}
