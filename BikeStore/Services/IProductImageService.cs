namespace BikeStore.Web.Services
{
    public interface IProductImageService
    {
        string ResolveImage(string productName, string brandName);
    }
}
