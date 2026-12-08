namespace PHIndicator;
class Turmeric : IPHIndicator
{
    private double ph;
    public void SetPH(double ph)
    {
        this.ph = ph;
    }
    public string GetColor()
    {
        if (ph < 11)
        {
            return "Vermilion";
        }
        else
        {
            return "Yellow";
        }
    }
}