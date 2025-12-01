using SPX.Core.Models;

namespace SPX.Core;

/// <summary>
/// Mock implementation of <see cref="IEtlProcessAnalysis"/> that provides sample data for UI development.
/// </summary>
public class MockEtlProcessAnalysis : IEtlProcessAnalysis
{
    private readonly List<Module> _modules;
    private readonly List<Function> _functions;
    private readonly List<CallStack> _callStacks;
    private readonly List<ThreadInfo> _threads;
    private readonly List<TimelineEvent> _timelineEvents;
    private readonly List<CallTreeNode> _callTree;

    public MockEtlProcessAnalysis(string filePath = "sample.etl", int processId = 1234)
    {
        FilePath = filePath;
        ProcessId = processId;
        ProcessName = "SampleApp.exe";
        TotalSamples = 125000;
        TraceDuration = 10000.0; // 10 seconds
        TraceStartTime = DateTime.Now.AddSeconds(-10);

        _modules = CreateMockModules();
        _functions = CreateMockFunctions();
        _callStacks = CreateMockCallStacks();
        _threads = CreateMockThreads();
        _timelineEvents = CreateMockTimelineEvents();
        _callTree = CreateMockCallTree();
    }

    public string FilePath { get; }
    public int ProcessId { get; }
    public string ProcessName { get; }
    public long TotalSamples { get; }
    public double TraceDuration { get; }
    public DateTime TraceStartTime { get; }
    public IReadOnlyList<Module> Modules => _modules;
    public IReadOnlyList<Function> Functions => _functions;
    public IReadOnlyList<CallStack> CallStacks => _callStacks;
    public IReadOnlyList<ThreadInfo> Threads => _threads;
    public IReadOnlyList<TimelineEvent> TimelineEvents => _timelineEvents;

    public FunctionDetails? GetFunctionDetails(Function function)
    {
        // Return mock function details
        return new FunctionDetails
        {
            Function = function,
            Instructions = CreateMockInstructions(),
            BasicBlocks = CreateMockBasicBlocks(),
            Callees = CreateMockFunctionCalls(function.Name, true),
            Callers = CreateMockFunctionCalls(function.Name, false),
            SourceFileContent = "// Sample source code\nint main() {\n    return 0;\n}",
            SourceLineSamples = new Dictionary<int, long>
            {
                { 1, 100 },
                { 2, 5000 },
                { 3, 200 }
            }
        };
    }

    public IReadOnlyList<CallTreeNode> GetCallTree()
    {
        return _callTree;
    }

