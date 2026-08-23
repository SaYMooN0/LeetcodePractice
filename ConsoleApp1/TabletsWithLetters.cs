namespace ConsoleApp1;

//https://coderun.yandex.ru/selections/backend-interview/problems/good-line/description
public class TabletsWithLetters
{
    public  void Main(string[] args) {
        int n = Convert.ToInt32(Console.ReadLine());
        int[] t = Enumerable
            .Range(0, n)
            .Select(i => Convert.ToInt32(Console.ReadLine()))
            .ToArray();
        if (n == 1) {
            Console.WriteLine(0);
            return;
        }
        long result = 0;
        for (int i = 0; i < t.Length-1; i++) {
            int p = t[i];
            for (int j = i + 1; j < t.Length && p> 0 ; j++) {
                if (t[j] < p) {
                    p = t[j];
                    
                }

                result += p;
                t[j] -= p;
            }

            t[i] = 0;
        }
        Console.WriteLine(result);
    }
}