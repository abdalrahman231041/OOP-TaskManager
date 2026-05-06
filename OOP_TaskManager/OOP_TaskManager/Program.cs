using System;
using System.Collections.Generic;

// ==========================================
// 1. ABSTRACTION - Interface
// ==========================================
public interface ITask
{
    void Execute();
    string GetTaskInfo();
}

// ==========================================
// 2. ABSTRACTION - Abstract Class
// ==========================================
public abstract class BaseTask : ITask
{
    // 3. ENCAPSULATION - Private fields
    private int _taskId;
    private string _taskName;

    // Read-only property
    public int TaskId
    {
        get { return _taskId; }
    }

    // Read-write property
    public string TaskName
    {
        get { return _taskName; }
        set { _taskName = value; }
    }

    // Abstract method
    public abstract void LogTask();

    // Abstract methods from interface
    public abstract void Execute();
    public abstract string GetTaskInfo();

    // Static counter for unique IDs
    private static int _nextId = 1;

    public BaseTask(string name)
    {
        _taskId = _nextId++;
        _taskName = name;
    }
}

// ==========================================
// 4. INHERITANCE & POLYMORPHISM - Derived Classes
// ==========================================
public class DevelopmentTask : BaseTask
{
    public string ProgrammingLanguage { get; set; }

    public DevelopmentTask(string name, string language) : base(name)
    {
        ProgrammingLanguage = language;
    }

    public override void LogTask()
    {
        Logger.Log($"Dev Task Logged: {TaskId} - {TaskName}");
    }

    public override void Execute()
    {
        Console.WriteLine($"Executing Dev Task '{TaskName}' using {ProgrammingLanguage}...");
        System.Threading.Thread.Sleep(500);
        Console.WriteLine($"Dev Task '{TaskName}' completed.");
        LogTask();
    }

    public override string GetTaskInfo()
    {
        return $"[DEV] ID: {TaskId}, Name: {TaskName}, Language: {ProgrammingLanguage}";
    }
}

public class DesignTask : BaseTask
{
    public string DesignTool { get; set; }

    public DesignTask(string name, string tool) : base(name)
    {
        DesignTool = tool;
    }

    public override void LogTask()
    {
        Logger.Log($"Design Task Logged: {TaskId} - {TaskName}");
    }

    public override void Execute()
    {
        Console.WriteLine($"Executing Design Task '{TaskName}' using {DesignTool}...");
        System.Threading.Thread.Sleep(300);
        Console.WriteLine($"Design Task '{TaskName}' completed.");
        LogTask();
    }

    public override string GetTaskInfo()
    {
        return $"[DESIGN] ID: {TaskId}, Name: {TaskName}, Tool: {DesignTool}";
    }
}

public class TestingTask : BaseTask
{
    public string TestType { get; set; }

    public TestingTask(string name, string testType) : base(name)
    {
        TestType = testType;
    }

    public override void LogTask()
    {
        Logger.Log($"Test Task Logged: {TaskId} - {TaskName}");
    }

    public override void Execute()
    {
        Console.WriteLine($"Executing Test Task '{TaskName}' ({TestType})...");
        System.Threading.Thread.Sleep(400);
        Console.WriteLine($"Test Task '{TaskName}' completed.");
        LogTask();
    }

    public override string GetTaskInfo()
    {
        return $"[TEST] ID: {TaskId}, Name: {TaskName}, Type: {TestType}";
    }
}

// ==========================================
// 5. EVENTS & DELEGATION
// ==========================================
public delegate void TaskCompletedHandler(object sender, BaseTask completedTask);

public class TaskProcessor
{
    // Polymorphic list
    private List<BaseTask> _tasks = new List<BaseTask>();

    // Event
    public event TaskCompletedHandler TaskCompleted;

    public void AddTask(BaseTask task)
    {
        _tasks.Add(task);
        Console.WriteLine($"Task added: {task.TaskName}");
    }

    // Delegation: processing is delegated to each task
    public void ProcessAllTasks()
    {
        Console.WriteLine("\n--- Processing Started ---");
        foreach (var task in _tasks)
        {
            Console.WriteLine($"\nProcessing: {task.GetTaskInfo()}");
            task.Execute();

            // Fire event
            OnTaskCompleted(task);
        }
        Console.WriteLine("\n--- All Tasks Completed ---");
    }

    protected virtual void OnTaskCompleted(BaseTask completedTask)
    {
        TaskCompleted?.Invoke(this, completedTask);
    }
}

// ==========================================
// 6. STATIC CLASS
// ==========================================
public static class Logger
{
    public static void Log(string message)
    {
        Console.WriteLine($"[LOG | {DateTime.Now:HH:mm:ss}] {message}");
    }
}

// ==========================================
// MAIN PROGRAM
// ==========================================
public class Program
{
    public static void Main(string[] args)
    {
        TaskProcessor processor = new TaskProcessor();

        // Subscribe to event
        processor.TaskCompleted += (sender, task) =>
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"--> NOTIFICATION: '{task.TaskName}' processed successfully! <--");
            Console.ResetColor();
        };

        // Add different tasks (polymorphism)
        processor.AddTask(new DevelopmentTask("Build UI Module", "C#"));
        processor.AddTask(new DesignTask("Create Logo", "Figma"));
        processor.AddTask(new TestingTask("Performance Test", "Stress Test"));

        // Process all tasks
        processor.ProcessAllTasks();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}