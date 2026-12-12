using Bunit;
using GraphiteUi.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace GraphiteUi.Tests.Components;

public sealed class UiFileInputTests : GraphiteUiTestContext
{
    private sealed class FileModel
    {
        public IReadOnlyList<IBrowserFile> Files { get; set; } = [];
    }

    private static InputFileContent[] Files(int count) =>
        [.. Enumerable.Range(1, count).Select(i => InputFileContent.CreateFromText("content", $"file{i}.txt"))];

    private IRenderedComponent<UiFileInput> RenderFileInput(
        Action<ComponentParameterCollectionBuilder<UiFileInput>>? configure = null)
    {
        var model = new FileModel();
        return Render<UiFileInput>(ps =>
        {
            ps.Add(p => p.Value, model.Files)
                .Add(p => p.ValueExpression, () => model.Files);
            configure?.Invoke(ps);
        });
    }

    private static void Upload(IRenderedComponent<UiFileInput> cut, int count) =>
        cut.FindComponent<InputFile>().UploadFiles(Files(count));

    [Fact]
    public void Render_Defaults_EmitsRootAndInput()
    {
        var cut = RenderFileInput();

        Assert.NotNull(cut.Find("[data-ui='file-input']"));
        var input = cut.Find("input[type='file'][data-part='input']");
        Assert.False(input.HasAttribute("multiple"));
        Assert.Equal("false", input.GetAttribute("aria-invalid"));
        Assert.Empty(cut.FindAll("[data-part='label']"));
        Assert.Empty(cut.FindAll("[data-part='error']"));
        Assert.Empty(cut.FindAll("[data-part='info']"));
    }

    [Fact]
    public void Render_Label_RendersLabel()
    {
        var cut = RenderFileInput(ps => ps.Add(p => p.Label, "Upload"));

        Assert.Equal("Upload", cut.Find("label[data-part='label']").CompactText());
    }

    [Fact]
    public void Render_Multiple_SetsMultipleAttribute()
    {
        var cut = RenderFileInput(ps => ps.Add(p => p.Multiple, true));

        Assert.True(cut.Find("input[type='file']").HasAttribute("multiple"));
    }

    [Fact]
    public void Render_Disabled_DisablesInput()
    {
        var cut = RenderFileInput(ps => ps.Add(p => p.Disabled, true));

        Assert.True(cut.Find("input[type='file']").HasAttribute("disabled"));
    }

    [Fact]
    public void Upload_SingleFile_InvokesFilesChangedAndShowsInfo()
    {
        IReadOnlyList<IBrowserFile>? changed = null;
        IReadOnlyList<IBrowserFile>? valueChanged = null;

        var cut = RenderFileInput(ps => ps
            .Add(p => p.FilesChanged, (IReadOnlyList<IBrowserFile> files) => changed = files)
            .Add(p => p.ValueChanged, (IReadOnlyList<IBrowserFile> files) => valueChanged = files));
        Upload(cut, 1);

        Assert.Single(changed!);
        Assert.Single(valueChanged!);
        Assert.Equal("file1.txt", changed![0].Name);
        Assert.Equal("1 file(s) selected", cut.Find("[data-part='info']").CompactText());
    }

    [Fact]
    public void Upload_TooManyFilesWhenSingle_ShowsLimitErrorAndSkipsCallback()
    {
        var calls = 0;

        var cut = RenderFileInput(ps => ps
            .Add(p => p.FilesChanged, (IReadOnlyList<IBrowserFile> _) => calls++));
        Upload(cut, 2);

        var error = cut.Find("[data-part='error'][role='alert']");
        Assert.Equal("Select 1 file.", error.CompactText());
        var input = cut.Find("input[type='file']");
        Assert.Equal("true", input.GetAttribute("aria-invalid"));
        Assert.Equal(error.Id, input.GetAttribute("aria-describedby"));
        Assert.Equal(0, calls);
    }

    [Fact]
    public void Upload_MultipleAtLimit_Accepts()
    {
        var calls = 0;

        var cut = RenderFileInput(ps => ps
            .Add(p => p.Multiple, true)
            .Add(p => p.MaxFiles, 2)
            .Add(p => p.FilesChanged, (IReadOnlyList<IBrowserFile> _) => calls++));
        Upload(cut, 2);

        Assert.Equal(1, calls);
        Assert.Equal("2 file(s) selected", cut.Find("[data-part='info']").CompactText());
        Assert.Empty(cut.FindAll("[data-part='error']"));
    }

    [Fact]
    public void Upload_MultipleAboveLimit_ShowsLimitError()
    {
        var cut = RenderFileInput(ps => ps
            .Add(p => p.Multiple, true)
            .Add(p => p.MaxFiles, 2));
        Upload(cut, 3);

        Assert.Equal("Select up to 2 files.", cut.Find("[data-part='error']").CompactText());
    }

    [Fact]
    public void Upload_ZeroMaxFiles_ClampsLimitToOne()
    {
        var cut = RenderFileInput(ps => ps
            .Add(p => p.Multiple, true)
            .Add(p => p.MaxFiles, 0));
        Upload(cut, 2);

        Assert.Equal("Select 1 file.", cut.Find("[data-part='error']").CompactText());
    }

    [Fact]
    public void Upload_AfterError_ValidUploadClearsError()
    {
        var cut = RenderFileInput();
        Upload(cut, 2);
        Assert.Single(cut.FindAll("[data-part='error']"));

        Upload(cut, 1);

        Assert.Empty(cut.FindAll("[data-part='error']"));
        Assert.Equal("false", cut.Find("input[type='file']").GetAttribute("aria-invalid"));
    }

    [Fact]
    public async Task Render_InvalidField_SetsAriaInvalid()
    {
        var model = new FileModel();
        var editContext = new EditContext(model);
        var cut = Render<UiFileInput>(ps => ps
            .AddCascadingValue(editContext)
            .Add(p => p.Value, model.Files)
            .Add(p => p.ValueExpression, () => model.Files));
        Assert.Equal("false", cut.Find("input[type='file']").GetAttribute("aria-invalid"));

        await cut.MarkInvalidAsync(editContext, editContext.Field(nameof(FileModel.Files)));

        Assert.Equal("true", cut.Find("input[type='file']").GetAttribute("aria-invalid"));
    }

    [Fact]
    public void Render_WithoutEditContext_BindsAndReportsValid()
    {
        IReadOnlyList<IBrowserFile>? captured = null;

        var cut = RenderFileInput(ps => ps
            .Add(p => p.ValueChanged, (IReadOnlyList<IBrowserFile> files) => captured = files));
        Upload(cut, 1);

        Assert.Single(captured!);
    }

    [Fact]
    public void Render_ClassAndUnmatchedAttributes_PassThroughUnchanged()
    {
        var cut = RenderFileInput(ps => ps
            .Add(p => p.Class, "file-raw px-2")
            .AddUnmatched("accept", ".png"));

        Assert.Equal("file-raw px-2", cut.Find("[data-ui='file-input']").GetAttribute("class"));
        Assert.Equal(".png", cut.Find("input[type='file']").GetAttribute("accept"));
    }
}
