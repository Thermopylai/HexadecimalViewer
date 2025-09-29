namespace Hexadecimal_Viewer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            long bytesToRead = long.MaxValue;
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: HexadecimalViewer <filename> (optional: <bytes_to_read>)");
            }
            else if (!File.Exists(args[0]))
            {
                Console.WriteLine($"File not found: {args[0]}");
            }
            else
            {
                if (args.Length > 1 && long.Parse(args[1]) > 0)
                {
                    bytesToRead = long.Parse(args[1]);
                    Console.WriteLine($"Reading {bytesToRead} bytes...");
                }
                byte[] buffer = new byte[16];
                using (FileStream fs = new FileStream(args[0], FileMode.Open, FileAccess.Read))
                {
                    int bytesRead;
                    long offset = 0;
                    int lineCount = 0;

                    while ((bytesRead = fs.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        if (bytesRead > bytesToRead)
                        {
                            bytesRead = (int)bytesToRead;
                        }
                        // Print offset
                        Console.Write($"{offset:X8}  ");
                        // Print hex values
                        for (int i = 0; i < 16; i++)
                        {
                            if (i < bytesRead)
                                Console.Write($"{buffer[i]:X2} ");
                            else
                                Console.Write("   ");
                            if (i == 7) Console.Write(" "); // Extra space after 8 bytes
                        }
                        Console.Write(" |");
                        // Print ASCII representation
                        for (int i = 0; i < bytesRead; i++)
                        {
                            char c = (char)buffer[i];
                            if (char.IsControl(c))
                                Console.Write('.');
                            else
                                Console.Write(c);
                        }
                        Console.WriteLine("|");
                        offset += bytesRead;
                        bytesToRead -= bytesRead;
                        if (bytesToRead <= 0)
                            break;
                        lineCount++;
                        if (lineCount % 24 == 0)
                        {
                            Console.Write("Press Enter to continue or 'q' to quit...");
                            var key = Console.ReadKey();
                            Console.WriteLine();
                            if (key.KeyChar == 'q' || key.KeyChar == 'Q')
                                break;
                        }
                    }
                    Console.WriteLine($"{offset} bytes read.");
                }
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
