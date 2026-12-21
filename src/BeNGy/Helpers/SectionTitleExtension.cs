namespace BeNGy.Helpers;

/// <summary>
/// A settings section title in capitals, cased by the rules of the app's
/// language: <c>Text="{helpers:SectionTitle Text={x:Static res:Strings.X}}"</c>.
/// Label.TextTransform uses invariant casing, which keeps the accents Greek
/// capitals drop and turns the Turkish i into I instead of İ.
/// </summary>
[ContentProperty(nameof(Text))]
[AcceptEmptyServiceProvider]
public sealed class SectionTitleExtension : IMarkupExtension<string>
{
    public string Text { get; set; } = string.Empty;

    public string ProvideValue(IServiceProvider serviceProvider) =>
        DisplayText.Uppercase(Text, CultureInfo.CurrentUICulture);

    object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider) => ProvideValue(serviceProvider);
}
