using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    enum LogWarning
    {
        Attack = 0,
        Sees = 1,
        Warning = 3,
        Death = 4,
        Invisible = 5
    }
    internal class BattleLog
    {
        protected void Logging(string person, LogWarning warning, string message)
        {
            GameStats.AllBattleLog.Add(person+ " " + warning + " " + message);
            GameStats.RoundBattleLog.Add(person + " " + warning + " " + message);
        }

        public static void ShowRoundBattleLog()
        {
            for (int i = 0; i < GameStats.RoundBattleLog.Count; i++)
            {
                Console.WriteLine(GameStats.RoundBattleLog[i]);
            }
            GameStats.RoundBattleLog.Clear();
        }

        public static void ShowAllBattleLog()
        {
            Console.Clear();
            Console.WriteLine("\v\v\t\t BattleLog \v");
            foreach (string item in GameStats.AllBattleLog)
            {
                Console.WriteLine($"\t {item} \v");
            }
            Console.ReadKey();
        }
    }
}
