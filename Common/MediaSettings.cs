namespace KryptonApi_EFCore.Common;

public class MediaSettings
{
    public string Provider { get; set; } = "Local";

    public long MaxVideoBytes { get; set; } = 15 * 1024 * 1024;

    public string[] AllowedVideoContentTypes { get; set; } = ["video/mp4", "video/webm"];
}
