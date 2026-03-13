namespace Argeez.Infrastructure.DependencyInjection
{
    public interface IFeature
    {
        void Init(WebApplicationBuilder builder);
    }

    public static class FeatureExtensions
    {
        public static WebApplicationBuilder AddFeatures(this WebApplicationBuilder builder)
        {
            var featureType = typeof(IFeature);

            var assemblies = AppDomain.CurrentDomain.GetAssemblies();


            var implementations = assemblies
                .SelectMany(s => s.GetTypes())
                .Where(t => featureType.IsAssignableFrom(t))
                .Where(t => !t.IsAbstract);

            foreach (var implementation in implementations)
            {
                if(implementation is not null)
                {
                    var concreteInstance = Activator.CreateInstance(implementation) as IFeature;
                    concreteInstance?.Init(builder);
                }
                
            }

            return builder;
        }
    }
}
