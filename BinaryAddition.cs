/*
https://www.codewars.com/kata/551f37452ff852b7bd000139/train/csharp
Implement a function that adds two numbers together and returns their sum in binary. The conversion can be done before, or after the addition.

The binary number returned should be a string.

Examples:(Input1, Input2 --> Output (explanation)))

1, 1 --> "10" (1 + 1 = 2 in decimal or 10 in binary)
5, 9 --> "1110" (5 + 9 = 14 in decimal or 1110 in binary)
*/

using System;

public static class Kata
{
    public static string AddBinary(int a, int b)
    {
        return Convert.ToString(a+b,2);
    }
}


namespace Solution
{
  using NUnit.Framework;
  using System;
  
  [TestFixture]
  public class AddBinaryTest
  {
    [Test]
    public void TestExample()
    {
      Assert.That(Kata.AddBinary(1, 2), Is.EqualTo("11"), "Should return \"11\" for 1 + 2");
    }
  }
}
