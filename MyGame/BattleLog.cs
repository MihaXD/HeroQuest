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
    }
    internal class BattleLog
    {
        protected void Logging(string person, LogWarning warning, string message)
        {
            GameManager.AllBattleLog.Add(person+ " " + warning + " " + message);
            GameManager.RoundBattleLog.Add(person + " " + warning + " " + message);
        }

        public static void ShowRoundBattleLog()
        {
            for (int i = 0; i < GameManager.RoundBattleLog.Count; i++)
            {
                Console.WriteLine(GameManager.RoundBattleLog[i]);
            }
            GameManager.RoundBattleLog.Clear();
        }

        public static void ShowAllBattleLog()
        {
            Console.Clear();
            Console.WriteLine("\v\v\t\t BattleLog \v");
            foreach (string item in GameManager.AllBattleLog)
            {
                Console.WriteLine($"\t {item} \v");
            }
            Console.ReadKey();
        }
    }
}
