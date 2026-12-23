using OptimaSyncApp.Core.Models.Sales;

namespace OptimaSyncApp.Dtos.ProductResources
{
    public class ProductResponse
    {
        public ProductModel ProductModel;
        public ProductResponse(ProductModel productModel)
        {
            ProductModel = productModel;
        }
        public Guid Id => ProductModel.Id;
        public string Name => ProductModel.Name;
        public string Description => ProductModel.Description;
        public string Price => ProductModel.Price;

    }
}
