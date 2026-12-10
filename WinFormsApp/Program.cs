
using project.BusinessLayer;
using project.DataLayer.Configuration;
using System.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WinFormsApp.Forms;

namespace WinFormsApp;

internal static class Program
{
    // نمونه واحد ServiceProvider برای کل برنامه
    internal static IServiceProvider Services { get; private set; } = default!;

    /// <summary>
    /// ساخت فرم به همراه تزریق وابستگی ها
    /// </summary>
    internal static TForm ResolveForm<TForm>() where TForm : Form
    {
        return ActivatorUtilities.CreateInstance<TForm>(Services);
    }

    /// <summary>
    /// نمایش فرم به صورت Child داخل فرم والد
    /// </summary>
    internal static void ShowChildForm<TForm>(Form parent) where TForm : Form
    {
        TForm form = ResolveForm<TForm>();
        form.MdiParent = parent;
        form.Show();
    }

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Services = ConfigureServices();

        Application.Run(ResolveForm<LoginForm>());
    }

    private static IServiceProvider ConfigureServices()
    {
        ServiceCollection services = new ServiceCollection();

        // ثبت منطق کسب و کار و دسترسی به داده
        services.AddBusinessLayer(CreateDatabaseOptions());

        // ثبت فرم ها
        services.AddTransient<LoginForm>();
        services.AddTransient<LayOutForm>();
        services.AddTransient<RegisterUserForm>();
        services.AddTransient<UserListForm>();
        services.AddTransient<AddTermForm>();
        services.AddTransient<TermListForm>();

        return services.BuildServiceProvider();
    }

    private static DatabaseOptions CreateDatabaseOptions()
    {
        string? connectionString =
            ConfigurationManager.ConnectionStrings["ProjectCSharpDB"]?.ConnectionString;

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ConfigurationErrorsException(
                "Connection String با نام ProjectCSharpDB یافت نشد.");

        return new DatabaseOptions
        {
            ConnectionString = connectionString
        };
    }
}
