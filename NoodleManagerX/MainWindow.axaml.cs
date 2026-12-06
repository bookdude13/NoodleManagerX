using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using NoodleManagerX.Models;

namespace NoodleManagerX
{
    public partial class MainWindow : Window
    {
        public static MainWindow s_instance;

        private Grid blackBar;

        public MainWindow()
        {
            s_instance = this;

            this.DataContext = new MainViewModel();

            InitializeComponent();

            blackBar = this.FindControl<Grid>("BlackBar");
            blackBar.PointerPressed += BlackBarPointerPressed;

            TextBox searchBox = this.FindControl<TextBox>("SearchBox");
            searchBox.KeyDown += SearchBoxKeyEvent;
        }

        private void BlackBarPointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                BeginMoveDrag(e);
            }
        }

        private void SearchBoxKeyEvent(object sender, KeyEventArgs e)
        {
            if (e.Key.Equals(Key.Enter))
            {
                ((MainViewModel)this.DataContext).GetPage();
            }
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public static IBrush GetBrush(string colorResource)
        {
            try
            {
                if (s_instance.Resources[colorResource] is IBrush brush)
                {
                    return brush;
                }
            }
            catch { }

            return Brush.Parse("#ff00ff");
        }
    }
}
