//https://coderun.yandex.ru/selections/algorithm-training-march-2026/problems/domino-placement/description

class Domino
{
    public void Main() {
        var strings = Console.ReadLine().Split();
        int n = int.Parse(strings[0]);
        int m = int.Parse(strings[1]);

        bool[,] inp = new bool[n, m]; //  true => open
        for (int i = 0;
             i < n;
             i++) {
            var line = Console.ReadLine();
            for (int j = 0; j < m; j++) {
                inp[i, j] = line[j] == '.';
            }
        }

        int count = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = 0; j < m - 1; j++) {
                if (inp[i, j]) {
                    if (inp[i + 1, j]) {
                        count++;
                    }

                    if (inp[i, j + 1]) {
                        count++;
                    }
                }
            }
        }

        for (int i = 0; i < m - 1; i++) {
            if (inp[n - 1, i] && inp[n - 1, i + 1]) {
                count++;
            }
        }

        for (int i = 0; i < n - 1; i++) {
            if (inp[i, m - 1] && inp[i + 1, m - 1]) {
                count++;
            }
        }

        Console.WriteLine(count);
    }
}