using Demo1.CustomMiddlewares;

namespace Demo1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            app.UseMiddleware<RequestTimingMiddleware>();

            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Hello1");
            //    await next(context);
            //    Console.WriteLine("Bye1");
            //});
            //app.Use(async (context, next) =>
            //{
            //    Console.WriteLine("Hello2");
            //    await next(context);
            //    Console.WriteLine("Bye2");
            //});
            //app.Run();
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //Middelwares
            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapControllerRoute(
                name: "Members",
                pattern: "Players/{action}",
                defaults: new
                {
                    Controllers="Members",
                    action="Index"
                }
                  );    

            app.Run();
        }
    }
}
