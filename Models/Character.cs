namespace CharacterEditor.Models
{
    // один герой, цифры на первом уровне как в доте
    public class Character
    {
        public string Name { get; set; }
        public string Attribute { get; set; }
        public string AttackType { get; set; }
        public int Level { get; set; } = 1;

        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Intelligence { get; set; }

        public int MinDamage { get; set; }   // урон без учета главного атрибута
        public int MaxDamage { get; set; }
        public int BaseArmor { get; set; }
        public int MoveSpeed { get; set; }
        public int Price { get; set; }

        // сила дает здоровье а интеллект ману
        public int Health => 120 + Strength * 22;
        public int Mana => 75 + Intelligence * 12;

        // ловкость добавляет броню
        public string Armor => (BaseArmor + Agility / 6.0).ToString("0.0");

        // главный атрибут добавляется к урону
        public string Damage => $"{MinDamage + MainValue}-{MaxDamage + MainValue}";

        private int MainValue
        {
            get
            {
                if (Attribute == "Сила") return Strength;
                if (Attribute == "Ловкость") return Agility;
                return Intelligence;
            }
        }
    }
}
