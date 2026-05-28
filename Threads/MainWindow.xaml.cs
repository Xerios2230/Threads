using System.Text;
using System.Windows;

namespace Threads;

public partial class MainWindow : Window
{
    private readonly object outputLock = new();
    private int[] numbers = [];

    public MainWindow()
    {
        InitializeComponent();
    }

    // Завдання 1
    private void Task1Button_Click(object sender, RoutedEventArgs e)
    {
        ClearOutput();

        Thread thread = new(() =>
        {
            AppendLine("Завдання 1");
            PrintRange(0, 50);
        });

        thread.Start();
    }

    // Завдання 2
    private void Task2Button_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadRange(out int start, out int end))
        {
            return;
        }

        ClearOutput();

        Thread thread = new(() =>
        {
            AppendLine("Завдання 2");
            PrintRange(start, end);
        });

        thread.Start();
    }

    // Завдання 3
    private void Task3Button_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadRange(out int start, out int end) || !TryReadThreadCount(out int threadCount))
        {
            return;
        }

        ClearOutput();

        Thread thread = new(() =>
        {
            AppendLine("Завдання 3");
            PrintRangeWithSeveralThreads(start, end, threadCount);
        });

        thread.Start();
    }

    // Завдання 4
    private void Task4Button_Click(object sender, RoutedEventArgs e)
    {
        ClearOutput();
        numbers = GenerateNumbers(10000);

        int max = 0;
        int min = 0;
        double average = 0;

        Thread maxThread = new(() => max = numbers.Max());
        Thread minThread = new(() => min = numbers.Min());
        Thread averageThread = new(() => average = numbers.Average());

        Thread taskThread = new(() =>
        {
            AppendLine("Завдання 4");

            maxThread.Start();
            minThread.Start();
            averageThread.Start();

            maxThread.Join();
            minThread.Join();
            averageThread.Join();

            AppendLine($"Максимум: {max}");
            AppendLine($"Мінімум: {min}");
            AppendLine($"Середнє арифметичне: {average}");
        });

        taskThread.Start();
    }

    // Завдання 5
    private void Task5Button_Click(object sender, RoutedEventArgs e)
    {
        ClearOutput();
        numbers = GenerateNumbers(10000);

        int max = 0;
        int min = 0;
        double average = 0;

        Thread maxThread = new(() => max = numbers.Max());
        Thread minThread = new(() => min = numbers.Min());
        Thread averageThread = new(() => average = numbers.Average());
        Thread printThread = new(() => AppendLine(string.Join(" ", numbers)));

        Thread taskThread = new(() =>
        {
            AppendLine("Завдання 5");

            maxThread.Start();
            minThread.Start();
            averageThread.Start();
            printThread.Start();

            maxThread.Join();
            minThread.Join();
            averageThread.Join();
            printThread.Join();

            AppendLine($"Максимум: {max}");
            AppendLine($"Мінімум: {min}");
            AppendLine($"Середнє арифметичне: {average}");
        });

        taskThread.Start();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        ClearOutput();
    }

    private void PrintRange(int start, int end)
    {
        int step = start <= end ? 1 : -1;

        for (int i = start; i != end + step; i += step)
        {
            AppendLine(i.ToString());
        }
    }

    private void PrintRangeWithSeveralThreads(int start, int end, int threadCount)
    {
        int totalNumbers = Math.Abs(end - start) + 1;
        int actualThreadCount = Math.Min(threadCount, totalNumbers);
        int numbersPerThread = totalNumbers / actualThreadCount;
        int remainder = totalNumbers % actualThreadCount;
        int current = start;
        int step = start <= end ? 1 : -1;
        Thread[] threads = new Thread[actualThreadCount];

        for (int i = 0; i < actualThreadCount; i++)
        {
            int count = numbersPerThread + (i < remainder ? 1 : 0);
            int localStart = current;
            int localEnd = localStart + step * (count - 1);
            int threadNumber = i + 1;

            threads[i] = new Thread(() =>
            {
                lock (outputLock)
                {
                    AppendLine($"Потік {threadNumber}:");
                    PrintRange(localStart, localEnd);
                }
            });

            current = localEnd + step;
        }

        foreach (Thread thread in threads)
        {
            thread.Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }
    }

    private static int[] GenerateNumbers(int count)
    {
        Random random = new();
        int[] result = new int[count];

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = random.Next(0, 10001);
        }

        return result;
    }

    private bool TryReadRange(out int start, out int end)
    {
        bool startIsValid = int.TryParse(StartTextBox.Text, out start);
        bool endIsValid = int.TryParse(EndTextBox.Text, out end);

        if (startIsValid && endIsValid)
        {
            return true;
        }

        MessageBox.Show("Введіть коректні межі діапазону.");
        return false;
    }

    private bool TryReadThreadCount(out int threadCount)
    {
        if (int.TryParse(ThreadsTextBox.Text, out threadCount) && threadCount > 0)
        {
            return true;
        }

        MessageBox.Show("Введіть кількість потоків більше 0.");
        return false;
    }

    private void AppendLine(string text)
    {
        Dispatcher.Invoke(() =>
        {
            OutputTextBox.AppendText(text + Environment.NewLine);
            OutputTextBox.ScrollToEnd();
        });
    }

    private void ClearOutput()
    {
        OutputTextBox.Clear();
    }
}
