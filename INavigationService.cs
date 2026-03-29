using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace EmploymentHelpSystem.Services
{
    public interface INavigationService
    {
        void NavigateTo(Page page);
        void GoBack();
        bool CanGoBack { get; }
    }
}