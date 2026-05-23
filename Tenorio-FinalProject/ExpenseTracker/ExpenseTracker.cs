public class Expense
{
    public string name;
    public string category;
    public double amount;
    public string date;
    public string notes;

    public Expense(string name, string category, double amount, string date, string notes)
    {
        this.name = name;
        this.category = category;
        this.amount = amount;
        this.date = date;
        this.notes = notes;
    }

    public string GetDescription()
    {
        if (notes == "")
        {
            return date + " - " + category + " - " + name + " (₱" + amount + ")";
        }
        else
        {
            return date + " - " + category + " - " + name + " (₱" + amount + ") Notes: " + notes;
        }
    }
}