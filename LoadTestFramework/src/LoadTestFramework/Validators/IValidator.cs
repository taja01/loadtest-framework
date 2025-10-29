namespace LoadTestFramework.Validators
{
    public interface IValidator
    {
        Task<bool> ValidateAsync(HttpResponseMessage response);
    }
}
