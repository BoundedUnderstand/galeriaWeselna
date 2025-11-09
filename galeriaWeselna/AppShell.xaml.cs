namespace galeriaWeselna
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // KLUCZOWY KROK: Rejestracja trasy dla MainCameraPage
            // Dzięki temu system wie, pod jaką nazwą klasa MainCameraPage jest dostępna
            Routing.RegisterRoute(nameof(MainCameraPage), typeof(MainCameraPage));  

            // Zarejestruj także stronę rejestracji, jeśli nie jest główną stroną aplikacji:
            Routing.RegisterRoute(nameof(RegistrationPage), typeof(RegistrationPage));
        }
    }
}
