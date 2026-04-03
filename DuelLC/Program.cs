using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{
    internal class Program
    {
        public static int IntInput()
        {
            while (true)
            {

                if (int.TryParse(Console.ReadLine(), out int input) & input >= 0 & input <= 4)
                {
                    return input;
                }
                else
                {
                    Console.WriteLine("Неподходящее значение");
                }
            }

        }
        static void Main(string[] args)
        {
            int playerHp = 100;
            int playerStrength = 5;
            int playerDamage; 
            int enemyHp = 100;
            int enemyDamage;
            int step = 0;
            bool programWorking = true;

            IPLayerAttackStrategy playerStrategy;
            IEnemyAttackStrategy enemyStrategy = new AggresiveEnemyStrategy();
            PlayerDamagePipeline playerDamagePipeline = new PlayerDamagePipeline();
            playerDamagePipeline.Modifiers += DamageModifiers.ApplyPenaltyIfPlayerLow;
            playerDamagePipeline.Modifiers += DamageModifiers.ApplyBonusIfEnemyLow;
            DamageContext context;

            while (programWorking)
            {
                step++;
                Console.WriteLine($"--- Раунд {step} | Игрок {playerHp} HP | Сила {playerStrength} | Противник  {enemyHp} | Стратегия: {enemyStrategy.GetStrategyName()} ---");
                switch (PlayerChoose())
                {
                    case 0:
                        programWorking = false;
                        Console.WriteLine("Бой проигран");
                        break;
                    case 1:
                        playerStrategy = new LightPlayerAttackStrategy();
                        Console.WriteLine("Игрок наносит лёгкий удар");
                        playerDamage = playerStrategy.GetPlayerDamage(step, playerHp, enemyHp);
                        context = new DamageContext(step, enemyHp, playerHp);
                        playerDamagePipeline.Apply(ref playerDamage, context);
                        enemyHp -= playerDamage;
                        break;
                    case 2:
                        playerStrategy = new HeavyPlayerAttackStrategy(2);
                        Console.WriteLine($"Игрок наносит тяжёлый удар (база 12 + Сила * {step} = {playerStrategy.GetPlayerDamage(step, playerHp, enemyHp)})");
                        playerDamage = playerStrategy.GetPlayerDamage(step, playerHp, enemyHp);
                        context = new DamageContext(step, enemyHp, playerHp);
                        playerDamagePipeline.Apply(ref playerDamage, context);
                        enemyHp -= playerDamage;
                        break;
                    case 3:
                        Console.WriteLine("Ход потерян просто так)");
                        break;
                    case 4:
                        step--;
                        Console.WriteLine($"--- Игрок {playerHp} HP | Противник  {enemyHp} | Сила {playerStrength} | Раунд {step} | Стратегия: {enemyStrategy.GetStrategyName()} ---");
                        break;
                    default:
                        break;
                }
                if (enemyHp <= 0)
                {
                    programWorking = false;
                    Console.WriteLine("Противник умер");
                    break;
                } else if (enemyHp <= 25)
                {
                    enemyStrategy = new RandomEnemyStrategy();
                } else if (enemyHp <= 50) 
                {
                    enemyStrategy= new CarefulEnemyStrategy();
                }
                enemyDamage = enemyStrategy.GetEnemyDamage(step, enemyHp, playerHp);
                Console.WriteLine($"Противник наносит {enemyDamage} урона");
                playerHp -= enemyDamage;
                if (playerHp <= 0)
                {
                    programWorking = false;
                    Console.WriteLine("Игрок умер");
                    break;
                }
                Console.ReadKey();
                Console.Clear();
            }
            Console.ReadKey();
        }

        static int PlayerChoose()
        {
            Console.WriteLine(
               "1 - Легкий удар\n" +
                "2 - Тяжелый удар\n" +
                "3 - Отдых\n" +
                "4 - Показать состояние\n" +
                "0 - Выход"
                );
            Console.Write("Ваш выбор: ");
            int choosedAction = IntInput();
            return choosedAction;
        }
    }
}
