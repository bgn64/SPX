using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace SPX.UI.ViewModels.Panels;

public partial class InstructionsPanelViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "Instructions";

    [ObservableProperty]
    private string _selectedFunction = "ProcessFrame";

    [ObservableProperty]
    private string _module = "myapp.exe";

    [ObservableProperty]
    private int _totalSamples = 12456;

    public ObservableCollection<InstructionItem> Instructions { get; } = new();

    public InstructionsPanelViewModel()
    {
        // Sample data
        Instructions.Add(new InstructionItem { Address = "0x00401120", Instruction = "push rbp", Samples = 156, Percentage = 1.3 });
        Instructions.Add(new InstructionItem { Address = "0x00401121", Instruction = "mov rbp, rsp", Samples = 89, Percentage = 0.7 });
        Instructions.Add(new InstructionItem { Address = "0x00401124", Instruction = "sub rsp, 0x40", Samples = 34, Percentage = 0.3 });
        Instructions.Add(new InstructionItem { Address = "0x00401128", Instruction = "call UpdateGameLogic", Samples = 3456, Percentage = 27.7 });
        Instructions.Add(new InstructionItem { Address = "0x0040112D", Instruction = "test eax, eax", Samples = 78, Percentage = 0.6 });
        Instructions.Add(new InstructionItem { Address = "0x0040112F", Instruction = "je 0x00401145", Samples = 23, Percentage = 0.2 });
        Instructions.Add(new InstructionItem { Address = "0x00401131", Instruction = "call RenderScene", Samples = 5234, Percentage = 42.0 });
        Instructions.Add(new InstructionItem { Address = "0x00401136", Instruction = "mov rcx, [rbp+0x10]", Samples = 234, Percentage = 1.9 });
        Instructions.Add(new InstructionItem { Address = "0x0040113A", Instruction = "call ProcessInput", Samples = 891, Percentage = 7.2 });
        Instructions.Add(new InstructionItem { Address = "0x0040113F", Instruction = "xor eax, eax", Samples = 45, Percentage = 0.4 });
    }
}

public class InstructionItem
{
    public string Address { get; set; } = string.Empty;
    public string Instruction { get; set; } = string.Empty;
    public int Samples { get; set; }
    public double Percentage { get; set; }
}
