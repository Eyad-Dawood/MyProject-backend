namespace MyProject.Api.Contracts.Requests.Common;

public  record ConcurrencyRequest
{
    public string RowVersion { get; set; } = string.Empty;
}