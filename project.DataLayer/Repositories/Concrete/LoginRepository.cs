using System.Reflection;
using System.Text;
using project.DataLayer.Repositories.Abstract;

namespace project.DataLayer.Repositories.Concrete;

public sealed class LoginRepository : ILoginRepository
{
    private const string ResourceName = "project.DataLayer.Data.MockData.logins.txt";
    private static readonly char[] RowSeparator = { ',' };

    public Dictionary<string, string> GetLogins()
    {
        Dictionary<string, string> logins = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (string row in ReadResourceLines())
        {
            if (string.IsNullOrWhiteSpace(row))
                continue;

            string[] login = row.Split(RowSeparator, StringSplitOptions.TrimEntries);

            if (login.Length < 2)
                continue;

            logins[login[0]] = login[1];
        }

        return logins;
    }

    private static string[] ReadResourceLines()
    {
        Assembly assembly = typeof(LoginRepository).Assembly;

        using Stream? stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("منبع اطلاعات ورود یافت نشد.");

        using StreamReader reader = new StreamReader(stream, Encoding.UTF8);

        return reader.ReadToEnd().Split(
            '\n',
            StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
    }
}
