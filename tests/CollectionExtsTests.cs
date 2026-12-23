using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Common.UnitTests {
  public class CollectionExtsTests : TestData {
    private readonly IEnumerable<int> _list;
    public CollectionExtsTests() {
      _list = Enumerable.Range(10, 50);
    }
    [Order(1)]
    [TestCase(Category = _collectionTests)]
    public void ForEach_Enumerator() {
      int n = 0;
      _list.ForEach((index, num) => {
        Log("{0:N0}. {1:N0}", index, num);
        Assert.AreEqual(n, index);
        n++;
      });
    }
    [Order(0)]
    [TestCase(Category = _collectionTests)]
    public void Contains_Predicate() {
      bool b = _list.Contains(x => x == 45);
      Assert.AreEqual(true, b);

      b = _list.Contains(x => x == 65);
      Assert.AreEqual(false, b);
    }
  }
}
