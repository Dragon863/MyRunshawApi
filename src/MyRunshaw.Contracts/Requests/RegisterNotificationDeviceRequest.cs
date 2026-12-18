namespace MyRunshaw.Contracts.Requests;

public class RegisterNotificationDeviceRequest
{
    [System.ComponentModel.DataAnnotations.MaxLength(256)]
    public string? Fid { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(4096)]
    public string? Token { get; set; }
    public string? Name { get; set; }
    public string? Platform { get; set; }
    public string? AppVersion { get; set; }
}
