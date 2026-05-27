namespace KB.SPMS.Service.Commons;

public class BaseDataResponse<T> : BaseResponse
{
    public T? Data { get; set; }
}

public class BasePagedResponse<T> : BaseResponse
{
    public IReadOnlyList<T> Data { get; set; } = [];

    public long Total { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }
}
