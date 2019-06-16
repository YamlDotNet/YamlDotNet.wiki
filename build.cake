#addin "nuget:?package=Markdig&version=0.17.0"

using Markdig;
using Markdig.Renderers.Normalize;

var target = Argument("target", "Default");

Task("Update-Samples")
    .DoesForEach(GetFiles("Serialization.Serializer.md"), file =>
    {
        Information("Processing {0}", file);
        
        var markdown = System.IO.File.ReadAllText(file.ToString());
        var pipeline = new MarkdownPipelineBuilder().Build();
        var document = Markdown.Parse(markdown, pipeline, null);

        var renderer = new NormalizeRenderer(Console.Out);
        renderer.Render(document);
    });

Task("Default")
    .IsDependentOn("Update-Samples");

RunTarget(target);
