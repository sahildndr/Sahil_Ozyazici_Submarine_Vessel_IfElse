namespace Sahil_Ozyazici_Submarine_Vessel_IfElse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cox = 0;
            int coy = 0;

            int coxMin = 0;
            int coxMax = 5;
            int coyMin = 0;
            int coyMax = 5;

            string face = "SOUTH";
            bool hasDeparted = false;

            Console.WriteLine("Surface Vessel Control System");
            Console.WriteLine("Commands: DEPART X,Y,FACE | SAIL | PORT | STARBOARD | STATUS | EXIT");

            while (true)
            {
                Console.Write("Enter command: ");
                string command = Console.ReadLine();

                command = command.Trim().ToUpper();

                if (command.StartsWith("DEPART"))
                {
                    string parameters = command.Replace("DEPART", "").Trim();
                    string[] parts = parameters.Split(',');

                    cox = int.Parse(parts[0]);
                    coy = int.Parse(parts[1]);
                    face = parts[2].Trim();

                    hasDeparted = true;

                    Console.WriteLine("Vessel departed.");
                }
                else if (command == "SAIL")
                {
                    if (hasDeparted == false)
                    {
                        Console.WriteLine("Vessel has not departed yet.");
                    }
                    else
                    {
                        int newCox = cox;
                        int newCoy = coy;

                        if (face == "NORTH")
                        {
                            newCoy = coy - 1;
                        }
                        else if (face == "SOUTH")
                        {
                            newCoy = coy + 1;
                        }
                        else if (face == "EAST")
                        {
                            newCox = cox + 1;
                        }
                        else if (face == "WEST")
                        {
                            newCox = cox - 1;
                        }

                        if (newCox >= coxMin && newCox <= coxMax &&
                            newCoy >= coyMin && newCoy <= coyMax)
                        {
                            cox = newCox;
                            coy = newCoy;

                            Console.WriteLine("Vessel sailed.");
                        }
                        else
                        {
                            Console.WriteLine("You are trying to sail out of the region.");
                        }
                    }
                }
                else if (command == "PORT")
                {
                    if (hasDeparted == false)
                    {
                        Console.WriteLine("Vessel has not departed yet.");
                    }
                    else
                    {
                        if (face == "NORTH")
                        {
                            face = "WEST";
                        }
                        else if (face == "SOUTH")
                        {
                            face = "EAST";
                        }
                        else if (face == "EAST")
                        {
                            face = "NORTH";
                        }
                        else if (face == "WEST")
                        {
                            face = "SOUTH";
                        }

                        Console.WriteLine("Vessel turned left.");
                    }
                }
                else if (command == "STARBOARD")
                {
                    if (hasDeparted == false)
                    {
                        Console.WriteLine("Vessel has not departed yet.");
                    }
                    else
                    {
                        if (face == "NORTH")
                        {
                            face = "EAST";
                        }
                        else if (face == "SOUTH")
                        {
                            face = "WEST";
                        }
                        else if (face == "EAST")
                        {
                            face = "SOUTH";
                        }
                        else if (face == "WEST")
                        {
                            face = "NORTH";
                        }

                        Console.WriteLine("Vessel turned right.");
                    }
                }
                else if (command == "STATUS")
                {
                    Console.WriteLine(cox + "," + coy + "," + face);
                }
                else if (command == "EXIT")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid command.");
                }
            }
        }
    }
}
