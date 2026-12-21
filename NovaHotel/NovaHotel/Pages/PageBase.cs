using System.Windows.Forms;
using NovaHotel.Data;
using NovaHotel.UI;

namespace NovaHotel.Pages
{
    public class PageBase : Panel
    {
        protected const string DateFormat = "dd.MM.yyyy";
        protected readonly HotelData Data;

        public PageBase(HotelData data)
        {
            Data = data;
            BackColor = Theme.Background;
            DoubleBuffered = true;
        }

        public virtual void RefreshData()
        {
        }
    }
}
