
public static class Trees
{
    /// <summary>
    /// Create a balanced Binary Search Tree from a sorted list.
    /// </summary>
    public static BinarySearchTree CreateTreeFromSortedList(int[] sortedNumbers)
    {
        var bst = new BinarySearchTree();

        InsertMiddle(sortedNumbers, 0, sortedNumbers.Length - 1, bst);

        return bst;
    }

    /// <summary>
    /// Insert middle values recursively to create a balanced tree.
    /// </summary>
    private static void InsertMiddle(
        int[] sortedNumbers,
        int first,
        int last,
        BinarySearchTree bst)
    {
        // Stop when there are no more values to insert
        if (first > last)
        {
            return;
        }

        // Find the middle index
        int middle = first + (last - first) / 2;

        // Insert the middle value into the tree
        bst.Insert(sortedNumbers[middle]);

        // Recursively insert values from the left half
        InsertMiddle(sortedNumbers, first, middle - 1, bst);

        // Recursively insert values from the right half
        InsertMiddle(sortedNumbers, middle + 1, last, bst);
    }
}
