using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScenarioA_HuffmanCoding;

/// <summary>
/// HuffmanNode
/// -----------
/// A single node in the Huffman binary tree.
///
/// Two flavours of node:
///
///   - Leaf node     -> holds a real character + its frequency
///                      (Left == null AND Right == null)
///   - Internal node -> created when two nodes are merged; holds NO
///                      character; its frequency is the sum of the
///                      frequencies of its two children
///
/// We represent the absence of a character with the nullable type
/// `char?`. This is cleaner than picking a sentinel value (such as
/// '\0') because '\0' could in principle appear in user input.
///
/// Why a plain class (not a struct)?
///   - The tree is built by linking nodes via reference; structs would
///     be copied by value and break the links.
///   - The priority queue stores references, not copies.
/// </summary>
public class HuffmanNode
{
    public char? Character { get; }   // null for internal nodes
    public int Frequency { get; }
    public HuffmanNode? Left { get; set; }
    public HuffmanNode? Right { get; set; }

    /// <summary>Constructor for a LEAF node (real character).</summary>
    public HuffmanNode(char character, int frequency)
    {
        if (frequency <= 0)
            throw new ArgumentException(
                "Frequency must be positive.", nameof(frequency));

        Character = character;
        Frequency = frequency;
        Left = null;
        Right = null;
    }

    /// <summary>Constructor for an INTERNAL node (merged sub-trees).
    /// Frequency is automatically the sum of the children's
    /// frequencies, exactly as the spec requires.</summary>
    public HuffmanNode(HuffmanNode left, HuffmanNode right)
    {
        Character = null;
        Frequency = left.Frequency + right.Frequency;
        Left = left;
        Right = right;
    }

    /// <summary>True if this node is a leaf (i.e. holds a character).
    /// Used during traversal to know when to emit a code.</summary>
    public bool IsLeaf => Left == null && Right == null;

    /// <summary>Pretty display of a single node, useful when printing
    /// the tree for debugging or the report.</summary>
    public override string ToString()
        => IsLeaf
            ? $"'{Character}' ({Frequency})"
            : $"[internal] ({Frequency})";
}
