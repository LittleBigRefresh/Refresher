using System.Diagnostics;
using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;
using Refresher.Core.Storage;

namespace Refresher.Core.Patching.Controllers;

/// <summary>
/// Contains pipelines and other model stuff used by a particular patching form or page.
/// </summary>
public abstract class PipelineController : IAccessesPlatform
{
    /// <summary>
    /// Quickly summarizes what the pipelines in this controller do as a whole.
    /// Used by window title bars, and generally as the name of whatever form this controller is used by.
    /// </summary>
    public abstract string Name { get; }

    /// <summary>
    /// Empty = don't do any filtering, show all games regardless of their name
    /// </summary>
    public virtual string[] GameNameWhitelist { get; } = [];

    /// <summary>
    /// Used to create URLs unique to this controller, like the guide page URL, or the join key URL.
    /// </summary>
    public virtual string ShorthandUrlId { get; } = "";
    public string GuideLink => $"https://docs.littlebigrefresh.com/{this.ShorthandUrlId}";

    // These two are only here for compatibility with PipelineForm, may or may not get removed soon,
    // depending on whether we completely replace PipelineForm or not.
    public virtual bool UsesPatchwork => false;
    public virtual TargetPlatform TargetPlatform => TargetPlatform.Any;

    /// <summary>
    /// Type of the pipeline which does the main operation of the form (usually this will be a patch pipeline).
    /// <br/><br/>
    /// 
    /// Override this type in your sub-class to specify your wanted main pipeline, the Initialize() method of PipelineController
    /// will automatically initialize the corresponding Pipeline object.
    /// </summary>
    protected abstract Type MainPipelineType { get; }
    public Pipeline MainPipeline { get; protected set; } = null!; // Holds the automatically initialized pipeline

    /// <summary>
    /// Type of pipeline to use when reverting the patch done by the main pipeline.
    /// Not all our forms have a revert option, so this is nullable and optional.
    /// <br/><br/>
    /// Override this type in your sub-class to specify your wanted patch revert pipeline, the Initialize() method of PipelineController
    /// will automatically initialize the corresponding Pipeline object.
    /// </summary>
    protected virtual Type? RevertPatchPipelineType { get; } = null;
    public Pipeline? RevertPatchPipeline { get; protected set; } // Holds the automatically initialized pipeline, if type is not null

    /// <summary>
    /// Type of pipeline to use when using AutoDiscover. This is not just AutoDiscoverPipeline incase a controller needs a pipeline
    /// with additional steps for this. Not all our forms need any AutoDiscover implementation, so this is nullable and optional.
    /// 
    /// <br/><br/>
    /// 
    /// Override this type in your sub-class to specify your wanted patch revert pipeline, the Initialize() method of PipelineController
    /// will automatically initialize the corresponding Pipeline object.
    /// </summary>
    /// <remarks>
    /// Corresponds to PipelineCategory.AutoDiscover
    /// </remarks>
    protected virtual Type? AutoDiscoverPipelineType { get; } = null;
    public Pipeline? AutoDiscoverPipeline { get; protected set; } // Holds the automatically initialized pipeline, if type is not null


    /// <summary>
    /// Type of pipeline to use to connect to the target platform which you want to patch on, separately from the patch operation, and optionally to handle some things on connection.
    /// Useful to simply validate the user's entered connection data (e.g. console IP address, RPCS3 dev_hdd0 path),
    /// but can also be used for specific stuff to do on connection, like downloading game metadata (incase your patch method requires selecting a game),
    /// or other potential similar tasks.
    /// Not all our forms need to handle or validate connection to a target platform, so this is nullable and optional.
    /// 
    /// <br/><br/>
    /// 
    /// Override this type in your sub-class to specify your wanted game metadata download pipeline, the Initialize() method of PipelineController
    /// will automatically initialize the corresponding Pipeline object.
    /// </summary>
    protected virtual Type? TargetPlatformConnectPipelineType { get; } = null;
    public Pipeline? TargetPlatformConnectPipeline { get; protected set; } // Holds the automatically initialized pipeline, if type is not null

    /// <summary>
    /// The current pipeline being executed (or the last one that was executed), for stuff like progress bars.
    /// </summary>
    public Pipeline CurrentPipeline { get; protected set; } = null!;

    /// <summary>
    /// Contains data like user-entered inputs, AutoDiscover results, and other data shared, used, and partially set by the pipelines.
    /// </summary>
    public PipelineContext Context { get; protected set; } = null!;
    public IPlatformInterface Platform => this.Context.Platform;
    public bool IsAnyPipelineRunning => this.MainPipeline.IsRunning
        || (this.RevertPatchPipeline?.IsRunning ?? false)
        || (this.AutoDiscoverPipeline?.IsRunning ?? false)
        || (this.TargetPlatformConnectPipeline?.IsRunning ?? false);

    public PipelineController()
    {

    }

    public void Initialize(IPlatformInterface platform)
    {
        this.Context = new()
        {
            Platform = platform,
            TargetPlatform = this.TargetPlatform,
            GameNameWhitelist = this.GameNameWhitelist,
            UserInputs = PreviousInputStorage.Inputs ?? new(), // load from file if available
        };

        this.MainPipeline = this.InitializePipeline(this.MainPipelineType)!;
        this.RevertPatchPipeline = this.InitializePipeline(this.RevertPatchPipelineType);
        this.AutoDiscoverPipeline = this.InitializePipeline(this.AutoDiscoverPipelineType);
        this.TargetPlatformConnectPipeline = this.InitializePipeline(this.TargetPlatformConnectPipelineType);

        // Set current pipeline to the main one by default.
        this.CurrentPipeline = this.MainPipeline;
    }

    private Pipeline? InitializePipeline(Type? type)
    {
        if (type == null) return null;

        Debug.Assert(type.IsAssignableTo(typeof(Pipeline)));
        Pipeline pipeline = (Pipeline)Activator.CreateInstance(type)!;
        pipeline.Initialize(this.Context);

        return pipeline;
    }

    /// <remarks>
    /// CurrentPipeline will be set to the given pipeline, and the given pipeline will be executed,
    /// even if it's not part of this controller. Usually, you'd want to get the pipeline you want directly via property,
    /// validate it's not null and is ready (and report to the user if it's not), and then pass it to this method,
    /// so we could automatically set CurrentPipeline to it.
    /// </remarks>
    /// <returns>Whether execution has succeeded</returns>
    public async Task<bool> ExecutePipeline(Pipeline pipeline)
    {
        if (this.IsAnyPipelineRunning)
        {
            this.Platform.ErrorPrompt($"Cannot execute pipeline '{pipeline.Name}' if there are already other pipelines running! Cancel them, and then try again!");
            return false;
        }

        this.CurrentPipeline = pipeline;

        bool success = await pipeline.ExecuteAsync();
        return success;
    }

    public void ResetAll()
    {
        this.MainPipeline.Reset();
        this.RevertPatchPipeline?.Reset();
        this.AutoDiscoverPipeline?.Reset();
        this.TargetPlatformConnectPipeline?.Reset();
    }

    public override string ToString()
    {
        return $"'{this.Name}' ({this.GetType().Name})";
    }
}