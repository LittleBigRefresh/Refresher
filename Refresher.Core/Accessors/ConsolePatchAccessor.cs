namespace Refresher.Core.Accessors;

public class ConsolePatchAccessor : FTPPatchAccessor, IDisposable
{
    public readonly Lazy<byte[]?> IdpsFile;

    public ConsolePatchAccessor(string remoteIp) : base(remoteIp, 0)
    {
        this.IdpsFile = new Lazy<byte[]?>(this.GetIdps);
    }
    
    private byte[]? GetIdps()
    {
        RefresherState.Logger.LogInfo(LogType.IDPS, "Getting IDPS from the console...");
        UriBuilder idpsPs3 = new("http", this._remoteIp, 80, "idps.ps3");
        UriBuilder idpsHex = new("http", this._remoteIp, 80, "dev_hdd0/idps.hex");
        UriBuilder idpsHexUsb = new("http", this._remoteIp, 80, "dev_usb000/idps.hex");
        
        HttpClient httpClient = new();
        
        HttpResponseMessage? response = this.IdpsRequestStep("Triggering generation of IDPS file", httpClient, idpsPs3.Uri);
        if (response == null) return null;

        response = this.IdpsRequestStep("Downloading IDPS hex (HDD)", httpClient, idpsHex.Uri);
        response ??= this.IdpsRequestStep("Downloading IDPS hex (USB)", httpClient, idpsHexUsb.Uri);
        
        //Return the IDPS key
        return response?.Content.ReadAsByteArrayAsync().Result;
    }
    
    private HttpResponseMessage? IdpsRequestStep(ReadOnlySpan<char> stepName, HttpClient client, Uri uri)
    {
        HttpResponseMessage response;
        
        RefresherState.Logger.LogDebug(LogType.IDPS, $"  {stepName} ({uri.AbsolutePath})");
        try
        {
            response = client.GetAsync(uri).Result;
        }
        catch (AggregateException aggregate)
        {
            aggregate.Handle(HandleIdpsRequestError);
            return null;
        }
        catch (Exception e)
        {
            if (!HandleIdpsRequestError(e))
            {
                RefresherState.Logger.LogError(LogType.IDPS, $"Couldn't fetch the IDPS from the PS3 because of an unknown error: {e}");
                SentrySdk.CaptureException(e);
            }
            return null;
        }
        RefresherState.Logger.LogDebug(LogType.IDPS, $"    {(int)response.StatusCode} {response.StatusCode} (success: {response.IsSuccessStatusCode})");
        
        if (!response.IsSuccessStatusCode)
        {
            RefresherState.Logger.LogError(LogType.IDPS, $"Couldn't fetch the IDPS from the PS3 because of a bad status code: {response.StatusCode}");
            RefresherState.Logger.LogDebug(LogType.IDPS, response.Content.ReadAsStringAsync().Result);
            return null;
        }
        
        return response;
    }

    private static bool HandleIdpsRequestError(Exception inner)
    {
        if (inner is HttpRequestException httpException)
        {
            RefresherState.Logger.LogError(LogType.IDPS, $"Couldn't fetch the IDPS from the PS3 because we couldn't make the request: {httpException.Message}");
            return true;
        }

        return false;
    }
}