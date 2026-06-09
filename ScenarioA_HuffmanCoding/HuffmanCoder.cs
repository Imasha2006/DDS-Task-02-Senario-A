using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScenarioA_HuffmanCoding;

/// <summary>
/// HuffmanCoder
/// ------------
/// End-to-end Huffman implementation:
///
///   1. Build a frequency table from the input text.
///   2. Construct the Huffman tree using a min-heap priority queue
///      (Cormen et al., 2009).  At each step the two lowest-frequency
///      nodes are merged into one new internal node, until only the
///      root remains.
///   3. Walk the tree in pre-order assigning '0' to left edges and
///      '1' to right edges; the path from the root to each leaf is
///      that character's prefix-free code.
///   4. Encode a string by concatenating the codes for each character.
///   5. Decode a bit string by walking the tree one bit at a time,
///      emitting a character each time a leaf is reached.
///
/// Why a priority queue?
///   - At every step we need the TWO smallest-frequency nodes.
///   - A min-heap returns the minimum in O(log n) per extraction.
///   - For n distinct characters the tree-building loop runs (n-1)
///     iterations, each doing 2 extracts + 1 insert -> O(n log n)
///     overall, which is the optimal complexity for the algorithm.
///
/// .NET's `PriorityQueue&lt;TElement, TPriority&gt;` is a min-heap by
/// default, exactly what Huffman wants -- no inversion trick needed.
///
/// Tie-breaking:
///   When two nodes share a frequency, .NET makes no guarantee about
///   which comes out first. That's fine: the spec itself states "the
///   same frequency carried by multiple characters can give different
///   tree structures" -- any valid Huffman tree is acceptable as long
///   as the codes are prefix-free, which our algorithm guarantees by
///   construction.
/// </summary>
public class HuffmanCoder
{
    /// <summary>The root of the most recently built tree.</summary>
    public HuffmanNode? Root { get; private set; }

    /// <summary>Character -> code lookup, populated by GenerateCodes().
    /// Used by Encode() for O(1) per-character lookup.</summary>
    public Dictionary<char, string> Codes { get; } = new();

    /// <summary>Frequency table of the most recently processed text.
    /// Kept for display purposes (menu option 2).</summary>
    public Dictionary<char, int> Frequencies { get; private set; } = new();

    /// <summary>The original text that was used to build the current
    /// tree. Used by the menu to offer a sensible default when the
    /// user wants to encode "the same word again".</summary>
    public string OriginalText { get; private set; } = "";

    // ------------------------------------------------------------------
    //  STEP 1: Build the frequency table
    // ------------------------------------------------------------------
    public static Dictionary<char, int> BuildFrequencyTable(string text)
    {
        if (string.IsNullOrEmpty(text))
            throw new ArgumentException(
                "Input text must not be empty.", nameof(text));

        var table = new Dictionary<char, int>();
        foreach (char c in text)
        {
            if (table.ContainsKey(c)) table[c]++;
            else table[c] = 1;
        }
        return table;
    }

    // ------------------------------------------------------------------
    //  STEPS 2+3: Build the tree AND generate the codes
    // ------------------------------------------------------------------
    /// <summary>
    /// Builds the Huffman tree from `text`, then walks it to populate
    /// the Codes dictionary. After this call you can Encode/Decode.
    /// </summary>
    public void Build(string text)
    {
        Frequencies = BuildFrequencyTable(text);
        OriginalText = text;

        // Special case: a one-character alphabet would create a tree
        // with a single node and no edges -- the code length would be
        // zero, which is unusable. We assign that lone character the
        // code "0" so encoding still works.
        if (Frequencies.Count == 1)
        {
            var only = Frequencies.First();
            Root = new HuffmanNode(only.Key, only.Value);
            Codes.Clear();
            Codes[only.Key] = "0";
            return;
        }

        // Min-heap of HuffmanNode keyed on frequency.
        var pq = new PriorityQueue<HuffmanNode, int>();
        foreach (var (ch, freq) in Frequencies)
            pq.Enqueue(new HuffmanNode(ch, freq), freq);

        // Repeatedly merge the two lowest-frequency nodes.
        while (pq.Count > 1)
        {
            var left = pq.Dequeue();   // smallest
            var right = pq.Dequeue();   // second-smallest
            var merged = new HuffmanNode(left, right);
            pq.Enqueue(merged, merged.Frequency);
        }

        Root = pq.Dequeue();            // last remaining node = root

        Codes.Clear();
        GenerateCodes(Root, "");
    }

