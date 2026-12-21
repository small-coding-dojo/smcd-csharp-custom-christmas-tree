namespace CustomChristmasTree.Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Test1()
    {
        var actual = Kata.CustomChristmasTree( "*", 3);
        var expected = """
              *
             * *
            * * *
              |
            """;
        Assert.That(actual, Is.EqualTo(expected), "should be a size 3 tree");
    }
    
    [Test]
    public void BaumMitDerHoehe4()
    {
        var actual = Kata.CustomChristmasTree( "*", 4);
        var expected = """
               *
              * *
             * * *
            * * * *
               |
            """;
        Assert.That(actual, Is.EqualTo(expected), "should be a size 4 tree");
    }
}
