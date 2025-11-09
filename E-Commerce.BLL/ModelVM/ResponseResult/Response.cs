namespace E_Commerce.BLL.ModelVM.ResponseResult
{
    public record Response<T>(T result, string errorMessage, bool IsHaveError);
}
