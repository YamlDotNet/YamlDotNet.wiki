#addin "nuget:?package=Markdig&version=0.17.0"

using Markdig;
using Markdig.Helpers;
using Markdig.Renderers.Normalize;
using Markdig.Syntax;

var target = Argument("target", "Default");

Task("Update-Samples")
    .DoesForEach(GetFiles("*.md"), file =>
    {
        Information("Processing {0}", file);

        System.IO.File.WriteAllText("./samples-runner/input", "");
        
        var markdown = System.IO.File.ReadAllText(file.ToString());
        var pipeline = new MarkdownPipelineBuilder().Build();
        var document = Markdown.Parse(markdown, pipeline, null);

        var codeBlocks = Flatten(document)
            .OfType<FencedCodeBlock>()
            .Select(b => new
            {
                Block = b,
                Language = b.Info,
                Arguments = b.Arguments
                    .Split(' ')
                    .Select(a => a.Split('='))
                    .Select(a => new
                    {
                        Key = a.First(),
                        Value = a.Skip(1).FirstOrDefault()
                    })
                    .ToList(),
            })
            .ToList();

        var previousCodeBlock = codeBlocks.FirstOrDefault();
        foreach (var codeBlock in codeBlocks)
        {
            // Information("Block {0} args: {1}", codeBlock.Language, string.Join(',', codeBlock.Arguments.Select(a => $"{a.Key}:{a.Value}")));

            if (codeBlock.Arguments.Any(a => a.Key == "input"))
            {
                System.IO.File.WriteAllText("./samples-runner/input", codeBlock.Block.Lines.ToString());
            }

            if (codeBlock.Arguments.Any(a => a.Key == "output"))
            {
                var includes = previousCodeBlock.Arguments
                    .Where(a => a.Key == "include")
                    .Select(a => codeBlocks
                        .SingleOrDefault(b => b.Arguments.Any(s => s.Key == "id" && s.Value == a.Value))
                        ?? throw new KeyNotFoundException($"Block '{a.Value}' not found")
                    )
                    .Select(b => RenderCodeBlock(b.Block, file));

                var program = TransformTextFile("./samples-runner/Program.cs.template", "«", "»")
                    .WithToken("main", RenderCodeBlock(previousCodeBlock.Block, file))
                    .WithToken("includes", string.Join("\n", includes))
                    .ToString();

                System.IO.File.WriteAllText("./samples-runner/Program.cs", program);

                IEnumerable<string> standardOutput;
                var exitCode = StartProcess(
                    "dotnet",
                    new ProcessSettings {
                        Arguments = "run",
                        RedirectStandardOutput = true,
                        WorkingDirectory = Directory("./samples-runner")
                    },
                    out standardOutput
                );

                if (exitCode == 0)
                {
                    codeBlock.Block.Lines.Clear();
                    foreach (var line in standardOutput)
                    {
                        codeBlock.Block.Lines.Add(new StringSlice(line));
                    }
                }
                else
                {
                    foreach (var line in standardOutput)
                    {
                        Error("{0}", line);
                    }

                    throw new Exception("Compilation failed");
                }
            }

            previousCodeBlock = codeBlock;
        }

        using (var output = System.IO.File.CreateText(file.ToString()))
        {
            var renderer = new NormalizeRenderer(output);
            renderer.Render(document);
        }
    });

IEnumerable<MarkdownObject> Flatten(MarkdownObject obj)
{
    yield return obj;

    if (obj is ContainerBlock container)
    {
        foreach (var child in container)
        {
            foreach (var descendent in Flatten(child))
            {
                yield return descendent;
            }
        }
    }
}

string RenderCodeBlock(FencedCodeBlock codeBlock, FilePath sourceFile)
{
    return $"#line {codeBlock.Line + 2} \"{sourceFile}\"\n{codeBlock.Lines}";
}

Task("Default")
    .IsDependentOn("Update-Samples");

RunTarget(target);
