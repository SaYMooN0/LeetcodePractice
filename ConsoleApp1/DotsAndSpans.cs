namespace ConsoleApp1;

// https://coderun.yandex.ru/selections/backend-interview/problems/points-and-segments/description
public class DotsAndSpans
{
    void Main() {
        (int n, int m) = ReadTwo();
        List<int> s = new(n);
        List<int> e = new(n);
        for (int i = 0; i < n; i++) {
            (int l, int r) = ReadTwo();
            if (l < r) {
                s.Add(l);
                e.Add(r);
            }
            else {
                s.Add(r);
                e.Add(l);
            }
        }

        s.Sort();
        e.Sort();
        var dots = Console
            .ReadLine()
            .Split(' ')
            .Select((p, i) => (int.Parse(p), i))
            .OrderBy(p => p.Item1)
            .ToArray();
        Array.Sort(dots);
        int points = 0;
        int sI = 0;
        int eI = 0;
        var result = new int[dots.Length];
        foreach (var d in dots) {
            while (sI < s.Count && s[sI] <= d.Item1) {
                points++;
                sI++;
            }

            while (eI < e.Count && e[eI] < d.Item1) {
                points--;
                eI++;
            }

            result[d.Item2] = points;
        }

        Console.Write(string.Join(" ", result));
    }

    private static (int, int) ReadTwo() {
        string[] inp = Console.ReadLine().Split(' ');
        int n1 = int.Parse(inp[0]);
        int n2 = int.Parse(inp[1]);
        return (n1, n2);
    }
}