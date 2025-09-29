public class MyClass
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllersWithViews();
        var app = builder.Build();
        app.UseStaticFiles();
        //app.MapGet("/", () => "Hello World!");
        app.MapControllerRoute(name: "/", pattern: "{Controller=home}/{Action=index}/{id?}/{name?}");
        app.Run();
    }
}