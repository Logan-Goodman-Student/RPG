await RoleSelect();

static async Task RoleSelect()
{
    Console.WriteLine("What is your name?");
    string name = Console.ReadLine() ?? "";

    string[] classes =
    {
        "Artificer", "Barbarian", "Bard", "Cleric", "Druid",
        "Fighter", "Monk", "Paladin", "Ranger", "Rogue",
        "Sorcerer", "Warlock", "Wizard"
    };

    List<string> selectedRoles = new List<string>();

    Console.WriteLine("Select up to three roles from the list below:");
    await Task.Delay(2500);

    for (int i = 0; i < classes.Length; i++)
    {
        Console.WriteLine($"{i}: {classes[i]}");
    }

    do
    {
        Console.WriteLine(
            $"\n{name}, choose role {selectedRoles.Count + 1} of 3 " +
            $"(0-{classes.Length - 1}), or type 'done' to finish:"
        );

        string input = (Console.ReadLine() ?? "done").Trim();

        if (input.Equals("done", StringComparison.OrdinalIgnoreCase))
        {
            break;
        }

        if (!int.TryParse(input, out int role)
            || role < 0
            || role >= classes.Length)
        {
            Console.WriteLine("Invalid selection. Please try again.");
            continue;
        }

        if (selectedRoles.Contains(classes[role]))
        {
            Console.WriteLine("You already selected that role. Choose another.");
            continue;
        }

        selectedRoles.Add(classes[role]);
        Console.WriteLine($"Added: {classes[role]}");

    } while (selectedRoles.Count < 3);

    Console.WriteLine(
        selectedRoles.Count > 0
            ? $"\nYour roles: {string.Join(", ", selectedRoles)}"
            : "\nNo roles selected."
    );
}
