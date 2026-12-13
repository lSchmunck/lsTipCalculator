using System.Globalization;

namespace lsTipCalculator;

public partial class MainPage : ContentPage
{
    private const string InitialMessage = "Enter an amount and choose a tip.";

    public MainPage()
    {
        InitializeComponent();
        Title = "Tip Calculator";
    }

    private void Tip15_OnClicked(object sender, EventArgs e) => CalculateTip(0.15m);
    private void Tip18_OnClicked(object sender, EventArgs e) => CalculateTip(0.18m);
    private void Tip20_OnClicked(object sender, EventArgs e) => CalculateTip(0.20m);

    private void CalculateTip(decimal rate)
    {
        if (!decimal.TryParse(txtBillAmount.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal bill) || bill < 0)
        {
            lblDisplay.Text = "Enter a valid, non-negative bill amount.";
            return;
        }

        try
        {
            decimal tip = Math.Round(bill * rate, 2, MidpointRounding.AwayFromZero);
            decimal total = bill + tip;
            lblDisplay.Text = $"Tip: {tip:C}\nTotal: {total:C}";
        }
        catch (OverflowException)
        {
            lblDisplay.Text = "Bill amount is too large.";
        }
    }

    private void BillAmount_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        lblDisplay.Text = InitialMessage;
    }

    private void Clear_OnClicked(object sender, EventArgs e)
    {
        txtBillAmount.Text = string.Empty;
        lblDisplay.Text = InitialMessage;
    }
}
