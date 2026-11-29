namespace Project5ApiSoccer.WebUI.Dtos.ProdutcDtos
{
    public class CreateProductDto
    {
        public string ProductName { get; set; }
        public int ProductStock { get; set; }
        public decimal ProductPrice { get; set; }
        public int CategoryId { get; set; }

    }
}
