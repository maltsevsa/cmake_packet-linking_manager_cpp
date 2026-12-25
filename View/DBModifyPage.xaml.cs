using System;
using System.Collections.Generic;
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

namespace PacketLinkingManager.View
{
    /// <summary>
    /// Логика взаимодействия для DBModifyPage.xaml
    /// </summary>
    public partial class DBModifyPage : UserControl
    {
        public DBModifyPage(AppDataContext db)
        {
            InitializeComponent();
            DataContext = new ViewModel.DBModifyPage(db);
        }

        private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.Column is DataGridBoundColumn boundColumn)
            {
                var dataGrid = sender as DataGrid;
                boundColumn.EditingElementStyle = dataGrid.Resources["errorStyle"] as Style;

                if (boundColumn.Binding is Binding binding)
                {
                    binding.ValidatesOnDataErrors = true;
                    binding.ValidatesOnExceptions = true;
                }
            }
        }
    }
}
