
using System;

class Program
{
    static void Main()
    {
        // Test URL parsing
        string input = "https://www.example.com:8080/products?id=25#details";

        Url myUrl = new Url(input);

        Console.WriteLine("=== URL COMPONENTS ===");
        Console.WriteLine("Scheme: " + myUrl.Scheme);
        Console.WriteLine("Host: " + myUrl.Host);
        Console.WriteLine("Port: " + myUrl.Port);
        Console.WriteLine("Path: " + myUrl.Path);
        Console.WriteLine("Query: " + myUrl.Query);
        Console.WriteLine("Fragment: " + myUrl.Fragment);

        // Test ToString()
        Console.WriteLine("\n=== URL STRING ===");
        Console.WriteLine(myUrl.ToString());

        // Test Encode()
        Console.WriteLine("\n=== ENCODE ===");
        string original = "hello world!";
        string encoded = Url.Encode(original);

        Console.WriteLine("Original: " + original);
        Console.WriteLine("Encoded: " + encoded);

        // Test Decode()
        Console.WriteLine("\n=== DECODE ===");
        string decoded = Url.Decode(encoded);

        Console.WriteLine("Decoded: " + decoded);
    }
}
