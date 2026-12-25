using PacketLinkingManager.View;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PacketLinkingManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        AppDataContext _dbContext;
        public DBModifyPage DBModify { get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new(nameof(DBModify)));
            } }
        public Main Main { get; set
            {
                field = value;
                PropertyChanged?.Invoke(this, new(nameof(Main)));
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            _dbContext = new();
            _dbContext.Database.EnsureCreated();
            DBModify = new DBModifyPage(_dbContext);
            Main = new Main(_dbContext);
            
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}