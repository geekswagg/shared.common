using System.Extensions;
using System.Text.RegularExpressions;

namespace System.IO {
  /// <summary>
  /// Extension methods for file related jobs.
  /// </summary>
  public static class FileExts {
    /// <summary>
    /// Invalid FileName Values/Characters
    /// </summary>
    private const string _invalidCharsRg = "[<>:|/\\?*\'\"]";
    private static readonly Regex _filenameRegex = new Regex(_invalidCharsRg, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    /// <summary>
    /// Checks if the specified <paramref name="fileName"/> is a valid windows filename.
    /// </summary>
    /// <param name="fileName">Filename to check.</param>
    /// <returns>True of False.</returns>
    public static bool IsFileNameValid(string fileName) => fileName.IsValid() ? !_filenameRegex.IsMatch(fileName) : false;
    /// <summary>
    /// Re-formats a filename to one that is valid and considered safe and 
    /// won't fail when trying to save.
    /// </summary>
    /// <param name="filepath">File path</param>
    /// <returns>Safe file path.</returns>
    public static string ToSafeFileName(string filepath) => _filenameRegex.Replace(filepath, "");
    /// <summary>
    /// Re-formats a filename to one that is valid and considered safe and 
    /// won't fail when trying to save.
    /// </summary>
    /// <param name="s">File name</param>
    /// <returns>Safe file name.</returns>
    public static string CleanFileName(this string s) => _filenameRegex.Replace(s, "");
  }
}
