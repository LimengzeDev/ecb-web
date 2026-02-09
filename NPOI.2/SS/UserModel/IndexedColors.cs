using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000008 RID: 8
	public class IndexedColors
	{
		// Token: 0x0600002F RID: 47 RVA: 0x000027C4 File Offset: 0x000009C4
		private IndexedColors(int idx)
		{
			this.index = idx;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000027D3 File Offset: 0x000009D3
		public short Index
		{
			get
			{
				return (short)this.index;
			}
		}

		// Token: 0x0400001A RID: 26
		public static IndexedColors BLACK = new IndexedColors(8);

		// Token: 0x0400001B RID: 27
		public static IndexedColors WHITE = new IndexedColors(9);

		// Token: 0x0400001C RID: 28
		public static IndexedColors RED = new IndexedColors(10);

		// Token: 0x0400001D RID: 29
		public static IndexedColors BRIGHT_GREEN = new IndexedColors(11);

		// Token: 0x0400001E RID: 30
		public static IndexedColors BLUE = new IndexedColors(12);

		// Token: 0x0400001F RID: 31
		public static IndexedColors YELLOW = new IndexedColors(13);

		// Token: 0x04000020 RID: 32
		public static IndexedColors PINK = new IndexedColors(14);

		// Token: 0x04000021 RID: 33
		public static IndexedColors TURQUOISE = new IndexedColors(15);

		// Token: 0x04000022 RID: 34
		public static IndexedColors DARK_RED = new IndexedColors(16);

		// Token: 0x04000023 RID: 35
		public static IndexedColors GREEN = new IndexedColors(17);

		// Token: 0x04000024 RID: 36
		public static IndexedColors DARK_BLUE = new IndexedColors(18);

		// Token: 0x04000025 RID: 37
		public static IndexedColors DARK_YELLOW = new IndexedColors(19);

		// Token: 0x04000026 RID: 38
		public static IndexedColors VIOLET = new IndexedColors(20);

		// Token: 0x04000027 RID: 39
		public static IndexedColors TEAL = new IndexedColors(21);

		// Token: 0x04000028 RID: 40
		public static IndexedColors GREY_25_PERCENT = new IndexedColors(22);

		// Token: 0x04000029 RID: 41
		public static IndexedColors GREY_50_PERCENT = new IndexedColors(23);

		// Token: 0x0400002A RID: 42
		public static IndexedColors CORNFLOWER_BLUE = new IndexedColors(24);

		// Token: 0x0400002B RID: 43
		public static IndexedColors MAROON = new IndexedColors(25);

		// Token: 0x0400002C RID: 44
		public static IndexedColors LEMON_CHIFFON = new IndexedColors(26);

		// Token: 0x0400002D RID: 45
		public static IndexedColors ORCHID = new IndexedColors(28);

		// Token: 0x0400002E RID: 46
		public static IndexedColors CORAL = new IndexedColors(29);

		// Token: 0x0400002F RID: 47
		public static IndexedColors ROYAL_BLUE = new IndexedColors(30);

		// Token: 0x04000030 RID: 48
		public static IndexedColors LIGHT_CORNFLOWER_BLUE = new IndexedColors(31);

		// Token: 0x04000031 RID: 49
		public static IndexedColors SKY_BLUE = new IndexedColors(40);

		// Token: 0x04000032 RID: 50
		public static IndexedColors LIGHT_TURQUOISE = new IndexedColors(41);

		// Token: 0x04000033 RID: 51
		public static IndexedColors LIGHT_GREEN = new IndexedColors(42);

		// Token: 0x04000034 RID: 52
		public static IndexedColors LIGHT_YELLOW = new IndexedColors(43);

		// Token: 0x04000035 RID: 53
		public static IndexedColors PALE_BLUE = new IndexedColors(44);

		// Token: 0x04000036 RID: 54
		public static IndexedColors ROSE = new IndexedColors(45);

		// Token: 0x04000037 RID: 55
		public static IndexedColors LAVENDER = new IndexedColors(46);

		// Token: 0x04000038 RID: 56
		public static IndexedColors TAN = new IndexedColors(47);

		// Token: 0x04000039 RID: 57
		public static IndexedColors LIGHT_BLUE = new IndexedColors(48);

		// Token: 0x0400003A RID: 58
		public static IndexedColors AQUA = new IndexedColors(49);

		// Token: 0x0400003B RID: 59
		public static IndexedColors LIME = new IndexedColors(50);

		// Token: 0x0400003C RID: 60
		public static IndexedColors GOLD = new IndexedColors(51);

		// Token: 0x0400003D RID: 61
		public static IndexedColors LIGHT_ORANGE = new IndexedColors(52);

		// Token: 0x0400003E RID: 62
		public static IndexedColors ORANGE = new IndexedColors(53);

		// Token: 0x0400003F RID: 63
		public static IndexedColors BLUE_GREY = new IndexedColors(54);

		// Token: 0x04000040 RID: 64
		public static IndexedColors GREY_40_PERCENT = new IndexedColors(55);

		// Token: 0x04000041 RID: 65
		public static IndexedColors DARK_TEAL = new IndexedColors(56);

		// Token: 0x04000042 RID: 66
		public static IndexedColors SEA_GREEN = new IndexedColors(57);

		// Token: 0x04000043 RID: 67
		public static IndexedColors DARK_GREEN = new IndexedColors(58);

		// Token: 0x04000044 RID: 68
		public static IndexedColors OLIVE_GREEN = new IndexedColors(59);

		// Token: 0x04000045 RID: 69
		public static IndexedColors BROWN = new IndexedColors(60);

		// Token: 0x04000046 RID: 70
		public static IndexedColors PLUM = new IndexedColors(61);

		// Token: 0x04000047 RID: 71
		public static IndexedColors INDIGO = new IndexedColors(62);

		// Token: 0x04000048 RID: 72
		public static IndexedColors GREY_80_PERCENT = new IndexedColors(63);

		// Token: 0x04000049 RID: 73
		public static IndexedColors AUTOMATIC = new IndexedColors(64);

		// Token: 0x0400004A RID: 74
		private int index;
	}
}
