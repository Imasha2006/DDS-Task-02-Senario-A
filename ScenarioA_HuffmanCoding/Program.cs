namespace ScenarioA_HuffmanCoding;

/// <summary>
/// Console front-end for the Huffman Coding scenario.
///
/// Menu:
///   1. Build Huffman tree from a word / phrase
///   2. Show frequency table
///   3. Show generated Huffman codes
///   4. Encode a string
///   5. Decode a bit string
///   6. Show the tree (ASCII)
///   7. Exit
///
/// Workflow: the user MUST run option 1 first to seed the tree; the
/// other options report a clear error if invoked early.
/// </summary>
internal static class Program
{
    private static readonly HuffmanCoder Coder = new();
    private static string _lastEncoded = "";   // remembered for option 5

    public static void Main()
    {
        PrintBanner();

        bool running = true;
        while (running)
        {
            PrintMenu();
            string choice = (Console.ReadLine() ?? "").Trim();
            try
            {
                switch (choice)
                {
                    case "1": DoBuild(); break;
                    case "2": DoShowFrequencies(); break;
                    case "3": DoShowCodes(); break;
                    case "4": DoEncode(); break;
                    case "5": DoDecode(); break;
                    case "6": DoShowTree(); break;
                    case "7":
                        running = false;
                        Console.WriteLine("Exiting. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 1-7.\n");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }
    }

    // ------------------------------------------------------------------
    //  Menu helpers
    // ------------------------------------------------------------------
    private static void PrintBanner()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine("       Huffman Coding  (Part B Scenario 1)");
        Console.WriteLine("==================================================\n");
    }

    private static void PrintMenu()
    {
        bool ready = Coder.Root != null;
        Console.WriteLine(ready
            ? "Tree status: BUILT.  You can encode and decode."
            : "Tree status: not built yet.  Run option 1 first.");
        Console.WriteLine("1. Build Huffman tree from a word / phrase");
        Console.WriteLine("2. Show frequency table");
        Console.WriteLine("3. Show generated Huffman codes");
        Console.WriteLine("4. Encode a string");
        Console.WriteLine("5. Decode a bit string");
        Console.WriteLine("6. Show the tree (ASCII)");
        Console.WriteLine("7. Exit");
        Console.Write("Choose an option: ");
    }

    // ------------------------------------------------------------------
    //  Option 1: Build
    // ------------------------------------------------------------------
    private static void DoBuild()
    {
        Console.WriteLine("\n--- Build Huffman Tree ---");
        Console.Write("Enter a word or phrase: ");
        string text = Console.ReadLine() ?? "";

        if (string.IsNullOrEmpty(text))
        {
            Console.WriteLine("Input cannot be empty. Aborted.\n");
            return;
        }

        Coder.Build(text);
        Console.WriteLine($"Tree built. {Coder.Frequencies.Count} unique "
                          + $"character(s) processed.\n");
    }

    // ------------------------------------------------------------------
    //  Option 2: Frequency table
    // ------------------------------------------------------------------
    private static void DoShowFrequencies()
    {
        Console.WriteLine("\n--- Frequency Table ---");
        RequireTree();
        Console.WriteLine("Character | Frequency");
        Console.WriteLine("----------+----------");
        foreach (var (ch, freq) in Coder.Frequencies
                     .OrderByDescending(kv => kv.Value)
                     .ThenBy(kv => kv.Key))
        {
            string display = ch == ' ' ? "(space)" : ch.ToString();
            Console.WriteLine($"   {display,-6} |    {freq}");
        }
        Console.WriteLine();
    }

    // ------------------------------------------------------------------
    //  Option 3: Show codes
    // ------------------------------------------------------------------
    private static void DoShowCodes()
    {
        Console.WriteLine("\n--- Huffman Codes ---");
        RequireTree();
        Console.WriteLine("Character | Code");
        Console.WriteLine("----------+-----------------");
        foreach (var (ch, code) in Coder.Codes
                     .OrderBy(kv => kv.Value.Length)
                     .ThenBy(kv => kv.Key))
        {
            string display = ch == ' ' ? "(space)" : ch.ToString();
            Console.WriteLine($"   {display,-6} | {code}");
        }
        Console.WriteLine();
    }

    // ------------------------------------------------------------------
    //  Option 4: Encode
    // ------------------------------------------------------------------
    private static void DoEncode()
    {
        Console.WriteLine("\n--- Encode ---");
        RequireTree();
        Console.Write("Enter text to encode  (leave blank to re-encode the "
                      + "original): ");
        string text = Console.ReadLine() ?? "";
        if (text.Length == 0)
        {
            // Re-encode the EXACT text that was used to build the tree
            // -- this is what the user intuitively expects when they
            // hit Enter after running option 1.
            text = Coder.OriginalText;
            Console.WriteLine($"(Using original text as input: \"{text}\")");
        }

        string bits = Coder.Encode(text);
        _lastEncoded = bits;
        Console.WriteLine($"Encoded:  {bits}");
        Console.WriteLine($"Length:   {bits.Length} bits  "
                          + $"(uncompressed = {text.Length * 8} bits "
                          + $"at 8 bits/char)\n");
    }

    // ------------------------------------------------------------------
    //  Option 5: Decode
    // ------------------------------------------------------------------
    private static void DoDecode()
    {
        Console.WriteLine("\n--- Decode ---");
        RequireTree();
        Console.Write("Enter bit string  (leave blank to decode the last "
                      + "encoded output): ");
        string bits = (Console.ReadLine() ?? "").Trim();
        if (bits.Length == 0)
        {
            if (_lastEncoded.Length == 0)
            {
                Console.WriteLine("No previous encoding to decode. Aborted.\n");
                return;
            }
            bits = _lastEncoded;
            Console.WriteLine($"(Using last encoded value: {bits})");
        }

        string decoded = Coder.Decode(bits);
        Console.WriteLine($"Decoded:  \"{decoded}\"\n");
    }

    // ------------------------------------------------------------------
    //  Option 6: Show tree
    // ------------------------------------------------------------------
    private static void DoShowTree()
    {
        Console.WriteLine("\n--- Huffman Tree ---");
        RequireTree();
        Console.WriteLine(Coder.RenderTree());
        Console.WriteLine("(Right child shown above left.  "
                          + "Left edge = '0', Right edge = '1'.)\n");
    }

    // ------------------------------------------------------------------
    //  Helpers
    // ------------------------------------------------------------------
    private static void RequireTree()
    {
        if (Coder.Root == null)
            throw new InvalidOperationException(
                "No tree exists yet. Run option 1 first.");
    }
}