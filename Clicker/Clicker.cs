namespace Clicker;

public class Clicker
{
    public int Points;

    public Clicker(int points)
    {
        Points = points;
    }

    public void increasePoints()
    {
        Points++;
    }
    
    public void decreasePoints()
    {
        Points--;
    }
    
    public void showPoints()
    {
        Console.WriteLine(Points);
    }
}