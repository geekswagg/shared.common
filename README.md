![ForgeFusion.Shared.Common logo](https://raw.githubusercontent.com/geekswagg/shared.common/master/Docs/logo.png)

# ForgeFusion.Shared.Common

> This fork is published as `ForgeFusion.Shared.Common`, a stable build of [Shared.Common](https://github.com/tmacharia/shared.common) `2.0.0-beta` by Timothy Macharia, used under the MIT licence. The namespaces, the assembly name (`Common`) and the public API are unchanged. Reference only one of the two packages in a project, because both contain `Common.dll`.

[![Build status](https://ci.appveyor.com/api/projects/status/github/geekswagg/shared.common?branch=master&svg=true)](https://ci.appveyor.com/project/CollinsOmwenga/shared-common)
[![NuGet](https://img.shields.io/nuget/v/ForgeFusion.Shared.Common.svg?logo=nuget)](https://www.nuget.org/packages/ForgeFusion.Shared.Common)
[![Downloads](https://img.shields.io/nuget/dt/ForgeFusion.Shared.Common.svg?label=downloads&logo=nuget)](https://www.nuget.org/packages/ForgeFusion.Shared.Common)
[![License: MIT](https://img.shields.io/github/license/geekswagg/shared.common.svg)](https://github.com/geekswagg/shared.common/blob/master/LICENSE)

## Install

[ForgeFusion.Shared.Common on NuGet](https://www.nuget.org/packages/ForgeFusion.Shared.Common)

```bash
dotnet add package ForgeFusion.Shared.Common
```

A lightweight .NET library with re-usable resources/software components that can be shared among multiple application blocks or programs. It has a rich set of commonly used functions and methods with most of which are [Extension Methods](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods) to assist software developers avoid re-writing code blocks and only focus on writing new features.

## Extension Methods

Below is a list of methods that you can re-use in your code.

### Primitives

#### Integers

+ `.IsPositive()`
+ `.Negate()`
+ `.ToMoney(Country country)`  `// e.g US, GB, FR, KE, NG e.t.c`
+ `.ToCommaSeparated(this int i)`

#### Decimals

+ `.IsPositive()`
+ `.Negate()`
+ `.ToMoney(Country country)`  `// e.g US, GB, FR, KE, NG e.t.c`
+ `.ToCommaSeparated(this decimal d, int precision = 2)`
  
#### Doubles

+ `.IsPositive()`
+ `.Negate()`
+ `.ToMoney(Country country)`  `// e.g US, GB, FR, KE, NG e.t.c`
+ `.ToCommaSeparated(this double d, int precision = 2)`

#### Long

+ `.ConvertData(DataFormat format = DataFormat.MB, int precision = 2)` `// e.g 1024 bytes --> 1.00 for KB`
+ `.HumanizeData(DataFormat? format=null, int precision = 2)` `// `// e.g 5400000 bytes --> 5.4 MB`
+ `.HumanizeData(int precision = 2)`
+ `.FormatDataSize(int precision = 2)`
+ `.FormatDataSize(DataFormat? format = null, int precision = 2)`
+ `.FormatBytes(int precision = 2)`
+ `.FormatBytes(DataFormat? format = null, int precision = 2)`
+ `.HumanizeBytes(int precision = 2)`
+ `.HumanizeBytes(DataFormat? format = null, int precision = 2)`
+ `.ToCommaSeparated(this long l)`

### Non-Primitive Structs

#### Bytes

+ `.ConvertToString()`
+ `.ToBase64String()`
+ `.ToStream()`

#### DateTime

+ `.ToMoment(DateTime? currentTime=null)` `// converts to human readable time`
+ `.ToMoment(this TimeSpan span)`

#### Strings

+ `.IsValid()`
+ `.IsUpper()`
+ `.Has(string q)`
+ `.ContainsAnyOf(this string s, params string[] args)`
+ `.ContainsAll(this string s, params string[] args)`
+ `.StartsWithAnyOf(this string s, params string[] args)`
+ `.ToInt()`
+ `.ToDouble()`
+ `.ToDecimal()`
+ `.Matches(string q)` `// regex matching`
+ `.Is(string q, bool ignoreCase=true)`
+ `.Shorten(int maxCharactersLength, string trailingText="...")` `// shorten then append trailing dots(...)`
+ `.Truncate(int maxCharactersLength, string trailingText = "...")`
+ `.TruncateWords(int maxWords, string trailingText = "...")`
+ `.TruncateByWords(int maxWords, string trailingText = "...")`
+ `.WordCount(this string s)` `// returns total number of full words`
+ `.GetFullWords(this string s)` `// returns string[] with full words.`
+ `.IsValidJson()`
+ `.ToByteArray()`
+ `.ToBase64String()`
+ `.ToGuid()` `// returns Guid?`
+ `.FromBase64ToArray()`
+ `.GetStringAfter(string start)`
+ `.GetStringBefore(string end)`
+ `.ToStream()`
+ `.IsEmailValid()`
+ `.IsValidUrl()`
+ `.DeserializeTo<T>()`
+ `.IsValidUrlSlug()`
+ `.GenerateUrlSlug()`

#### Enums

+ `.GetName<TEnum>(this TEnum @enum)` `// Returns the name of current/selected enum`
+ `.GetName<TEnum>(int valueToCheck)`
+ `.GetName(Type enumType, object valueToCheck)`
+ `Dictionary<string, int> GetEnumPairs<TEnum>(this TEnum @enum)`
+ `Dictionary<string, int> GetEnumPairs<TEnum>()`
+ `Dictionary<string,int> GetEnumPairs(Type enumType)`

#### Objects/General

+ `.IsOfType<T>(this object obj)`
+ `.ToDictionary<T>(this T model)` `// returns IDictionary<string, string>`
+ `.ToJson<T>(this T value)`
+ `.IsNull(this object value)`
+ `.IsNotNull(this object value)`

### Collections

#### IEnumerable

+ `bool Contains<T>(Func<T,bool> predicate)`
+ `void ForEach<T>(Action<T> action)`
+ `IEnumerable<T> RemoveWhere<T>(Func<T,bool> predicate)`

### Reflection

Reflection in c# is said to be slow, the following methods use delegates, TypeDescriptors & PropertyDescriptors to improved on perfomance.

+ `.GetPropertyType<TClass>(this TClass @class, string propertyName)`
+ `.GetPropertyValue<TClass>(this TClass @class, string propertyName)`
+ `.GetPropertyValue<TClass, TProperty>(string propertyName)`
+ `.SetPropertyValue<TClass, TValue>(string propertyName, TValue newValue)`
+ `.SetPropertyValue<TClass>(string propertyName, Type propType, object newValue)`
+ `.SetPropertyValue<TClass>(this TClass @class, string propertyName, object newValue)`


+ `PropertyDescriptor[] GetPropertyDescriptors<TClass>(this TClass @class)`
+ `PropertyDescriptor GetDescriptor<TClass>(this TClass @class, string prop)`
+ `IEnumerable<TAttribute> GetAttributes<TClass, TAttribute>(this TClass @class, string prop)`


Use when you are processing updates or patches on a model. This method allows you to specify which properties to update 
only without affecting the other properties.

+ `TModel UpdateWith<TModel>(this TModel baseModel, TModel updatedModel, params Expression<Func<TModel,object>>[] propertySelectors)`
+ `UpdateResult<TModel> GetPropertyUpdates<TModel>(this TModel baseModel, TModel updatedModel, params Expression<Func<TModel, object>>[] propertySelectors)`

### IO

#### Streams

+ `.ToArray()`
  
#### Files

+ `bool IsFileNameValid(string fileName)`
+ `string ToSafeFileName(string filename)`
  

## Quality gates

Code follows the [Google C# Style Guide](https://github.com/geekswagg/shared.common/blob/master/Docs/STYLE.md). Every build checks the style, runs the unit tests, [ArchUnitNET architecture rules](https://github.com/geekswagg/shared.common/blob/master/Docs/architecture/RULES.md) and a check that the public API still
matches the committed contract ([`contracts/`](https://github.com/geekswagg/shared.common/tree/master/contracts), [features overview](https://github.com/geekswagg/shared.common/blob/master/Docs/architecture/FEATURES.md)). Trivy, Semgrep and a
NuGet vulnerability audit run in CI (see [SECURITY.md](https://github.com/geekswagg/shared.common/blob/master/SECURITY.md)). Performance is tracked with BenchmarkDotNet in
[`benchmarks/`](https://github.com/geekswagg/shared.common/tree/master/benchmarks/Common.Benchmarks).