    /// <summary>
    /// Pre-order traversal that builds the prefix codes.
    /// Convention (matches the spec): left = '0', right = '1'.
    /// Codes are emitted only at leaves -- internal nodes have no
    /// character, so they get no code.
    /// </summary>
    private void GenerateCodes(HuffmanNode node, string path)
    {
        if (node.IsLeaf)
        {
            // node.Character is non-null because IsLeaf implies leaf
            Codes[node.Character!.Value] = path;
            return;
        }
        if (node.Left != null) GenerateCodes(node.Left, path + "0");
        if (node.Right != null) GenerateCodes(node.Right, path + "1");
    }

    // ------------------------------------------------------------------
    //  STEP 4: Encode
    // ------------------------------------------------------------------
    /// <summary>Encodes `text` using the codes generated by Build().
    /// Throws if Build() has not been called or if `text` contains a
    /// character that wasn't in the original training text.</summary>
    public string Encode(string text)
    {
        if (Root == null)
            throw new InvalidOperationException(
                "Build() must be called before Encode().");

        var sb = new System.Text.StringBuilder();
        foreach (char c in text)
        {
            if (!Codes.TryGetValue(c, out var code))
                throw new ArgumentException(
                    $"Character '{c}' is not present in the Huffman tree.");
            sb.Append(code);
        }
        return sb.ToString();
    }

    // ------------------------------------------------------------------
    //  STEP 5: Decode
    // ------------------------------------------------------------------
    /// <summary>
    /// Decodes a bit string by walking the tree from the root one bit
    /// at a time. '0' goes left, '1' goes right. Each time a leaf is
    /// reached, its character is emitted and the walk restarts at the
    /// root.
    ///
    /// Why is this safe? Huffman codes are prefix-free by construction
    /// (no code is a prefix of another), so the leaf at which we stop
    /// is unambiguous -- there is exactly one way to parse the bit
    /// string.
    /// </summary>
    public string Decode(string bits)
    {
        if (Root == null)
            throw new InvalidOperationException(
                "Build() must be called before Decode().");

        // Special single-character alphabet case: the lone char has
        // code "0" and the tree is a single leaf.
        if (Root.IsLeaf)
        {
            var sb1 = new System.Text.StringBuilder();
            foreach (char b in bits)
            {
                if (b != '0' && b != '1')
                    throw new ArgumentException(
                        $"Invalid bit '{b}' (only 0 and 1 allowed).");
                sb1.Append(Root.Character);
            }
            return sb1.ToString();
        }

        var sb = new System.Text.StringBuilder();
        HuffmanNode current = Root;
        int index = 0;

        foreach (char b in bits)
        {
            index++;
            if (b == '0') current = current.Left!;
            else if (b == '1') current = current.Right!;
            else throw new ArgumentException(
                $"Invalid bit '{b}' at position {index} (only 0 and 1 allowed).");

            if (current == null)
                throw new ArgumentException(
                    $"Bit string is malformed at position {index}.");

            if (current.IsLeaf)
            {
                sb.Append(current.Character);
                current = Root;     // restart from the top
            }
        }

        if (current != Root)
            throw new ArgumentException(
                "Bit string ended mid-character (incomplete encoding).");

        return sb.ToString();
    }

    // ------------------------------------------------------------------
    //  Pretty-print the tree  (for the report screenshot)
    // ------------------------------------------------------------------
    /// <summary>
    /// Returns an ASCII rendering of the tree, indented per depth.
    /// The right child is printed above the left child so the picture
    /// reads naturally with the root at the top-left.
    /// </summary>
    public string RenderTree()
    {
        if (Root == null) return "(tree is empty)";
        var sb = new System.Text.StringBuilder();
        Render(Root, "", true, sb);
        return sb.ToString();
    }

    private static void Render(HuffmanNode node,
                               string indent,
                               bool isTail,
                               System.Text.StringBuilder sb)
    {
        sb.AppendLine(indent + (isTail ? "└── " : "├── ") + node);
        string childIndent = indent + (isTail ? "    " : "│   ");
        if (node.Right != null)
            Render(node.Right, childIndent, node.Left == null, sb);
        if (node.Left != null)
            Render(node.Left, childIndent, true, sb);
    }
}