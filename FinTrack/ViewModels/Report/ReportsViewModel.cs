using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.DTO;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Reports;
using FinTrack.UI;
using FinTrackLibrary.Models.Enums;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly ReportService _reportService;

        [ObservableProperty]
        private Account? _selectedAccount;

        [ObservableProperty]
        private Category? _selectedCategory;

        [ObservableProperty]
        private FamilyMember? _selectedFamilyMember;

        [ObservableProperty]
        private bool _isExpenseSelected;

        [ObservableProperty]
        private bool _isIncomeSelected;

        [ObservableProperty]
        private bool _isIncomingTransferSelected;

        [ObservableProperty]
        private bool _isOutgoingTransferSelected;

        [ObservableProperty]
        private DateTime _selectedStartDate;

        [ObservableProperty]
        private DateTime _selectedEndDate;

        [ObservableProperty]
        private string _selectedDetaile;

        [ObservableProperty]
        private Status _selectedStatus;

        [ObservableProperty]
        private string _selectedReportType;

        [ObservableProperty]
        private ReportChartType _currentChart;

        [ObservableProperty]
        private bool _isVisibleAccounts;

        [ObservableProperty]
        private bool _isVisibleCategories;

        [ObservableProperty]
        private bool _isVisibleFamilyMembers;

        [ObservableProperty]
        private bool _isVisibleTypeOperations;

        [ObservableProperty]
        private bool _isVisibleDate;

        [ObservableProperty]
        private bool _isVisibleDetails;

        [ObservableProperty]
        private bool _isVisibleStatus;

        [ObservableProperty]
        private bool _isVisibleCancelButton;

        [ObservableProperty]
        private bool _isVisibleCreateButton;

        [ObservableProperty]
        private bool _isVisiblePDFButton;

        [ObservableProperty]
        private bool _isVisibleNoData;

        [ObservableProperty]
        private ISeries[] _pieSeries;

        [ObservableProperty]
        private ISeries[] _barSeries;

        [ObservableProperty]
        private Axis[] _xAxes;

        [ObservableProperty]
        private Axis[] _yAxes;

        partial void OnSelectedReportTypeChanged(string value) => ChangeFilterVisibility();

        public string ActiveFilter;

        public ObservableCollection<string> ReportTypes { get; } = [ "Структура расходов по категориям", "Структура доходов по категориям",
            "Динамика операций", "Прогресс бюджета", "Прогресс финансовых целей"];

        public ObservableCollection<string> Details { get; } = [ "По дням", "По месяцам", "По годам"];

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        public ObservableCollection<FamilyMember> FamilyMembers { get; } = new ObservableCollection<FamilyMember>();

        public Array Statuses => Enum.GetValues(typeof(Status));

        public Array TypeOperations => Enum.GetValues(typeof(TypeOperation));

        public ReportsViewModel()
        {
            _reportService = new ReportService(new FinTrackContext());
            LoadFilterCollections();
            UpdateFilter();
        }

        [RelayCommand]
        private void UpdateReport()
        {
            if (SelectedReportType == null) 
                return;

            if(SelectedStartDate.Date > SelectedEndDate.Date)
            {
                MessageBox.Show("Дата начала должны быть меньше даты окончания!");
                return;
            }
            if (IsExpenseSelected == false && IsIncomeSelected == false
                && IsIncomingTransferSelected == false && IsOutgoingTransferSelected == false)
            {
                MessageBox.Show("Должен быть выбран хотя бы один тип операции!");
                return;
            }
            CurrentChart = ReportChartType.None;
            IsVisiblePDFButton = false;
            AddActiveFilter();

            switch (SelectedReportType)
            {
                case "Структура расходов по категориям":                   
                    LoadPieChart(TypeOperation.Expense);
                    CurrentChart = ReportChartType.Pie;
                    break;

                case "Структура доходов по категориям":
                    LoadPieChart(TypeOperation.Income);
                    CurrentChart = ReportChartType.Pie;
                    break;

                case "Динамика операций":
                    LoadBarChart();
                    CurrentChart = ReportChartType.Bar;
                    break;

                case "Прогресс бюджета":
                    LoadProgressChart(isLoadBudgets: true);
                    CurrentChart = ReportChartType.ProgressBar;
                    break;

                case "Прогресс финансовых целей":
                    LoadProgressChart(isLoadBudgets: false);
                    CurrentChart = ReportChartType.ProgressBar;
                    break;
            }
        }

        [RelayCommand]
        private void UpdateFilter()
        {
            SelectedAccount = Accounts.First(c => c.Id == 0);
            SelectedCategory = Categories.First(c => c.Id == 0);
            SelectedFamilyMember = FamilyMembers.First(c => c.Id == 0);
            IsExpenseSelected = true;
            IsIncomeSelected = true;
            IsIncomingTransferSelected = true;
            IsOutgoingTransferSelected = true;
            SelectedStartDate = Session.CurrentUserCreatedAt.Date;
            SelectedEndDate = DateTime.Today;
            SelectedDetaile = Details[1];
            SelectedStatus = Status.InProcess;
        }

        private void AddActiveFilter()
        {
            var sb = new StringBuilder();
            if (IsVisibleAccounts)
                sb.AppendLine($"Выбранный счет: {SelectedAccount.Name}");

            if (IsVisibleCategories)
                sb.AppendLine($"Выбранная категория: {SelectedCategory.Name}");

            if (IsVisibleFamilyMembers)
                sb.AppendLine($"Выбранный член семьи: {SelectedFamilyMember.User.Name}");

            if (IsVisibleTypeOperations)
            {
                string types = "Типы операций: ";
                if (IsIncomeSelected)
                    types += "\n  доходы ";
                if (IsExpenseSelected)
                    types += "\n  расходы ";             
                if (IsIncomingTransferSelected)
                    types += "\n  входящие переводы ";
                if (IsOutgoingTransferSelected)
                    types += "\n  исходящие переводы";
                sb.AppendLine($"{types}");
            }

            if (IsVisibleDate)
                sb.AppendLine($"Период: {SelectedStartDate:dd.MM.yyyy} - {SelectedEndDate:dd.MM.yyyy}");

            if (IsVisibleDetails)
                sb.AppendLine($"Выбранный период: {SelectedDetaile}");

            if (IsVisibleStatus)
                sb.AppendLine($"Статус финансовой цели: {SelectedStatus}");

            ActiveFilter=sb.ToString();
        }

        private void ChangeFilterVisibility()
        {
            if (SelectedReportType == null) 
                return;
            CurrentChart = ReportChartType.None;
            UpdateFilter();
            IsVisibleNoData = false;
            IsVisibleCancelButton=true;
            IsVisibleCreateButton=true;
            IsVisiblePDFButton=false;
            IsVisibleDate = true;

            switch (SelectedReportType)
            {
                case "Структура расходов по категориям":
                    IsVisibleAccounts = true;
                    IsVisibleCategories = false;
                    IsVisibleFamilyMembers = true;
                    IsVisibleTypeOperations = false;                   
                    IsVisibleDetails = false;
                    IsVisibleStatus = false;
                    break;

                case "Структура доходов по категориям":
                    IsVisibleAccounts = true;
                    IsVisibleCategories = false;
                    IsVisibleFamilyMembers = true;
                    IsVisibleTypeOperations = false;
                    IsVisibleDetails = false;
                    IsVisibleStatus = false;
                    break;

                case "Динамика операций":
                    IsVisibleAccounts = true;
                    IsVisibleCategories = true;
                    IsVisibleFamilyMembers = true;
                    IsVisibleTypeOperations = true;
                    IsVisibleDetails = true;
                    IsVisibleStatus = false;
                    break;

                case "Прогресс бюджета":
                    IsVisibleAccounts = true;
                    IsVisibleCategories = true;
                    IsVisibleFamilyMembers = true;
                    IsVisibleTypeOperations = false;
                    IsVisibleDetails = false;
                    IsVisibleStatus = false;
                    break;

                case "Прогресс финансовых целей":
                    IsVisibleAccounts = false;
                    IsVisibleCategories = false;
                    IsVisibleFamilyMembers = true;
                    IsVisibleTypeOperations = false;
                    IsVisibleDetails = false;
                    IsVisibleStatus = true;
                    break;
            }           
        }

        private void LoadPieChart(TypeOperation type)
        {
            var data = _reportService.GetCategoryPieData(SelectedStartDate, SelectedEndDate, 
                SelectedAccount.Id, SelectedAccount.Id, SelectedFamilyMember.Id, type);

            PieSeries = data
                .Select((d, i) => new PieSeries<double>
                {
                    Name = d.CategoryName,
                    Values = new double[] { (double)d.TotalAmount },
                    Fill = ChartColorService.GetColor(i)
                })
                .ToArray();

            if (data.Count > 0)
            {
                IsVisibleNoData = false;
                IsVisiblePDFButton = true;
            }
            else
                IsVisibleNoData = true;
        }

        private void LoadBarChart()
        {
            var data = _reportService.GetBarChartData(SelectedStartDate, SelectedEndDate, SelectedAccount.Id, 
                SelectedCategory.Id, SelectedFamilyMember.Id, SelectedDetaile);
            var labels = data.Select( x => x.Label).ToArray();

            var series = new List<ISeries>();

            if (IsIncomeSelected)
            {
                series.Add(new ColumnSeries<double>
                {
                    Name = "Доходы",
                    Values = data.Select(x => (double)x.Income).ToArray(),
                    Fill = ChartColorService.GetColor(3)
                });
            }

            if(IsExpenseSelected)
            {
                series.Add(new ColumnSeries<double>
                {
                    Name = "Расходы",
                    Values = data.Select(x => (double)x.Expense).ToArray(),
                    Fill = ChartColorService.GetColor(0)
                });
            }

            if (IsIncomingTransferSelected)
            {
                series.Add(new ColumnSeries<double>
                {
                    Name = "Входящие переводы",
                    Values = data.Select(x => (double)x.IncomingTransfer).ToArray(),
                    Fill = ChartColorService.GetColor(4)
                });
            }

            if (IsOutgoingTransferSelected)
            {
                series.Add(new ColumnSeries<double>
                {
                    Name = "Исходящие переводы",
                    Values = data.Select(x => (double)x.OutgoingTransfer).ToArray(),
                    Fill = ChartColorService.GetColor(5)
                });
            }

            BarSeries = series.ToArray();

            XAxes = new[]{ new Axis { Labels=labels } };

            YAxes = new[] { new Axis() };

            if (data.Count > 0)
            {
                IsVisibleNoData = false;
                IsVisiblePDFButton = true;
            }
            else
                IsVisibleNoData = true;
        }

        private void LoadProgressChart(bool isLoadBudgets)
        {
            List<ProgressBarChartPointDTO> data = new List<ProgressBarChartPointDTO>();
            List<string> labels = new List<string>();
            if (isLoadBudgets)
            {
                data = _reportService.GetBudgetProgress(SelectedStartDate, SelectedEndDate, SelectedAccount.Id, SelectedCategory.Id,
                    SelectedFamilyMember.Id);
                labels = data.Select(x => x.Label).ToList();

                BarSeries = new ISeries[]
                {
                    new StackedColumnSeries<double>
                    {
                        Name = "Потрачено",
                        Values = data.Select(x => (double)x.Current).ToArray(),
                        Fill = ChartColorService.GetColor(0),
                    },
                    new StackedColumnSeries<double>
                    {
                        Name = "Осталось",
                        Values = data.Select(x => Math.Max(0, (double)(x.Max - x.Current))).ToArray(),
                        Fill = ChartColorService.GetColor(7),
                    }
                };
            }
            else
            {
                data = _reportService.GetFinancialGoalsProgress(SelectedStartDate, SelectedEndDate, SelectedStatus,
                    SelectedFamilyMember.Id);
                labels = data.Select(x => x.Label).ToList();

                BarSeries = new ISeries[]
                {
                    new StackedColumnSeries<double>
                    {
                        Name = "Накоплено",
                        Values = data.Select(x => (double)x.Current).ToArray(),
                        Fill = ChartColorService.GetColor(0),
                    },
                    new StackedColumnSeries<double>
                    {
                        Name = "Осталось",
                        Values = data.Select(x => Math.Max(0, (double)(x.Max - x.Current))).ToArray(),
                        Fill = ChartColorService.GetColor(7),
                    }
                };
            }

            XAxes = new[] { new Axis { Labels = labels.ToArray() } };

            YAxes = new[] { new Axis() };

            if (data.Count > 0)
            {
                IsVisibleNoData = false;
                IsVisiblePDFButton = true;
            }
            else
                IsVisibleNoData = true;
        }

        private void LoadFilterCollections()
        {
            using var context = new FinTrackContext();
            Categories.Clear();
            var noCategory = new Category { Name = "Все категории" };
            Categories.Add(noCategory);
            var categories = context.Categories.Where(n => n.FamilyId == Session.CurrentFamilyId
            && n.ParentCategoryId == null).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            SelectedCategory = noCategory;

            Accounts.Clear();
            var noAccount = new Account { Name = "Все счета" };
            Accounts.Add(noAccount);
            var accounts = context.Accounts.Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId
            && c.IsActive == true).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }

            SelectedAccount = noAccount;

            FamilyMembers.Clear();
            var noUser = new User { Name = "Все члены семьи" };
            var noFamilyMember = new FamilyMember { User = noUser };
            FamilyMembers.Add(noFamilyMember);
            var familyMembers = context.FamilyMembers.Include(a => a.User)
                .Where(c => c.FamilyId == Session.CurrentFamilyId).ToList();
            foreach (var familyMember in familyMembers)
            {
                FamilyMembers.Add(familyMember);
            }

            SelectedFamilyMember = noFamilyMember;
        }
    }
}
