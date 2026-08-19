// https://leetcode.com/problems/subsets/description/

class Subsets
{
    public void Main() {
        var a = Solution.Subsets([1, 2, 3]);
        foreach (var b in a) {
            foreach (var c in b) {
                Console.Write(c);
            }

            Console.WriteLine();
        }
    }

    public class Solution
    {
        public static IList<IList<int>> Subsets(int[] nums) {
            IList<IList<int>> acum = [[]];
            for (int i = 0; i < nums.Length; i++) {
                IList<IList<int>> toAdd = acum
                    .Select(list => {
                        IList<int> listCopy = list.ToList();
                        listCopy.Add(nums[i]);
                        return listCopy;
                    })
                    .ToList();
                foreach (var lToAdd in toAdd) {
                    acum.Add(lToAdd);
                }
            }

            return acum;
        }
    }
}