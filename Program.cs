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
    public HashSet<string> SkillProficiencies = new();

    public int ProficiencyBonus => 2 + (Level - 1) / 4;

    public int Initiative => Mod("Dexterity");

    public int ArmorClass => 10 + Mod("Dexterity");

    public int MaxHp
    {
        get
        {
            int hitDie = GameData.Classes[Classes[0]].HitDie;
            int firstLevel = hitDie + Mod("Constitution");
            int perLevel = hitDie / 2 + 1 + Mod("Constitution");
            return firstLevel + (Level - 1) * perLevel;
        }
    }

    public int PassivePerception => 10 + SkillBonus("Perception");

    int Mod(string ability) => GetModifier(Stats[ability]);

    public int SaveBonus(string ability)
    {
        bool proficient =
            Classes.Count > 0 && GameData.Classes[Classes[0]].Saves.Contains(ability);
        return Mod(ability) + (proficient ? ProficiencyBonus : 0);
    }

    public int SkillBonus(string skill)
    {
        int bonus = Mod(GameData.Skills[skill]);
        if (SkillProficiencies.Contains(skill))
        {
            bonus += ProficiencyBonus;
        }
        return bonus;
    }

    public void PrintSheet()
    {
        Console.Clear();
        string line = new string('=', 44);

        Console.WriteLine(line);
        Console.WriteLine($" {Name.ToUpper()}");
        Console.WriteLine($" Level {Level} {Race} {string.Join("/", Classes)}");
        Console.WriteLine($" Alignment: {Alignment}");
        if (Background != "")
        {
            Console.WriteLine($" Background: {Background}");
        }
        Console.WriteLine(line);

        Console.WriteLine($" HP {MaxHp,-4} AC {ArmorClass,-4} Init {Initiative:+#;-#;0}");
        Console.WriteLine(
            $" Speed {GameData.Races[Race].Speed} ft.   Proficiency {ProficiencyBonus:+#;-#;0}"
        );
        Console.WriteLine($" Passive Perception {PassivePerception}");

        Console.WriteLine("\n ABILITIES / SAVES");
        foreach (var stat in Stats)
        {
            bool prof = GameData.Classes[Classes[0]].Saves.Contains(stat.Key);
            Console.WriteLine(
                $" {(prof ? "*" : " ")} {stat.Key,-13} {stat.Value,2} ({GetModifier(stat.Value):+#;-#;0})  save {SaveBonus(stat.Key):+#;-#;0}"
            );
        }

        Console.WriteLine("\n SKILLS");
        foreach (string skill in GameData.Skills.Keys)
        {
            bool prof = SkillProficiencies.Contains(skill);
            Console.WriteLine($" {(prof ? "*" : " ")} {skill,-16} {SkillBonus(skill):+#;-#;0}");
        }

        Console.WriteLine($"\n * = proficient\n{line}");
    }

    public static Character Create()
    {
        Character player = new Character();

        player.Name = ReadName();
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
        Console.WriteLine("\nPress Enter to see your character sheet...");
        Console.ReadLine();

        player.PrintSheet();

        return player;
    }

    static int GetModifier(int score) => (int)Math.Floor((score - 10) / 2.0);

    static string ReadName()
    {
        while (true)
        {
            Console.Write("What is your character's name? ");
            string name = (Console.ReadLine() ?? "").Trim();

            if (name.Length > 0 && name.Length <= 30)
            {
                return name;
            }

            Console.WriteLine("Please enter a name between 1 and 30 characters.");
        }
    }

    static string ChooseFromList(string title, string[] options)
    {
        Console.Clear();
        Console.WriteLine(title);
        for (int i = 0; i < options.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {options[i]}");
        }

        while (true)
        {
            Console.Write($"\nChoose 1-{options.Length}: ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= options.Length)
            {
                return options[choice - 1];
            }

            Console.WriteLine("Invalid selection. Please try again.");
        }
    }

    static string RaceSelect(string name) =>
        ChooseFromList("Choose your character's race", GameData.Races.Keys.ToArray());

    static string AlignmentSelect(string name) =>
        ChooseFromList(
            $"{name}, choose your alignment:",
            new[]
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
            }
        );

    static string ChooseStartingClass(string name) =>
        ChooseFromList(
            $"{name}, choose your starting class:",
            GameData.ClassPrimary.Keys.ToArray()
        );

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
    public record ClassInfo(int HitDie, string[] Saves);

    public static readonly Dictionary<string, ClassInfo> Classes = new()
    {
        ["Artificer"] = new(8, new[] { "Constitution", "Intelligence" }),
        ["Barbarian"] = new(12, new[] { "Strength", "Constitution" }),
        ["Bard"] = new(8, new[] { "Dexterity", "Charisma" }),
        ["Cleric"] = new(8, new[] { "Wisdom", "Charisma" }),
        ["Druid"] = new(8, new[] { "Intelligence", "Wisdom" }),
        ["Fighter"] = new(10, new[] { "Strength", "Constitution" }),
        ["Monk"] = new(8, new[] { "Strength", "Dexterity" }),
        ["Paladin"] = new(10, new[] { "Wisdom", "Charisma" }),
        ["Ranger"] = new(10, new[] { "Strength", "Dexterity" }),
        ["Rogue"] = new(8, new[] { "Dexterity", "Intelligence" }),
        ["Sorcerer"] = new(6, new[] { "Constitution", "Charisma" }),
        ["Warlock"] = new(8, new[] { "Wisdom", "Charisma" }),
        ["Wizard"] = new(6, new[] { "Intelligence", "Wisdom" }),
    };

    public static readonly Dictionary<string, string> Skills = new()
    {
        ["Acrobatics"] = "Dexterity",
        ["Animal Handling"] = "Wisdom",
        ["Arcana"] = "Intelligence",
        ["Athletics"] = "Strength",
        ["Deception"] = "Charisma",
        ["History"] = "Intelligence",
        ["Insight"] = "Wisdom",
        ["Intimidation"] = "Charisma",
        ["Investigation"] = "Intelligence",
        ["Medicine"] = "Wisdom",
        ["Nature"] = "Intelligence",
        ["Perception"] = "Wisdom",
        ["Performance"] = "Charisma",
        ["Persuasion"] = "Charisma",
        ["Religion"] = "Intelligence",
        ["Sleight of Hand"] = "Dexterity",
        ["Stealth"] = "Dexterity",
        ["Survival"] = "Wisdom",
    };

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