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
    /// 
    /// <br/><br/>
    /// 
    /// Override this type in sub-class to specify your wanted main pipeline, the Initialize() method of PipelineController
    /// will automatically initialize the corresponding Pipeline object.
    /// </summary>
    protected abstract Type MainPipelineType { get; }
    public Pipeline MainPipeline { get; protected set; } = null!; // Initialized pipeline

    /// <summary>
    /// Type of pipeline to use when reverting the patch done by the main pipeline.
    /// Not all our forms have a revert option, so this is nullable.
    /// <br/><br/>
    /// Override this type in sub-class to specify your wanted patch revert pipeline, the Initialize() method of PipelineController
    /// will automatically initialize the corresponding Pipeline object.
    /// </summary>
    protected virtual Type? RevertPatchPipelineType { get; } = null;
    public Pipeline? RevertPatchPipeline { get; protected set; } // Initialized pipeline

    /// <summary>
    /// Type of pipeline to use when using AutoDiscover. This is not just AutoDiscoverPipeline incase a controller needs a pipeline
    /// with additional steps for this.
    /// 
    /// <br/><br/>
    /// 
    /// Override this type in sub-class to specify your wanted patch revert pipeline, the Initialize() method of PipelineController
    /// will automatically initialize the corresponding Pipeline object.
    /// </summary>
    /// <remarks>
    /// Corresponds to PipelineCategory.AutoDiscover
    /// </remarks>
    protected virtual Type? AutoDiscoverPipelineType { get; } = null;
    public Pipeline? AutoDiscoverPipeline { get; protected set; } // Initialized pipeline

    /// <summary>
    /// Type of pipeline to use when downloading data from the target platform, usually game metadata to show.
    /// 
    /// <br/><br/>
    /// 
    /// Override this type in sub-class to specify your wanted game metadata download pipeline, the Initialize() method of PipelineController
    /// will automatically initialize the corresponding Pipeline object.
    /// </summary>
    protected virtual Type? DownloadGameDataPipelineType { get; } = null;
    public Pipeline? DownloadGameDataPipeline { get; protected set; } // Initialized pipeline

    /// <summary>
    /// The current pipeline being executed (or the last one that was executed), for stuff like progress bars.
    /// </summary>
    public Pipeline CurrentPipeline { get; protected set; } = null!;

    /// <summary>
    /// Contains data like user-entered inputs, AutoDiscover results, and other data shared, used, and partially set by the pipelines.
    /// </summary>
    public PipelineContext Context { get; protected set; } = null!;
    public IPlatformInterface Platform => this.Context.Platform;
    public bool EnableFormControls => this.CurrentPipeline.State != PipelineState.Running;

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

        // Build a dictionary mapping type -> pipeline for both the main type and the additional types.
        // This way we don't need to duplicate execution code, and forms can easily either use hardcoded types,
        // or use the controller's public type properties.
        this.MainPipeline = this.InitializePipeline(this.MainPipelineType)!;
        this.RevertPatchPipeline = this.InitializePipeline(this.RevertPatchPipelineType);
        this.AutoDiscoverPipeline = this.InitializePipeline(this.AutoDiscoverPipelineType);
        this.DownloadGameDataPipeline = this.InitializePipeline(this.DownloadGameDataPipelineType);

        // Set current pipeline to the main one by default.
        Pipeline? defaultPipeline = this.MainPipeline;
        Debug.Assert(defaultPipeline != null);

        this.CurrentPipeline = defaultPipeline;
    }

    private Pipeline? InitializePipeline(Type? type)
    {
        if (type == null) return null;

        Debug.Assert(type.IsAssignableTo(typeof(Pipeline)));
        Pipeline pipeline = (Pipeline)Activator.CreateInstance(type, this)!;
        pipeline.Initialize(this.Context);
        return pipeline;
    }

    public override string ToString()
    {
        return $"'{this.Name}' ({this.GetType().Name})";
    }
}