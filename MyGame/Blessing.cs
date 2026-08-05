using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyGame
{
    enum BlessingType
    {
        SpiritOfLife = 0,    // Дух жизни
        Mercenary = 1,       // Наемник
        FalseImmortality = 2, // Ложное бессмертие
        DeathEdge = 3,       // Граница смерти
        Bloodlust = 4,      //Вампиризм
    }

    class Blessing
    {
        public BlessingType Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DetailedDescription { get; set; }

        // Словарь всех благословений
        public static Dictionary<BlessingType, Blessing> AllBlessings = new Dictionary<BlessingType, Blessing>()
        {
            { BlessingType.SpiritOfLife, new Blessing
                {
                    Type = BlessingType.SpiritOfLife,
                    Name = "Spirit of Life",
                    Description = "Heals you at the end of each round",
                    DetailedDescription = "At the end of each round, you receive a healing effect\n" +
                                          "equal to a health potion.\n" +
                                          "Gain +1 damage min value, if HP full.\n" +
                                          "But price of health potion randomized.\n"
                }
            },
            { BlessingType.Mercenary, new Blessing
                {
                    Type = BlessingType.Mercenary,
                    Name = "Mercenary",
                    Description = "Bonus gold on critical kills",
                    DetailedDescription = "When you kill an enemy with a critical hit,\n" +
                                          "you receive bonus gold equal to that enemy's\n" +
                                          "difference between min and max money reward.\n" +
                                          "Start with buffs for crits, but higher prices and lowwer money."
                }
            },
            { BlessingType.FalseImmortality, new Blessing
                {
                    Type = BlessingType.FalseImmortality,
                    Name = "False Immortality",
                    Description = "Survive death once by spending gold",
                    DetailedDescription = "The first time you would die, instead restore HP\n" +
                                          "by spending all your gold (1 HP per 1 gold).\n" +
                                          "Minimum restoration is half of your max HP.\n" +
                                          "If spent gold exceeds half HP, restore that amount\n" +
                                          "(but not more than max HP).\n"
                }
            },
            { BlessingType.DeathEdge, new Blessing
                {
                    Type = BlessingType.DeathEdge,
                    Name = "Death's Edge",
                    Description = "Lower HP = Higher damage",
                    DetailedDescription = "The less HP you have, the higher your damage.\n" +
                                          "For every 5 HP missing gain +1 damage.\n" +
                                          "On <=50% HP +1 d20 attack value. On <= 25% HP +2.\n" +
                                          "Also, you take less damage from attacks based on\n" +
                                          "the number of bosses killed (-1 per boss).\n" +
                                          "Start with 50% HP, but increased Max HP and health potion cost."
                }
            },
            { BlessingType.Bloodlust, new Blessing
                {
                    Type = BlessingType.Bloodlust,
                    Name = "Bloodlust",
                    Description = "Heal upon crit, increase maxHP upon kill",
                    DetailedDescription = "When you hit enemy with crit you heal 1d4 HP.\n" +
                                          "When you kill enemy you increase you maximum HP\n" +
                                          "on 1d2 and heal yourself with 1d5 + 1 HP."
                }
            }
        };

        // Получить благословение по типу
        public static Blessing GetBlessing(BlessingType type)
        {
            if (AllBlessings.TryGetValue(type, out Blessing blessing))
                return blessing;
            return null;
        }
    }
}