namespace KB.SPMS.Service.Contracts;

public interface IBaseCommandService<TResponse, TRequest>
{
    Task<TResponse> RunAsync(TRequest request);
}
