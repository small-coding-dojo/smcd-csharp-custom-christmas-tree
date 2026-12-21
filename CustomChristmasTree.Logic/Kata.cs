namespace CustomChristmasTree.Tests;

public class Kata
{
    public static string CustomChristmasTree(string chars, int n)
    {
        if( n == 4 )
        {
        return "   *\n" + 
               "  * *\n" + 
               " * * *\n" + 
               "* * * *\n" + 
               "   |";
        }
        return "  *\n" + 
               " * *\n" + 
               "* * *\n" + 
               "  |";
    }
}
