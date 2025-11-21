/*
This is for coding challenge Who Likes It on codewars
https://www.codewars.com/kata/5266876b8f4bf2da9b000362
Description:
You probably know the "like" system from Facebook and other pages. People can "like" blog posts, pictures or other items. We want to create the text that should be displayed next to such an item.

Implement the function which takes an array containing the names of people that like an item. It must return the display text as shown in the examples:

[]                                -->  "no one likes this"
["Peter"]                         -->  "Peter likes this"
["Jacob", "Alex"]                 -->  "Jacob and Alex like this"
["Max", "John", "Mark"]           -->  "Max, John and Mark like this"
["Alex", "Jacob", "Mark", "Max"]  -->  "Alex, Jacob and 2 others like this"
Note: For 4 or more names, the number in "and 2 others" simply increases
*/

using System;

public static class Kata
{
  public static string Likes(string[] name)
  {
    //calculate string array length


    var nameLength = name.Length;
    var s = "";
    if (nameLength == 0)
    {
      s = "no one likes this";
    }
    else if (nameLength == 1)
    {
      s = $"{name[0]} likes this";
    }
    else if (nameLength == 2)
    {
      s = $"{name[0]} and {name[1]} like this";
    }
    else if (nameLength == 3)
    {
      var nOthers = nameLength - 2;
      s = $"{name[0]}, {name[1]} and {name[2]} like this";
    }
    else if (nameLength > 3)
    {
      var nOthers = nameLength - 2;
      s = $"{name[0]}, {name[1]} and {nOthers} others like this";
    }

      return s;
    //throw new NotImplementedException();
  }
}


namespace Solution 
{
  using NUnit.Framework;
  using System;

  [TestFixture]
  public class SolutionTest
  {
    [Test, Description("It should return correct text")]
    public void SampleTest()
    {
      Assert.That(Kata.Likes(new string[0]), Is.EqualTo("no one likes this"));
      Assert.That(Kata.Likes(new string[] {"Peter"}), Is.EqualTo("Peter likes this"));
      Assert.That(Kata.Likes(new string[] {"Jacob", "Alex"}), Is.EqualTo("Jacob and Alex like this"));
      Assert.That(Kata.Likes(new string[] {"Max", "John", "Mark"}), Is.EqualTo("Max, John and Mark like this"));
      Assert.That(Kata.Likes(new string[] {"Alex", "Jacob", "Mark", "Max"}), Is.EqualTo("Alex, Jacob and 2 others like this"));
    }
  }
}