    public IEnumerable<Function> GetFunctionsByModule(string moduleName)
    {
        return _functions.Where(f => f.ModuleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<CallStack> GetCallStacksByThread(int threadId)
    {
        return _callStacks.Where(cs => cs.ThreadIds.Contains(threadId));
    }

    public IEnumerable<TimelineEvent> GetTimelineEventsByThread(int threadId)
    {
        return _timelineEvents.Where(e => e.ThreadId == threadId);
    }

    private List<Module> CreateMockModules()
    {
        return new List<Module>
        {
            new Module
            {
                Name = "SampleApp.exe",
                Path = @"C:\Apps\SampleApp.exe",
                SampleCount = 45000,
                Percentage = 36.0,
                InclusiveTime = 3600.0,
                ExclusiveTime = 1200.0,
                BaseAddress = 0x00400000,
                Size = 2048576
            },
            new Module
            {
                Name = "ntdll.dll",
                Path = @"C:\Windows\System32\ntdll.dll",
                SampleCount = 35000,
                Percentage = 28.0,
                InclusiveTime = 2800.0,
                ExclusiveTime = 800.0,
                BaseAddress = 0x77000000,
                Size = 1835008
            },
            new Module
            {
                Name = "kernel32.dll",
                Path = @"C:\Windows\System32\kernel32.dll",
                SampleCount = 25000,
                Percentage = 20.0,
                InclusiveTime = 2000.0,
                ExclusiveTime = 600.0,
                BaseAddress = 0x76000000,
                Size = 1048576
            },
            new Module
            {
                Name = "user32.dll",
                Path = @"C:\Windows\System32\user32.dll",
                SampleCount = 15000,
                Percentage = 12.0,
                InclusiveTime = 1200.0,
                ExclusiveTime = 400.0,
                BaseAddress = 0x75000000,
                Size = 1572864
            },
            new Module
            {
                Name = "gdi32.dll",
                Path = @"C:\Windows\System32\gdi32.dll",
                SampleCount = 5000,
                Percentage = 4.0,
                InclusiveTime = 400.0,
                ExclusiveTime = 200.0,
                BaseAddress = 0x74000000,
                Size = 786432
            }
        };
    }

    private List<Function> CreateMockFunctions()
    {
        return new List<Function>
        {
            new Function
            {
                Name = "ProcessMainLoop",
                ModuleName = "SampleApp.exe",
                SampleCount = 25000,
                Percentage = 20.0,
                InclusiveTime = 2000.0,
                ExclusiveTime = 500.0,
                RelativeVirtualAddress = 0x1000,
                Size = 512
            },
            new Function
            {
                Name = "RenderFrame",
                ModuleName = "SampleApp.exe",
                SampleCount = 15000,
                Percentage = 12.0,
                InclusiveTime = 1200.0,
                ExclusiveTime = 300.0,
                RelativeVirtualAddress = 0x2000,
                Size = 768
            },
            new Function
            {
                Name = "NtWaitForSingleObject",
                ModuleName = "ntdll.dll",
                SampleCount = 12000,
                Percentage = 9.6,
                InclusiveTime = 960.0,
                ExclusiveTime = 960.0,
                RelativeVirtualAddress = 0x50000,
                Size = 256
            },
            new Function
            {
                Name = "UpdatePhysics",
                ModuleName = "SampleApp.exe",
                SampleCount = 10000,
                Percentage = 8.0,
                InclusiveTime = 800.0,
                ExclusiveTime = 600.0,
                RelativeVirtualAddress = 0x3000,
                Size = 1024,
                SourceFile = @"C:\Source\Physics.cpp",
                SourceLineNumber = 45
            },
            new Function
            {
                Name = "memcpy",
                ModuleName = "ntdll.dll",
                SampleCount = 8000,
                Percentage = 6.4,
                InclusiveTime = 640.0,
                ExclusiveTime = 640.0,
                RelativeVirtualAddress = 0x60000,
                Size = 128
            },
            new Function
            {
                Name = "DrawElements",
                ModuleName = "user32.dll",
                SampleCount = 7500,
                Percentage = 6.0,
                InclusiveTime = 600.0,
                ExclusiveTime = 450.0,
                RelativeVirtualAddress = 0x10000,
                Size = 896
            },
            new Function
            {
                Name = "GetMessage",
                ModuleName = "user32.dll",
                SampleCount = 6000,
                Percentage = 4.8,
                InclusiveTime = 480.0,
                ExclusiveTime = 480.0,
                RelativeVirtualAddress = 0x11000,
                Size = 384
            }
        };
    }

    private List<CallStack> CreateMockCallStacks()
    {
        return new List<CallStack>
        {
            new CallStack
            {
                Id = 1,
                SampleCount = 15000,
                Percentage = 12.0,
                ThreadIds = new List<int> { 1234 },
                Frames = new List<CallStackFrame>
                {
                    new CallStackFrame { Depth = 0, FunctionName = "NtWaitForSingleObject", ModuleName = "ntdll.dll", InstructionPointer = 0x77050000 },
                    new CallStackFrame { Depth = 1, FunctionName = "GetMessage", ModuleName = "user32.dll", InstructionPointer = 0x75011000 },
                    new CallStackFrame { Depth = 2, FunctionName = "ProcessMainLoop", ModuleName = "SampleApp.exe", InstructionPointer = 0x00401000 }
                }
            },
            new CallStack
            {
                Id = 2,
                SampleCount = 10000,
                Percentage = 8.0,
                ThreadIds = new List<int> { 1234 },
                Frames = new List<CallStackFrame>
                {
                    new CallStackFrame { Depth = 0, FunctionName = "memcpy", ModuleName = "ntdll.dll", InstructionPointer = 0x77060000 },
                    new CallStackFrame { Depth = 1, FunctionName = "UpdatePhysics", ModuleName = "SampleApp.exe", InstructionPointer = 0x00403000, SourceFile = @"C:\Source\Physics.cpp", LineNumber = 67 },
                    new CallStackFrame { Depth = 2, FunctionName = "ProcessMainLoop", ModuleName = "SampleApp.exe", InstructionPointer = 0x00401000 }
                }
            },
            new CallStack
            {
                Id = 3,
                SampleCount = 8000,
                Percentage = 6.4,
                ThreadIds = new List<int> { 1234, 5678 },
                Frames = new List<CallStackFrame>
                {
                    new CallStackFrame { Depth = 0, FunctionName = "DrawElements", ModuleName = "user32.dll", InstructionPointer = 0x75010000 },
                    new CallStackFrame { Depth = 1, FunctionName = "RenderFrame", ModuleName = "SampleApp.exe", InstructionPointer = 0x00402000 },
                    new CallStackFrame { Depth = 2, FunctionName = "ProcessMainLoop", ModuleName = "SampleApp.exe", InstructionPointer = 0x00401000 }
                }
            }
        };
    }

    private List<ThreadInfo> CreateMockThreads()
    {
        return new List<ThreadInfo>
        {
            new ThreadInfo
            {
                ThreadId = 1234,
                Name = "Main Thread",
                SampleCount = 95000,
                CpuPercentage = 76.0,
                ActiveTime = 7600.0,
                StartTime = 0.0,
                EndTime = 10000.0
            },
            new ThreadInfo
            {
                ThreadId = 5678,
                Name = "Worker Thread 1",
                SampleCount = 20000,
                CpuPercentage = 16.0,
                ActiveTime = 1600.0,
                StartTime = 100.0,
                EndTime = 9500.0
            },
            new ThreadInfo
            {
                ThreadId = 9012,
                Name = "Worker Thread 2",
                SampleCount = 10000,
                CpuPercentage = 8.0,
                ActiveTime = 800.0,
                StartTime = 200.0,
                EndTime = 8000.0
            }
        };
    }

    private List<TimelineEvent> CreateMockTimelineEvents()
    {
        var events = new List<TimelineEvent>();
        var random = new Random(42); // Fixed seed for consistent mock data

        // Generate timeline events for main thread
        for (int i = 0; i < 50; i++)
        {
            events.Add(new TimelineEvent
            {
                ThreadId = 1234,
                StartTime = i * 200.0,
                Duration = 150.0 + random.Next(0, 50),
                EventType = "Running",
                CpuCore = random.Next(0, 8)
            });
        }

        // Generate timeline events for worker threads
        for (int i = 0; i < 30; i++)
        {
            events.Add(new TimelineEvent
            {
                ThreadId = 5678,
                StartTime = i * 300.0 + 100.0,
                Duration = 100.0 + random.Next(0, 50),
                EventType = i % 3 == 0 ? "Waiting" : "Running",
                CpuCore = i % 3 == 0 ? null : random.Next(0, 8)
            });
        }

        return events;
    }

    private List<CallTreeNode> CreateMockCallTree()
    {
        var root = new CallTreeNode
        {
            FunctionName = "ProcessMainLoop",
            ModuleName = "SampleApp.exe",
            ExclusiveSamples = 5000,
            InclusiveSamples = 125000,
            InclusivePercentage = 100.0,
            ExclusivePercentage = 4.0,
            InclusiveTime = 10000.0,
            ExclusiveTime = 400.0
        };

        var renderFrame = new CallTreeNode
        {
            FunctionName = "RenderFrame",
            ModuleName = "SampleApp.exe",
            ExclusiveSamples = 3000,
            InclusiveSamples = 30000,
            InclusivePercentage = 24.0,
            ExclusivePercentage = 2.4,
            InclusiveTime = 2400.0,
            ExclusiveTime = 240.0,
            Parent = root
        };

        var updatePhysics = new CallTreeNode
        {
            FunctionName = "UpdatePhysics",
            ModuleName = "SampleApp.exe",
            ExclusiveSamples = 6000,
            InclusiveSamples = 18000,
            InclusivePercentage = 14.4,
            ExclusivePercentage = 4.8,
            InclusiveTime = 1440.0,
            ExclusiveTime = 480.0,
            Parent = root
        };

        var drawElements = new CallTreeNode
        {
            FunctionName = "DrawElements",
            ModuleName = "user32.dll",
            ExclusiveSamples = 7500,
            InclusiveSamples = 15000,
            InclusivePercentage = 12.0,
            ExclusivePercentage = 6.0,
            InclusiveTime = 1200.0,
            ExclusiveTime = 600.0,
            Parent = renderFrame
        };

        var memcpy = new CallTreeNode
        {
            FunctionName = "memcpy",
            ModuleName = "ntdll.dll",
            ExclusiveSamples = 8000,
            InclusiveSamples = 8000,
            InclusivePercentage = 6.4,
            ExclusivePercentage = 6.4,
            InclusiveTime = 640.0,
            ExclusiveTime = 640.0,
            Parent = updatePhysics
        };

        root.Children.Add(renderFrame);
        root.Children.Add(updatePhysics);
        renderFrame.Children.Add(drawElements);
        updatePhysics.Children.Add(memcpy);

        return new List<CallTreeNode> { root };
    }

    private List<Instruction> CreateMockInstructions()
    {
        return new List<Instruction>
        {
            new Instruction
            {
                Address = 0x00401000,
                Offset = 0,
                Mnemonic = "push",
                Operands = "rbp",
                Bytes = new byte[] { 0x55 },
                SampleCount = 10,
                Percentage = 0.1,
                Time = 0.08
            },
            new Instruction
            {
                Address = 0x00401001,
                Offset = 1,
                Mnemonic = "mov",
                Operands = "rbp, rsp",
                Bytes = new byte[] { 0x48, 0x89, 0xE5 },
                SampleCount = 5,
                Percentage = 0.05,
                Time = 0.04
            },
            new Instruction
            {
                Address = 0x00401004,
                Offset = 4,
                Mnemonic = "call",
                Operands = "UpdatePhysics",
                Bytes = new byte[] { 0xE8, 0x00, 0x10, 0x00, 0x00 },
                SampleCount = 5000,
                Percentage = 50.0,
                Time = 400.0,
                SourceLine = 45
            }
        };
    }

    private List<BasicBlock> CreateMockBasicBlocks()
    {
        var block1 = new BasicBlock
        {
            Id = "B1",
            StartAddress = 0x00401000,
            EndAddress = 0x00401010,
            SampleCount = 100,
            Percentage = 1.0,
            Time = 8.0,
            Successors = new List<string> { "B2", "B3" },
            IsHotPath = true
        };

        var block2 = new BasicBlock
        {
            Id = "B2",
            StartAddress = 0x00401010,
            EndAddress = 0x00401020,
            SampleCount = 5000,
            Percentage = 50.0,
            Time = 400.0,
            Predecessors = new List<string> { "B1" },
            Successors = new List<string> { "B4" },
            IsHotPath = true
        };

        var block3 = new BasicBlock
        {
            Id = "B3",
            StartAddress = 0x00401020,
            EndAddress = 0x00401030,
            SampleCount = 200,
            Percentage = 2.0,
            Time = 16.0,
            Predecessors = new List<string> { "B1" },
            Successors = new List<string> { "B4" },
            IsHotPath = false
        };

        return new List<BasicBlock> { block1, block2, block3 };
    }

    private List<FunctionCall> CreateMockFunctionCalls(string functionName, bool asCallee)
    {
        if (asCallee)
        {
            // Functions this function calls
            return new List<FunctionCall>
            {
                new FunctionCall
                {
                    CallerFunction = functionName,
                    CallerModule = "SampleApp.exe",
                    CalleeFunction = "memcpy",
                    CalleeModule = "ntdll.dll",
                    CallCount = 150,
                    SampleCount = 8000,
                    Percentage = 6.4,
                    InclusiveTime = 640.0
                },
                new FunctionCall
                {
                    CallerFunction = functionName,
                    CallerModule = "SampleApp.exe",
                    CalleeFunction = "UpdateTransform",
                    CalleeModule = "SampleApp.exe",
                    CallCount = 60,
                    SampleCount = 3000,
                    Percentage = 2.4,
                    InclusiveTime = 240.0
                }
            };
        }
        else
        {
            // Functions that call this function
            return new List<FunctionCall>
            {
                new FunctionCall
                {
                    CallerFunction = "ProcessMainLoop",
                    CallerModule = "SampleApp.exe",
                    CalleeFunction = functionName,
                    CalleeModule = "SampleApp.exe",
                    CallCount = 1000,
                    SampleCount = 25000,
                    Percentage = 20.0,
                    InclusiveTime = 2000.0
                }
            };
        }
    }

    public void Dispose()
    {
        // Nothing to dispose in mock implementation
    }
}
