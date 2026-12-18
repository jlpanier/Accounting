using CommunityToolkit.Maui.Views;

namespace Main.Pages;

public partial class MonthPickerPopup : Popup
{
    private int _year;
    private readonly int _selectedMonth;

    public DateTime SelectedDate { get; private set; }

    public MonthPickerPopup(DateTime selectedDate)
    {
        InitializeComponent();

        _year = selectedDate.Year;
        _selectedMonth = selectedDate.Month;

        UpdateYearDisplay();
        HighlightCurrentMonth();
    }

    private void UpdateYearDisplay()
    {
        YearLabel.Text = _year.ToString();
    }

    private void PreviousYearClicked(object sender, EventArgs e)
    {
        _year--;
        UpdateYearDisplay();
    }

    private void NextYearClicked(object sender, EventArgs e)
    {
        _year++;
        UpdateYearDisplay();
    }

    private async void MonthClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        int month = Convert.ToInt32(button.CommandParameter);

        SelectedDate = new DateTime(_year, month, 1);
        await CloseAsync();
    }


    private void HighlightCurrentMonth()
    {
        foreach (var btn in FindButtons(this))
        {
            if (btn.CommandParameter == null)
                continue;

            int month = Convert.ToInt32(btn.CommandParameter);

            if (month == _selectedMonth)
            {
                btn.BackgroundColor = Colors.DodgerBlue;
                btn.TextColor = Colors.White;
            }
        }
    }

    private IEnumerable<Button> FindButtons(Element parent)
    {
        if (parent is Button button)
            yield return button;

        if (parent is IElementController controller)
        {
            foreach (var child in controller.LogicalChildren)
            {
                foreach (var btn in FindButtons((Element)child))
                    yield return btn;
            }
        }
    }
}