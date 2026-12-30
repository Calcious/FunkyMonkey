namespace FunkyMonkey.UI
{
    /// <summary>The button that ends a scene in the Shrine, in the lower right corner. Never takes input itself.</summary>
    public sealed class SkipHint : UiScreen
    {
        protected override int Order => 21;
        protected override bool Modal => false;
        protected override void Build() => UiKit.Prompts(Frame).Add(PromptAction.Back, "Skip");
    }
}
