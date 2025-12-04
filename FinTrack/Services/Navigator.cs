using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace FinTrack.Services
{
    public class Navigator
    {
        private readonly Frame _frame;

        public Navigator(Frame frame)
        {
            _frame = frame;
        }

        public void Navigate(Page page)
        {
            _frame?.Navigate(page);
        }

        public void GoBack()
        {
            if(_frame?.CanGoBack == true)
            {
                _frame.GoBack();
            }
        }

    }
}
