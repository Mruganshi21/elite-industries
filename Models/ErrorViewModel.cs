namespace EliteIndustries.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    /// <summary>
    /// The HTTP status being explained, when the page is shown for one (404
    /// through UseStatusCodePagesWithReExecute, or ?code=404 from the static
    /// export). Null for an unhandled exception.
    /// </summary>
    public int? StatusCode { get; set; }

    public bool IsNotFound => StatusCode == 404;
}
