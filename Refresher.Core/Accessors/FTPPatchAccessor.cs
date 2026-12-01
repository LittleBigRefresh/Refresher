using FluentFTP;
using Refresher.Core.Exceptions;

namespace Refresher.Core.Accessors;

public abstract class FTPPatchAccessor : PatchAccessor, IDisposable
{
    protected readonly FtpClient _client;
    protected const string BasePath = "/dev_hdd0/";
    protected readonly string _remoteIp;
    protected readonly int _remotePort;

    public FTPPatchAccessor(string remoteIp, int remotePort)
    {
        this._remoteIp = remoteIp;
        this._remotePort = remotePort;
        
        this._client = new FtpClient(remoteIp, "anonymous", "", remotePort);
        this._client.Config.LogToConsole = true;
        this._client.Config.ConnectTimeout = 10000;
        
        FtpProfile? profile = this._client.AutoConnect();
        if (profile == null) throw new FTPConnectionFailureException();
    }

    private static string GetPath(string path)
    {
        if (Path.IsPathRooted(path)) return path;
        return BasePath + path;
    }

    public override bool Available => this._client?.IsAuthenticated ?? false;
    public override bool DirectoryExists(string path) => this._client.DirectoryExists(GetPath(path));

    public override bool FileExists(string path) => this._client.FileExists(GetPath(path));

    public override IEnumerable<string> GetDirectoriesInDirectory(string path) =>
        this._client.GetListing(GetPath(path))
            .Where(l => l.Type == FtpObjectType.Directory)
            .Select(l => l.FullName);

    public override IEnumerable<string> GetFilesInDirectory(string path) =>
        this._client.GetListing(GetPath(path))
            .Where(l => l.Type == FtpObjectType.File)
            .Select(l => l.FullName);

    public override Stream OpenRead(string path)
    {
        MemoryStream ms = new();
        this._client.DownloadStream(ms, GetPath(path));
        ms.Seek(0, SeekOrigin.Begin);
        return ms;
        
        // technically we can use a stream directly but this uses a lot more requests
        // and webman doesnt like that, it tends to just slow down to a crawl after a bunch of them :(
        // return this._client.OpenRead(GetPath(path));
    }

    public override Stream OpenWrite(string path) => this._client.OpenWrite(GetPath(path), FtpDataType.Binary, false);

    public override void RemoveFile(string path) => this._client.DeleteFile(GetPath(path));
    public override void CreateDirectory(string path) => this._client.CreateDirectory(GetPath(path), false);

    public void Dispose()
    {
        this._client.Dispose();
        GC.SuppressFinalize(this);
    }
}