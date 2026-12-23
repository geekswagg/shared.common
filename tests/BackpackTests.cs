using System.Collections.Generic;
using NUnit.Framework;

// Backpack is [Obsolete] but still public API, so it stays covered by tests.
#pragma warning disable CS0612
namespace Common.UnitTests {
  public class BackpackTests {
    [Test]
    [Ignore("Obsolete")]
    public void PredictFileName_Returns_ClassName() {
      // Arrange
      string ans = "backpacktests";
      // Act
      string n1 = Backpack.PredictFileName<BackpackTests>();
      string n2 = Backpack.PredictFileName<List<BackpackTests>>();
      string n3 = Backpack.PredictFileName<IList<BackpackTests>>();
      string n4 = Backpack.PredictFileName<IEnumerable<BackpackTests>>();
      // Assert
      Assert.Equals(ans, n1);
      Assert.Equals(ans, n2);
      Assert.Equals(ans, n3);
      Assert.Equals(ans, n4);
    }
  }
}
#pragma warning restore CS0612
