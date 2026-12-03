class Program
{
    static List<Box> boxes = new List<Box>();
    static int boxIndex = 0;

    static void Main()
    {
        bool active = true;

        while(active)
        {
            Console.WriteLine("1. izveidot jaunu Box objektu");
            Console.WriteLine("2. apskatīt objekta datus");
            Console.WriteLine("3. rediģēt objekta izmērus");
            Console.WriteLine("4. aprēķināt laukumu");
            Console.WriteLine("5. aprēķināt tilpumu");
            Console.WriteLine("6. izveidot lielāku vai mazāku kasti");
            Console.WriteLine("7. pārbaudīt, vai viena kaste ietilpst otrā");
            Console.WriteLine("0. iziet");

            string action = Console.ReadLine();

            Console.Clear();

            if (int.TryParse(action, out int result))
            {
                if (result > 1 && result < 8)
                {
                    Console.Write("Enter box number: ");
                    
                    if (IsValidIndex(Console.ReadLine(), out int newBoxIndex))
                    {
                        boxIndex = newBoxIndex;
                    }
                    else
                    {
                        continue;
                    }
                }

                switch (result)
                {
                    case 0: active = false; break;
                    case 1: CreateBox(); break;
                    case 2: Console.WriteLine($"Width: {boxes[boxIndex].Width}\nHeight: {boxes[boxIndex].Height}\nLength: {boxes[boxIndex].Length}"); break;
                    case 3: ChangeSizes(); break;
                    case 4: Console.WriteLine($"Laukums: {boxes[boxIndex].Area()}"); break;
                    case 5: Console.WriteLine($"Tilpums: {boxes[boxIndex].Volume()}"); break;
                    case 6: 
                        Console.Write("Bigger or smaller: ");
                        switch (Console.ReadLine())
                        {
                            case "bigger": boxes.Add(boxes[boxIndex].BiggerBox()); break;
                            case "smaller": boxes.Add(boxes[boxIndex].SmallerBox()); break;
                            default: Console.WriteLine("Wrong input"); break;
                        } 
                        break;
                    case 7: 
                        Console.Write("Enter outside box index: ");
                        if (IsValidIndex(Console.ReadLine(), out int outsideBoxIndex))
                        {
                            Console.WriteLine(boxes[boxIndex].Nests(boxes[outsideBoxIndex]) ? "Fits" : "Not fits");
                        }
                        else
                        {
                            continue;
                        }
                        break;
                    default: Console.WriteLine("Wrong action"); break;
                }
            }

            Console.WriteLine("\n\n");
        }
    }

    static void CreateBox()
    {
        Console.Write("Ievadi 1 skaitli kubam, vai 3 skaitļus paralēlskaldnim: ");
        string[] input = Console.ReadLine().Split();
        
        try
        {
            if(input.Length == 1)
            {
                if (double.TryParse(input[0], out double result))
                {
                    boxes.Add(new Box(result));
                }
                else
                {
                    return;
                }
            }
            else if (input.Length == 3)
            {
                double[] sizes = new double[3];

                for (int i = 0; i < input.Length; i++)
                {
                    if (double.TryParse(input[i], out double result))
                    {
                        sizes[i] = result;
                    }
                    else
                    {
                        return;
                    }
                }

                boxes.Add(new Box(sizes[0], sizes[1], sizes[2]));
            }
            else
            {
                return;
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Invalid input: {ex.Message}");
        }
        
    }

    static void ChangeSizes()
    {
        try
        {
            Console.Write("Enter box width: ");
            double width = double.Parse(Console.ReadLine());
            Console.Write("Enter box height: ");
            double height = double.Parse(Console.ReadLine());
            Console.Write("Enter box length: ");
            double length = double.Parse(Console.ReadLine());
            boxes[boxIndex].Width = width;
            boxes[boxIndex].Height = height;
            boxes[boxIndex].Length = length;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Invalid inout: {ex.Message}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Not a number");
            return;
        }
    }

    static bool IsValidIndex(string input, out int index)
    {
        if (int.TryParse(input, out int result))
        {
            result--;
            if(result >= 0 && result < boxes.Count)
            {
                index = result;
                return true;
            }
            else
            {
                Console.WriteLine("Wrong number");
                index = 0;
                return false;
            }
        }
        Console.WriteLine("Not a number");
        index = 0;
        return false;
    }
}