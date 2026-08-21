//https://coderun.yandex.ru/selections/algorithm-training-march-2026/problems/standing-wave

class Wave
{
    void Main() {
        string[] nAndM = Console.ReadLine().Split(' ');
        int n = int.Parse(nAndM[0]);
        int m = int.Parse(nAndM[1]);

        var effects = Enumerable
            .Range(0, n)
            .Select((_) => {
                string[] lrs = Console.ReadLine().Split(' ');
                return new Effect(
                    int.Parse(lrs[0]),
                    int.Parse(lrs[1]),
                    int.Parse(lrs[2])
                );
            })
            .ToArray();
        for (int i = 0;
             i < m;
             i++) {
            int res = 0;
            int ind = int.Parse(Console.ReadLine());
            foreach (var e in effects) {
                if (ind >= e.L && ind <= e.R) {
                    int rest = (ind - e.L) % 2;
                    if (rest == 0) {
                        res += e.S;
                    }
                    else {
                        res -= e.S;
                    }
                }
            }

            Console.WriteLine(res);
        }
    }

    struct Effect(int l, int r, int s)
    {
        public int L { get; } = l;
        public int R { get; } = r;
        public int S { get; } = s;
    }
}