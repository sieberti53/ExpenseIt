using System.Windows;
using System.Windows.Controls;

namespace ExpenseIt
{
    public partial class ExpenseReportPage : Page
    {
        public ExpenseReportPage()
        {
            InitializeComponent();
        }

        public ExpenseReportPage(object data) : this()
        {
            this.DataContext = data;
        }
    }
}