namespace CvSite.Web.Models;

/// <summary>Data till felsidan för HTTP-statuskoder (404, 403 osv.).</summary>
public class StatusCodeViewModel
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
}
