namespace ConsoleApp1;
// https://coderun.yandex.ru/selections/backend-interview/problems/minimum-of-the-segment/description
public class MinOnSpan
{
    public static void Main() {
        int k = int.Parse(Console.ReadLine().Split(" ")[1]);

        int[] a = Console.ReadLine()
            .Split(" ")
            .Select(int.Parse)
            .ToArray();

        LinkedList<int> doubleEndedQueue = new();

        for (int i = 0; i < a.Length; i++) {
            if (doubleEndedQueue.Count > 0 && doubleEndedQueue.First!.Value <= i - k) {
                doubleEndedQueue.RemoveFirst();
            }

            while (doubleEndedQueue.Count > 0 && a[doubleEndedQueue.Last!.Value] >= a[i]) {
                doubleEndedQueue.RemoveLast();
            }

            doubleEndedQueue.AddLast(i);

            if (i >= k - 1) {
                Console.WriteLine(a[doubleEndedQueue.First!.Value]);
            }
        }
    }
}