using System.Collections.ObjectModel;
using CharacterEditor.Models;

namespace CharacterEditor.ViewModels
{
    // тут лежат все данные
    public class MainViewModel
    {
        // мои персонажи
        public ObservableCollection<Character> Characters { get; } = new ObservableCollection<Character>
        {
            new Character { Name = "Axe", Attribute = "Сила", AttackType = "Ближний бой",
                Strength = 25, Agility = 18, Intelligence = 18, MinDamage = 31, MaxDamage = 35, BaseArmor = 0, MoveSpeed = 315 },
            new Character { Name = "Pudge", Attribute = "Сила", AttackType = "Ближний бой",
                Strength = 25, Agility = 13, Intelligence = 16, MinDamage = 45, MaxDamage = 51, BaseArmor = 0, MoveSpeed = 280 },
            new Character { Name = "Juggernaut", Attribute = "Ловкость", AttackType = "Ближний бой",
                Strength = 20, Agility = 32, Intelligence = 14, MinDamage = 22, MaxDamage = 24, BaseArmor = 0, MoveSpeed = 305 },
            new Character { Name = "Phantom Assassin", Attribute = "Ловкость", AttackType = "Ближний бой",
                Strength = 19, Agility = 22, Intelligence = 15, MinDamage = 35, MaxDamage = 37, BaseArmor = 1, MoveSpeed = 310 },
            new Character { Name = "Crystal Maiden", Attribute = "Интеллект", AttackType = "Дальний бой",
                Strength = 17, Agility = 16, Intelligence = 20, MinDamage = 28, MaxDamage = 34, BaseArmor = 0, MoveSpeed = 280 },
            new Character { Name = "Lina", Attribute = "Интеллект", AttackType = "Дальний бой",
                Strength = 21, Agility = 21, Intelligence = 28, MinDamage = 21, MaxDamage = 29, BaseArmor = 0, MoveSpeed = 290 }
        };

        // персонажи которых можно купить, цены придумал сам
        public ObservableCollection<Character> ShopCharacters { get; } = new ObservableCollection<Character>
        {
            new Character { Name = "Sven", Attribute = "Сила", AttackType = "Ближний бой",
                Strength = 24, Agility = 18, Intelligence = 16, MinDamage = 37, MaxDamage = 39, BaseArmor = 0, MoveSpeed = 325, Price = 1500 },
            new Character { Name = "Sniper", Attribute = "Ловкость", AttackType = "Дальний бой",
                Strength = 19, Agility = 27, Intelligence = 15, MinDamage = 13, MaxDamage = 19, BaseArmor = 0, MoveSpeed = 285, Price = 1200 },
            new Character { Name = "Drow Ranger", Attribute = "Ловкость", AttackType = "Дальний бой",
                Strength = 16, Agility = 24, Intelligence = 15, MinDamage = 27, MaxDamage = 34, BaseArmor = 0, MoveSpeed = 310, Price = 1800 },
            new Character { Name = "Lion", Attribute = "Интеллект", AttackType = "Дальний бой",
                Strength = 18, Agility = 18, Intelligence = 19, MinDamage = 29, MaxDamage = 35, BaseArmor = 0, MoveSpeed = 290, Price = 1400 }
        };
    }
}
