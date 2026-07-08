using Microsoft.Extensions.DependencyInjection;

namespace AbsoluteLayout2003634
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Esto obliga a usar tu página personalizada
            MainPage = new Ejercicio();
        }

      
    }
}