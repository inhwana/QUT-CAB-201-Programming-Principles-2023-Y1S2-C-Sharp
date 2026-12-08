namespace PHIndicator;
class Litmus : IPHIndicator
{
    private double ph;
    public void SetPH(double ph)
    {
        this.ph = ph;
    }
    public string GetColor()
    {
        if (ph < 4.5)
        {
            return "Red";
        }
        else if (ph >= 8.3)
        {
            return "Blue";
        }
        else
        {
            return "Purple";
        }
    }
}