using System.Collections.Generic;

namespace AzerothEditor.Models;

public static class FlagsConstants
{
    public static List<Flag> AllowableRaces => new List<Flag>
    {
        new Flag { Bit = 0, Name = "Human (人类)" },
        new Flag { Bit = 1, Name = "Orc (兽人)" },
        new Flag { Bit = 2, Name = "Dwarf (矮人)" },
        new Flag { Bit = 3, Name = "Night Elf (暗夜精灵)" },
        new Flag { Bit = 4, Name = "Undead (亡灵)" },
        new Flag { Bit = 5, Name = "Tauren (牛头人)" },
        new Flag { Bit = 6, Name = "Gnome (侏儒)" },
        new Flag { Bit = 7, Name = "Troll (巨魔)" },
        new Flag { Bit = 8, Name = "Goblin (地精, 未使用)" },
        new Flag { Bit = 9, Name = "Blood Elf (血精灵)" },
        new Flag { Bit = 10, Name = "Draenei (德莱尼)" }
    };
}
