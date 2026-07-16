using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using MVVMListViewPagination.Commands;
using MVVMListViewPagination.Models;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Data;
using Travel_Company.pagination.Models;

namespace MVVMListViewPagination.ViewModels
{
    class MainViewModel : BaseViewModel
    {
        #region Commands
        public ICommand PreviousCommand { get; private set; }
        public ICommand NextCommand { get; private set; }
        public ICommand FirstCommand { get; private set; }
        public ICommand LastCommand { get; private set; }
        #endregion

        #region Fields And Properties
        
        private int itemPerPage = 15;
        private int itemcount;
        private int _currentPageIndex;
        public int CurrentPageIndex
        {
            get { return _currentPageIndex; }
            set 
            { 
                _currentPageIndex = value; 
                OnPropertyChanged("CurrentPage"); 
            }
        }
        public int CurrentPage
        {
            get { return _currentPageIndex + 1; }
        }

        private int _totalPages;
        public int TotalPages
        {
            get { return _totalPages; }
            private set 
            { 
                _totalPages = value; 
                OnPropertyChanged("TotalPage"); 
            }
        }

        public CollectionViewSource ViewList { get; set; }

        private ObservableCollection<Person> peopleList = new ObservableCollection<Person>();
        public ReadOnlyObservableCollection<Person> PeopleList
        {
            get { return new ReadOnlyObservableCollection<Person>(peopleList); }
        }

        private ObservableCollection<RoomListModel> roomsList = new ObservableCollection<RoomListModel>();
        public ReadOnlyObservableCollection<RoomListModel> RoomsList
        {
            get { return new ReadOnlyObservableCollection<RoomListModel>(roomsList); }
        }

        #endregion

        #region Pagination Methods
        public void ShowNextPage()
        {
            if (CurrentPageIndex < TotalPages)
            {
                return;
            }
            CurrentPageIndex++;
            ViewList.View.Refresh();
        }

        public void ShowPreviousPage()
        {
            if (CurrentPageIndex == 0)
            {
                return;
            }
            CurrentPageIndex--;
            ViewList.View.Refresh();
        }

        public void ShowFirstPage()
        {
            CurrentPageIndex = 1;
            ViewList.View.Refresh();
        }

        public void ShowLastPage()
        {
            if (TotalPages == 0)
            {
                MessageBox.Show(TotalPages.ToString());
                return;
            }
            CurrentPageIndex = TotalPages - 1;
            ViewList.View.Refresh();
        }

        void view_Filter(object sender, FilterEventArgs e)
        {
            int index = ((RoomListModel)e.Item).id - 1;
            if (index >= itemPerPage * CurrentPageIndex && index < itemPerPage * (CurrentPageIndex + 1))
            {
                e.Accepted = true;
            }
            else
            {
                e.Accepted = false;
            }
        }

        private void CalculateTotalPages()
        {
            if (itemcount % itemPerPage == 0)
            {
                TotalPages = (itemcount / itemPerPage);
            }
            else
            {
                TotalPages = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(itemcount / itemPerPage)));
            }
        }
        #endregion

        public MainViewModel(string type, DataTable dataTable)
        {
            // populateList();

            ViewList = new CollectionViewSource();

            switch (type)
            {
                case "room":
                    setRoom(dataTable);
                    ViewList.Source = RoomsList;
                    break;
            }


            

            ViewList.Filter += new FilterEventHandler(view_Filter);

            CurrentPageIndex = 0;
            itemcount = peopleList.Count;
            CalculateTotalPages();

            NextCommand = new NextPageCommand(this);
            PreviousCommand = new PreviousPageCommand(this);
            FirstCommand = new FirstPageCommand(this);
            LastCommand = new LastPageCommand(this);
        }

        private void setRoom(DataTable dataTable)
        {
            int id = -1;
            foreach (DataRow row in dataTable.Rows)
            {
                id++;
                roomsList.Add(new RoomListModel(
                    id,
                    Convert.ToInt32(row["room_id"]),
                    Convert.ToInt32(row["room_booking_id"]),
                    row["file_name"].ToString(),
                    row["booking_name"].ToString(),
                    Convert.ToInt32(row["booking_status"]),
                    Convert.ToInt32(row["room_paid"]),
                    Convert.ToDateTime(row["room_t_date"]),
                    row["room_pass_name"].ToString(),
                    Convert.ToInt32(row["room_nights"]),
                    Convert.ToInt32(row["SGL"]),
                    Convert.ToInt32(row["DBL"]),
                    Convert.ToInt32(row["TPL"]),

                    Convert.ToDouble(row["sgl_buy_price"]),
                    Convert.ToDouble(row["sgl_sale_price"]),
                    Convert.ToDouble(row["tot_sgl_buy"]),
                    Convert.ToDouble(row["tot_sgl_sale"]),
                    row["sgl_names"].ToString(),

                    Convert.ToDouble(row["dbl_buy_price"]),
                    Convert.ToDouble(row["dbl_sale_price"]),
                    Convert.ToDouble(row["tot_dbl_buy"]),
                    Convert.ToDouble(row["tot_dbl_sale"]),
                    row["dbl_names"].ToString(),

                    Convert.ToDouble(row["tpl_buy_price"]),
                    Convert.ToDouble(row["tpl_sale_price"]),
                    Convert.ToDouble(row["tot_tpl_buy"]),
                    Convert.ToDouble(row["tot_tpl_sale"]),
                    row["tpl_names"].ToString(),

                    Convert.ToDouble(row["tot_buy"]),
                    Convert.ToDouble(row["tot_sale"]),
                    Convert.ToDouble(row["room_paid_price"]),
                    Convert.ToDouble(row["room_profit"])

                    ));
            }
        }

        private void populateList()
        {
            for (int i = 0; i < 100; i++)
            {
                peopleList.Add(new Person(i, "Jack", "Black"));
            }
        }




    }
}
