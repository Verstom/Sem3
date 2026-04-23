using lillescasS3.Views;

namespace lillescasS3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Registro());
        }
    }
}