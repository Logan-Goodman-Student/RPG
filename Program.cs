Character player = Character.Create();

// use when needed, not until after Monday most likely..
// player.Level++;
// player.LevelUp();

class Character
{
    public string Name = "";
    public string Race = "";
    public string Alignment = "";
    public string Background = "";
    public int Level = 1;
    public Dictionary<string, int> Stats = new();
    public List<string> Classes = new();

    public static Character Create()
    {
        Character player = new Character();

        Console.Write("What is your character's name? ");
        player.Name = Console.ReadLine() ?? "";
        player.Race = RaceSelect(player.Name);
        player.Stats = StatRoll(player.Name);

        foreach (var bonus in GameData.Races[player.Race].AbilityBonuses)
        {
            player.Stats[bonus.Key] += bonus.Value;
        }

        Console.Clear();
        Console.WriteLine($"Scores after {player.Race} bonuses:");
        Console.WriteLine("--------------------------");
        foreach (var stat in player.Stats)
        {
            int mod = GetModifier(stat.Value);
            Console.WriteLine($"{stat.Key}: {stat.Value} ({mod:+#;-#;0})");
        }
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        player.Alignment = AlignmentSelect(player.Name);

        player.Classes.Add(ChooseStartingClass(player.Name));
        Console.WriteLine(
            $"\n{player.Name} is a {player.Alignment} {player.Race}, who is a level {player.Level} {player.Classes[0]}."
        );

        return player;
    }

    static int GetModifier(int score) => (int)Math.Floor((score - 10) / 2.0);

