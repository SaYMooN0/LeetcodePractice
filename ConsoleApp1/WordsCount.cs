namespace ConsoleApp1;

public class WordsCount
{
    // https://coderun.yandex.ru/selections/backend-interview/problems/number-words-text/solutions
    static void Solution() {
        char[] s = [' ', '\n', '\r', '\t'];
        Console.WriteLine(
            Console.In
                .ReadToEnd()
                .Split(separator: s, StringSplitOptions.RemoveEmptyEntries)
                .ToHashSet()
                .Count
        );
    }
}