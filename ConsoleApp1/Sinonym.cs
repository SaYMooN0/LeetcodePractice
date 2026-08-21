namespace ConsoleApp1;
//https://coderun.yandex.ru/selections/backend-interview/problems/dictionary-synonyms/description
public class Sinonym
{
    public static void Main(string[] args) {
        Console.WriteLine(
            Enumerable
                .Range(0, int.Parse(Console.ReadLine()))
                .SelectMany<int, KeyValuePair<string, string>>(_ => {
                    string[] words = Console.ReadLine().Split(' ');
                    if (words[0] == words[1]) {
                        return [new KeyValuePair<string, string>(words[0], words[1])];
                    }

                    return [
                        new KeyValuePair<string, string>(words[0], words[1]),
                        new KeyValuePair<string, string>(words[1], words[0])
                    ];
                })
                .ToDictionary()
                .GetValueOrDefault(Console.ReadLine())
        );
    }
}