    static string RaceSelect(string name)
    {
        string[] races = GameData.Races.Keys.ToArray();
        Console.Clear();

        Console.WriteLine("Choose your character's race");
        for (int i = 0; i < races.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {races[i]}");
        }
        while (true)
        {
            Console.Write($"\nChoose 1-{races.Length}: ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= races.Length)
            {
                return races[choice - 1];
            }

            Console.WriteLine("Invalid selection. Please try again.");
        }
    }

    static Dictionary<string, int> StatRoll(string name)
    {
        Random stats = new Random();

        int[] allStats = new int[6];

        string[] statList =
        {
            "Strength",
            "Dexterity",
            "Constitution",
            "Intelligence",
            "Wisdom",
            "Charisma",
        };

        Dictionary<string, int> assignedStats = new Dictionary<string, int>();

        for (int i = 0; i < allStats.Length; i++)
        {
            allStats[i] = stats.Next(3, 19);
        }

        Console.Clear();
        Console.WriteLine($"{name}'s rolls: " + string.Join(", ", allStats));

        foreach (int stat in allStats)
        {
            bool assigned = false;

            do
            {
                Console.WriteLine($"\nWhich ability would you like to assign {stat} to?");

                for (int i = 0; i < statList.Length; i++)
                {
                    string ability = statList[i];

                    if (assignedStats.TryGetValue(ability, out int existingScore))
                    {
                        Console.WriteLine($"{i + 1}. {ability} — already assigned: {existingScore}");
                    }
                    else
                    {
                        Console.WriteLine($"{i + 1}. {ability}");
                    }
                }

                Console.Write("\nChoose 1-6: ");

                string input = (Console.ReadLine() ?? "").Trim();

                if (!int.TryParse(input, out int choice) || choice < 1 || choice > statList.Length)
                {
                    Console.WriteLine("Invalid input! Please enter a number from 1 to 6.");
                    continue;
                }

                string selectedAbility = statList[choice - 1];

                if (!assignedStats.TryAdd(selectedAbility, stat))
                {
                    Console.WriteLine("That ability already has a score. Choose another.");
                    continue;
                }

                Console.Clear();
                Console.WriteLine($"Assigned {stat} to {selectedAbility}!");

                assigned = true;
            } while (!assigned);
        }

        Console.WriteLine("\nYour rolled ability scores (before racial bonuses):");
        Console.WriteLine("--------------------------");

        foreach (string stat in statList)
        {
            int score = assignedStats[stat];
            int modifier = GetModifier(score);
            Console.WriteLine($"{stat}: {score} ({modifier:+#;-#;0})");
        }

        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        return assignedStats;
    }

    static string AlignmentSelect(string name)
    {
        string[] alignmentList =
        {
            "Lawful Good",
            "Lawful Neutral",
            "Lawful Evil",
            "Neutral Good",
            "True Neutral",
            "Neutral Evil",
            "Chaotic Good",
            "Chaotic Neutral",
            "Chaotic Evil",
        };

        Console.Clear();
        Console.WriteLine($"{name}, choose your alignment:");

        for (int i = 0; i < alignmentList.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {alignmentList[i]}");
        }

        while (true)
        {
            Console.Write($"\nChoose 1-{alignmentList.Length}: ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (
                int.TryParse(input, out int choice)
                && choice >= 1
                && choice <= alignmentList.Length
            )
            {
                return alignmentList[choice - 1];
            }

            Console.WriteLine("Invalid selection. Please try again.");
        }
    }

    static string ChooseStartingClass(string name)
    {
        string[] classes = GameData.ClassPrimary.Keys.ToArray();

        Console.Clear();
        Console.WriteLine($"{name}, choose your starting class:");

        for (int i = 0; i < classes.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {classes[i]}");
        }

        while (true)
        {
            Console.Write($"\nChoose 1-{classes.Length}: ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= classes.Length)
            {
                return classes[choice - 1];
            }

            Console.WriteLine("Invalid selection. Please try again.");
        }
    }

    public void LevelUp()
    {
        Console.WriteLine($"\n{Name} reached level {Level}!");

        // Every class must meet its 13 requirement.
        bool currentOk = Classes.All(c => Stats[GameData.ClassPrimary[c]] >= 13);

        List<string> eligible = new List<string>();

        if (currentOk && Classes.Count < 3)
        {
            eligible = GameData
                .ClassPrimary.Where(c => !Classes.Contains(c.Key) && Stats[c.Value] >= 13)
                .Select(c => c.Key)
                .ToList();
        }

        if (eligible.Count == 0)
        {
            Console.WriteLine(
                $"No multiclass options available. {Name} stays {string.Join("/", Classes)}."
            );
            return;
        }

        Console.WriteLine("\nYou may multiclass into:");
        Console.WriteLine("0. Stay in my current class(es)");

        for (int i = 0; i < eligible.Count; i++)
        {
            string cls = eligible[i];
            string ability = GameData.ClassPrimary[cls];
            Console.WriteLine($"{i + 1}. {cls} ({ability} {Stats[ability]})");
        }

        while (true)
        {
            Console.Write($"\nChoose 0-{eligible.Count}: ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (!int.TryParse(input, out int choice) || choice < 0 || choice > eligible.Count)
            {
                Console.WriteLine("Invalid selection. Please try again.");
                continue;
            }

            if (choice > 0)
            {
                Classes.Add(eligible[choice - 1]);
                Console.WriteLine($"{Name} multiclassed into {eligible[choice - 1]}!");
            }

            Console.WriteLine($"Classes: {string.Join("/", Classes)}");
            return;
        }
    }
}

class Race
{
    public Dictionary<string, int> AbilityBonuses = new();
    public int Speed;
}

static class GameData
{
    public static readonly Dictionary<string, string> ClassPrimary = new()
    {
        ["Artificer"] = "Intelligence",
        ["Barbarian"] = "Strength",
        ["Bard"] = "Charisma",
        ["Cleric"] = "Wisdom",
        ["Druid"] = "Wisdom",
        ["Fighter"] = "Strength",
        ["Monk"] = "Dexterity",
        ["Paladin"] = "Charisma",
        ["Ranger"] = "Dexterity",
        ["Rogue"] = "Dexterity",
        ["Sorcerer"] = "Charisma",
        ["Warlock"] = "Charisma",
        ["Wizard"] = "Intelligence",
    };

    public static readonly Dictionary<string, Race> Races = new()
    {
        ["Human"] = new Race
        {
            Speed = 30,
            AbilityBonuses = new()
            {
                ["Strength"] = 1,
                ["Dexterity"] = 1,
                ["Constitution"] = 1,
                ["Intelligence"] = 1,
                ["Wisdom"] = 1,
                ["Charisma"] = 1,
            },
        },
        ["Elf"] = new Race
        {
            Speed = 30,
            AbilityBonuses = new() { ["Dexterity"] = 2 },
        },
        ["Dwarf"] = new Race
        {
            Speed = 25,
            AbilityBonuses = new() { ["Constitution"] = 2 },
        },
        ["Halfling"] = new Race
        {
            Speed = 25,
            AbilityBonuses = new() { ["Dexterity"] = 2 },
        },
        ["Tiefling"] = new Race
        {
            Speed = 30,
            AbilityBonuses = new()
            {
                ["Charisma"] = 2,
                ["Intelligence"] = 1,
            },
        },
        ["Orc"] = new Race
        {
            Speed = 30,
            AbilityBonuses = new()
            {
                ["Strength"] = 2,
                ["Constitution"] = 1,
            },
        },
        ["Gnome"] = new Race
        {
            Speed = 25,
            AbilityBonuses = new() { ["Intelligence"] = 2 },
        },
        ["Dragonborn"] = new Race
        {
            Speed = 30,
            AbilityBonuses = new()
            {
                ["Strength"] = 2,
                ["Charisma"] = 1,
            },
        },
        ["Aasimar"] = new Race
        {
            Speed = 30,
            AbilityBonuses = new() { ["Charisma"] = 2 },
        },
        ["Goliath"] = new Race
        {
            Speed = 35,
            AbilityBonuses = new()
            {
                ["Strength"] = 2,
                ["Constitution"] = 1,
            },
        },
    };
}