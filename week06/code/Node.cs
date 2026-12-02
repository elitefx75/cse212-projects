
public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    /// <summary>
    /// Insert a unique value into the tree.
    /// </summary>
    public void Insert(int value)
    {
        // Problem 1: Do not allow duplicate values
        if (value == Data)
        {
            return;
        }

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    /// <summary>
    /// Check whether the tree contains a value.
    /// </summary>
    public bool Contains(int value)
    {
        // Problem 2: Check the current node
        if (value == Data)
        {
            return true;
        }

        // Search the left subtree
        if (value < Data)
        {
            return Left != null && Left.Contains(value);
        }

        // Search the right subtree
        return Right != null && Right.Contains(value);
    }

    /// <summary>
    /// Get the height of the tree.
    /// </summary>
    public int GetHeight()
    {
        // Problem 4: Calculate the height recursively
        int leftHeight = Left?.GetHeight() ?? 0;
        int rightHeight = Right?.GetHeight() ?? 0;

        return 1 + Math.Max(leftHeight, rightHeight);
    }
}
