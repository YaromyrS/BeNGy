using Microsoft.VisualStudio.Extensibility.UI;

namespace BeNGy.VisualStudio;

/// <summary>Visual Studio draws BranchControl.xaml in its own process and sends back what is typed.</summary>
internal sealed class BranchControl(BranchForm form) : RemoteUserControl(form);
