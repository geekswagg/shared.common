---
title: Usage guide
nav_order: 3
---

# Usage guide

Every example here was compiled against the package and run. The comments show the real output.

```csharp
using System;
using System.Extensions;
using System.Formatting;
using System.IO;
using System.Linq;
using System.Reflection.Extensions;
using Newtonsoft.Json;
```

## Strings

```csharp
"Hello, wonderful world of extension methods".Truncate(20);       // "Hello, wonderful wor..."
"Hello, wonderful world of extension methods".TruncateWords(3);   // "Hello, wonderful world..."
"The quick brown fox".WordCount();                                // 4
"ada@example.com".IsEmailValid();                                 // true
"Crème Brûlée".RemoveAccents();                                   // "Creme Brulee"
"hello world".ToTitleCase();                                      // "Hello World"
"hello world".ToBase64String();                                   // "aGVsbG8gd29ybGQ="
"Release notes for 2.0".ContainsAnyOf("notes", "log");            // true
"42".ToInt() + 1;                                                 // 43
```

Other helpers: `ContainsAll`, `EqualsOIC` (equals, ignoring case), `StartsWithIOC`, `HasDigit`, `IsValidNumber`, `GetStringAfter`, `GetStringBefore`, `DecodeHtml`, `ToGuid`, `ToStream`.

## URLs and slugs

```csharp
"Hello, World! Ünïcode & more".GenerateUrlSlug();   // "hello-world-unicode-more"
UrlExts.IsValidUrl("https://example.com/a");        // true
new Uri("https://example.com/search?term=net&page=2").GetQueryStrings();
// { "term": "net", "page": "2" }
```

## Money, sizes and dates

```csharp
1234.5m.ToMoney(Country.US);                    // "$ 1,234.50"
1234.5m.ToMoney(Country.KE);                    // "Ksh 1,234.50"
1234567.ToHuman();                              // "1,234,567"
5400000L.HumanizeData(2);                       // "5.40 MB"
5400000L.HumanizeData(DataFormat.MB, 1);        // "5.4 MB"
DateTime.UtcNow.AddHours(-3).ToMoment();        // "3 hrs ago"
TimeSpan.FromMinutes(95).ToMoment();            // "1 hr ago"
```

`DataFormat` has `Bytes`, `KB`, `MB`, `GB` and `TB`. `Country` has the full list of countries and their currency symbols.

{: .note }
Pass the precision to `HumanizeData`, `FormatBytes` and `FormatDataSize`. Calling them with no arguments is ambiguous and does not compile.

## Enums

```csharp
public enum Status { [Description("Not started yet")] Pending = 1, Active = 2, Done = 3 }

Status.Active.GetName();                        // "Active"
EnumExts.GetEnumPairs<Status>();                // { "Pending": 1, "Active": 2, "Done": 3 }
Status.Pending.DescriptionAttr();               // "Not started yet"  (System.Reflection.Extensions)
```

`GetEnumPairs2<T>()` returns the same pairs as `Dictionary<int, string>`.

## Collections

```csharp
var nums = Enumerable.Range(1, 6);

nums.RemoveWhere(n => n % 2 == 0);              // 1,3,5   (lazy: it is an IEnumerable)
nums.ForEach((i, n) => Console.Write($"{i}:{n} "));   // 0:1 1:2 2:3 3:4 4:5 5:6
nums.GetIndexOf((Func<int, bool>)(n => n == 4));      // 3
nums.ToObservableCollection();
```

{: .note }
`RemoveWhere` does not change the source. It returns the elements that do not match the predicate, and the result is evaluated when you enumerate it.

## Reflection

```csharp
var person = new Person { Name = "Ada", Age = 36 };

person.SetPropertyValue("Age", 37);
person.GetPropertyValue<Person, int>("Age");    // 37
person.GetPropertyValue("Name");                // "Ada" (as object)
```

Property descriptors are cached per type, so repeated calls are cheaper than raw reflection.

## JSON

```csharp
var json = person.ToJson();            // indented JSON
json.IsValidJson();                    // true
json.DeserializeTo<Person>().Name;     // "Ada"
```

`ToJson` and `DeserializeTo` use `Newtonsoft.Json`. Overloads accept `JsonSerializerSettings`, `Formatting`, converters, a contract resolver and a `ReferenceLoopHandling` value.

## Files

```csharp
FileExts.IsFileNameValid("report?.txt");        // false
FileExts.ToSafeFileName("report?.txt");         // "report.txt"
"a/b:c.txt".CleanFileName();                    // "abc.txt"
```

## Numbers

```csharp
5.IsPositive();     // true
5.Negate();         // -5
```
