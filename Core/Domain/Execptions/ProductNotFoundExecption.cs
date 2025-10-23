namespace Domain.Execptions
{
    public class ProductNotFoundExecption : NotFoundExpection
    {
        public ProductNotFoundExecption(int id) :
            base($"Product With id {id} not found")
        {

        }
    }
}
