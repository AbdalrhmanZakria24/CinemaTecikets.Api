
namespace CinemaTecikets.Api
{
    public static class AddConfigration
    {
        public static void RegisterConfg(this IServiceCollection services)
        {
            // Repositories & Services
            services.AddScoped<IRepository<Cinema>, Repository<Cinema>>();
            services.AddScoped<IRepository<Category>, Repository<Category>>();
            services.AddScoped<IRepository<Movie>, Repository<Movie>>();
            services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            services.AddScoped<IRepository<Order>, Repository<Order>>();
            services.AddScoped<IRepository<OrderItem>, Repository<OrderItem>>();
            services.AddScoped<IRepository<Promotion>, Repository<Promotion>>();
            services.AddScoped<IActorImgRapositoy, ActorImgRapositoy>();
            services.AddScoped<IMovieImgRapositoy, MovieImgRapositoy>();
            services.AddScoped<IUnitOfWork,UnitOfWork.UnitOfWork>();
            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IAccountService, Serviece.AccountService>();
            services.AddScoped<IRepository<ApplicationUserOTP>, Repository<ApplicationUserOTP>>();
            services.AddScoped<IDbinitializar, Dbinitializar>();
            services.AddScoped<ITokenServiece, TokenServiece>();
            services.AddScoped<IOrdetItemRapositoy, OrdetItemRapositoy>();

            services.AddTransient<IEmailSender, EmailSendr>();
            services.AddLogging();
            services.AddSignalR();
        }
    }
}
