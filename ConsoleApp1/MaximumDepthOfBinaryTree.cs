//https://leetcode.com/problems/maximum-depth-of-binary-tree/description/

namespace ConsoleApp1;

internal class MaximumDepthOfBinaryTree
{
    int MaxDepth(TreeNode? root, int depth) {
        if (root is null) {
            return depth;
        }

        if (root.left is null) {
            return MaxDepth(root.right, depth + 1);
        }

        if (root.right is null) {
            return MaxDepth(root.left, depth + 1);
        }

        return Math.Max(MaxDepth(root.left, depth + 1), MaxDepth(root.right, depth + 1));
    }

    static TreeNode? BuildTree(int?[] values) {
        if (values.Length == 0 || values[0] is null) {
            return null;
        }

        var root = new TreeNode(values[0]!.Value);
        var queue = new Queue<TreeNode>();

        queue.Enqueue(root);

        int i = 1;

        while (queue.Count > 0 && i < values.Length) {
            var current = queue.Dequeue();

            // left
            if (i < values.Length && values[i] is not null) {
                current.left = new TreeNode(values[i]!.Value);
                queue.Enqueue(current.left);
            }

            i++;

            // right
            if (i < values.Length && values[i] is not null) {
                current.right = new TreeNode(values[i]!.Value);
                queue.Enqueue(current.right);
            }

            i++;
        }

        return root;
    }

    public class TreeNode
    {
        public int val;
        public TreeNode? left;
        public TreeNode? right;

        public TreeNode(int val = 0, TreeNode? left = null, TreeNode? right = null) {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }
}