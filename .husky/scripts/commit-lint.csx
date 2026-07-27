/// <summary>
/// Conventional commit linter matching @commitlint/config-conventional rules:
///   - header-max-length: 72
///   - subject-min-length: 10
///   - subject-case: lower-case, camel-case, kebab-case
///   - body-max-line-length: 72
///   - footer-max-line-length: 72
/// https://www.conventionalcommits.org/en/v1.0.0/
/// </summary>
using System.Text.RegularExpressions;

var lines = File.ReadAllLines(Args[0]);
var header = lines[0];

// --- Header format: type(scope)!: subject ---
var headerPattern =
  @"^(build|feat|ci|chore|docs|fix|perf|refactor|revert|style|test)" +  // type
  @"(\([^)]+\))?(!)?:" +                                                  // optional scope, optional bang, colon
  @" .+$";                                                                 // space + subject

if (!Regex.IsMatch(header, headerPattern))
{
  Console.ForegroundColor = ConsoleColor.Red;
  Console.WriteLine("Invalid commit message format");
  Console.ResetColor();
  Console.WriteLine("Expected: 'type(scope): subject' or 'type: subject'");
  Console.WriteLine("Types: build|feat|ci|chore|docs|fix|perf|refactor|revert|style|test");
  Console.WriteLine("e.g: 'feat(auth): add login flow'");
  return 1;
}

// --- header-max-length: 72 ---
if (header.Length > 72)
{
  Console.ForegroundColor = ConsoleColor.Red;
  Console.WriteLine($"Header too long ({header.Length} > 72 characters)");
  Console.ResetColor();
  return 1;
}

// --- subject-min-length: 10 ---
// subject is everything after "type(scope)!: " or "type: "
var subject = header;
subject = Regex.Replace(subject, @"^(build|feat|ci|chore|docs|fix|perf|refactor|revert|style|test)(\([^)]+\))?(!)?: ", "");
if (subject.Length < 10)
{
  Console.ForegroundColor = ConsoleColor.Red;
  Console.WriteLine($"Subject too short ({subject.Length} < 10 characters)");
  Console.ResetColor();
  return 1;
}

// --- subject-case: lower-case, camel-case, kebab-case ---
// lower-case: all lowercase
// camel-case: first word lowercase, rest capitalized (e.g. "addLoginFlow")
// kebab-case: lowercase with hyphens (e.g. "add-login-flow")
var isLowerCase = Regex.IsMatch(subject, @"^[a-z0-9][a-z0-9 \-_/]*$");
var isCamelCase = Regex.IsMatch(subject, @"^[a-z][a-zA-Z0-9]*$");
var isKebabCase = Regex.IsMatch(subject, @"^[a-z][a-z0-9\-]*(?: [a-z][a-z0-9\-]*)*$");

if (!isLowerCase && !isCamelCase && !isKebabCase)
{
  Console.ForegroundColor = ConsoleColor.Red;
  Console.WriteLine("Subject must be lower-case, camel-case, or kebab-case");
  Console.ResetColor();
  Console.WriteLine($"Got: '{subject}'");
  return 1;
}

// --- body-max-line-length: 72 ---
// Body starts after the first blank line following the header
var bodyStart = -1;
for (var i = 1; i < lines.Length - 1; i++)
{
  if (lines[i].Trim() == "" && i + 1 < lines.Length)
  {
    bodyStart = i + 1;
    break;
  }
}

if (bodyStart > 0)
{
  for (var i = bodyStart; i < lines.Length; i++)
  {
    var line = lines[i];
    // Skip blank lines and footer references (e.g. "Refs: #123", "BREAKING CHANGE:")
    if (line.Trim() == "" || Regex.IsMatch(line, @"^\w+(?:-\w+)*:"))
      continue;

    if (line.Length > 72)
    {
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine($"Body line too long ({line.Length} > 72 characters)");
      Console.ResetColor();
      Console.WriteLine($"  Line {i + 1}: {line}");
      return 1;
    }
  }
}

// --- footer-max-line-length: 72 ---
// Footer is everything after the last blank line or after body
// Footer tokens: "BREAKING CHANGE:", "Refs:", "Reviewed-by:", etc.
var footerStart = -1;
for (var i = lines.Length - 1; i > 0; i--)
{
  if (lines[i].Trim() == "" && i + 1 < lines.Length)
  {
    footerStart = i + 1;
    break;
  }
}

if (footerStart > 0)
{
  for (var i = footerStart; i < lines.Length; i++)
  {
    var line = lines[i];
    if (line.Trim() == "")
      continue;

    if (line.Length > 72)
    {
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine($"Footer line too long ({line.Length} > 72 characters)");
      Console.ResetColor();
      Console.WriteLine($"  Line {i + 1}: {line}");
      return 1;
    }
  }
}

return 0;
