using System;

namespace Inlämningsuppgift1C_
{
    internal class Program
    {
        static Random random = new Random();
        static string[] enemyNames = { "Rat", "Goblin", "Skeleton", "Bandit" };
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to this game!");
            Console.WriteLine("Enter your name please");

            string username = Console.ReadLine();
            Console.WriteLine("Please chose beetwen Warrior Mage or other");
            string classChoice = Console.ReadLine();
            Player player = new Player(username, classChoice);


            bool playing = true;
            while (playing)
            {
                Console.WriteLine("==== Game Menu ====");
                Console.WriteLine("[1] Play");
                Console.WriteLine("[2] Rest");
                Console.WriteLine("[3] Status");
                Console.WriteLine("[4]  Quit");
                Console.WriteLine("Choose");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                    
                        
                            Enemy enemy = EnemyInfo();
                            Race(player, enemy);
                        break;

                    case 2:
                     

                        Rest(player);
                        break;

                    case 3:
                        

                        player.ShowStatus();
                        break;

                    case 4:
                        playing = false;
                        Console.WriteLine("Game ending");
                        break;
                    default:
                        Console.WriteLine("Invalid choice please try again!!!");
                        break;


                }


           }


        }
        static Enemy EnemyInfo()
        {
            string name = enemyNames[random.Next(enemyNames.Length)];
            int hp = random.Next(20, 40);
            int damage = random.Next(5, 10);
            int gold = random.Next(5, 15);
            Console.WriteLine($"\nA {name} appears!");
            return new Enemy(name, hp, damage, gold);
        }

        static void Race(Player player, Enemy enemy)
        {
            while (player.GetHP() > 0 && enemy.GetHP() > 0)
            {
                Console.WriteLine("\n=== BATTLE ===");
                Console.WriteLine("[1] Attack");
                Console.WriteLine("[2] Heal");
                Console.WriteLine("[3] Run");
                Console.Write("Choose: ");
                int action = int.Parse(Console.ReadLine());

                if (action == 1)
                {
                    enemy.TakeDamage(player.GetDamage());
                    Console.WriteLine($"{player.GetName()} attacks {enemy.GetNmae()} for {player.GetDamage()} damage!");
                }
                else if (action == 2)
                {
                    player.Heal(10);
                    Console.WriteLine($"{player.GetName()} heals for 10 HP!");
                }
                else if (action == 3)
                {
                    Console.WriteLine($"{player.GetName()} runs away!");
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }


                if (enemy.GetHP() > 0)
                {
                    player.TakeDamage(enemy.GetDamage());
                    Console.WriteLine($"{enemy.GetNmae()} hits {player.GetName()} for {enemy.GetDamage()} damage!");
                }

  
                if (enemy.GetHP() <= 0)
                {
                    Console.WriteLine($"{enemy.GetNmae()} is defeated! You earn {enemy.GoldReward()} gold.");
                    player.AddGold(enemy.GoldReward());
                    break;
                }
                if (player.GetHP() <= 0)
                {
                    Console.WriteLine($"{player.GetName()} has been slain...");
                    break;
                }
            }
        }

        static void Rest(Player player)
            {
                int amount = 10;
                Console.WriteLine();
            }
        }


        class Player
        {
            string name;
            string className;
            int hp;
            int maxHP;
            int damage;
            int gold;

            public Player(string name, string className)
            {
                this.name = name;
                this.className = className;

                if (className.ToLower() == "warrior")
                {
                    maxHP = 100;
                    damage = 20;
                    Console.WriteLine($"{name} the class is Warrior");

                    Console.WriteLine();

                }
                else if (className.ToLower() == "mage")
                {
                    maxHP = 80;
                    damage = 15;
                    Console.WriteLine($"{name} the class is Mage");

                }

                else
                {
                    maxHP = 60;
                    damage = 8;
                    Console.WriteLine($"{name} is an Adventurer!");
                }

                hp = maxHP;
                gold = 0;

            }
            public string GetName() { return name; }
            public int GetHP() { return hp; }
            public int GetDamage() { return damage; }
            public int GetGold() { return gold; }

            public void TakeDamage(int amount) { hp -= amount; }
            public void Heal(int amount) { hp = Math.Min(hp + amount, maxHP); }
            public void AddGold(int amount) { gold += amount; }








            public void ShowStatus()
            {
                Console.WriteLine($"\n=== STATUS ===");
                Console.WriteLine($"Name: {name}");
                Console.WriteLine($"Class: {className}");
                Console.WriteLine($"HP: {hp}/{maxHP}");
                Console.WriteLine($"Damage: {damage}");
                Console.WriteLine($"Gold: {gold}");
                Console.WriteLine("==============\n");
            }


        }
        class Enemy
        {
            string name;
            int hp;
            int damage;
            int goldReWard;
            public Enemy(string name, int hp, int damage, int goldReward)
            {
                this.name = name;
                this.hp = hp;
                this.damage = damage;
                this.goldReWard = goldReward;

            }
            public string GetNmae() { return name; }

            public int GetHP() { return hp; }
            public int GetDamage() { return damage; }


            public int GoldReward() { return goldReWard; }

            public void TakeDamage(int amount) { hp -= amount; }
        }
    }

    


