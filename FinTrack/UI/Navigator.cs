using System.Windows.Controls;

namespace FinTrack.UI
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
