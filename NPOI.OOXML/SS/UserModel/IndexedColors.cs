using System;
using System.Collections.Generic;
using System.Text;
using NPOI.HSSF.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200000F RID: 15
	public class IndexedColors
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00005028 File Offset: 0x00003228
		private IndexedColors(int idx, HSSFColor color)
		{
			this.index = idx;
			this.hssfColor = color;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005040 File Offset: 0x00003240
		static IndexedColors()
		{
			IndexedColors.Black = new IndexedColors(8, new HSSFColor.Black());
			IndexedColors.White = new IndexedColors(9, new HSSFColor.White());
			IndexedColors.Red = new IndexedColors(10, new HSSFColor.Red());
			IndexedColors.BrightGreen = new IndexedColors(11, new HSSFColor.BrightGreen());
			IndexedColors.Blue = new IndexedColors(12, new HSSFColor.Blue());
			IndexedColors.Yellow = new IndexedColors(13, new HSSFColor.Yellow());
			IndexedColors.Pink = new IndexedColors(14, new HSSFColor.Pink());
			IndexedColors.Turquoise = new IndexedColors(15, new HSSFColor.Turquoise());
			IndexedColors.DarkRed = new IndexedColors(16, new HSSFColor.DarkRed());
			IndexedColors.Green = new IndexedColors(17, new HSSFColor.Green());
			IndexedColors.DarkBlue = new IndexedColors(18, new HSSFColor.DarkBlue());
			IndexedColors.DarkYellow = new IndexedColors(19, new HSSFColor.DarkYellow());
			IndexedColors.Violet = new IndexedColors(20, new HSSFColor.Violet());
			IndexedColors.Teal = new IndexedColors(21, new HSSFColor.Teal());
			IndexedColors.Grey25Percent = new IndexedColors(22, new HSSFColor.Grey25Percent());
			IndexedColors.Grey50Percent = new IndexedColors(23, new HSSFColor.Grey50Percent());
			IndexedColors.CornflowerBlue = new IndexedColors(24, new HSSFColor.CornflowerBlue());
			IndexedColors.Maroon = new IndexedColors(25, new HSSFColor.Maroon());
			IndexedColors.LemonChiffon = new IndexedColors(26, new HSSFColor.LemonChiffon());
			IndexedColors.Orchid = new IndexedColors(28, new HSSFColor.Orchid());
			IndexedColors.Coral = new IndexedColors(29, new HSSFColor.Coral());
			IndexedColors.RoyalBlue = new IndexedColors(30, new HSSFColor.RoyalBlue());
			IndexedColors.LightCornflowerBlue = new IndexedColors(31, new HSSFColor.LightCornflowerBlue());
			IndexedColors.SkyBlue = new IndexedColors(40, new HSSFColor.SkyBlue());
			IndexedColors.LightTurquoise = new IndexedColors(41, new HSSFColor.LightTurquoise());
			IndexedColors.LightGreen = new IndexedColors(42, new HSSFColor.LightGreen());
			IndexedColors.LightYellow = new IndexedColors(43, new HSSFColor.LightYellow());
			IndexedColors.PaleBlue = new IndexedColors(44, new HSSFColor.PaleBlue());
			IndexedColors.Rose = new IndexedColors(45, new HSSFColor.Rose());
			IndexedColors.Lavender = new IndexedColors(46, new HSSFColor.Lavender());
			IndexedColors.Tan = new IndexedColors(47, new HSSFColor.Tan());
			IndexedColors.LightBlue = new IndexedColors(48, new HSSFColor.LightBlue());
			IndexedColors.Aqua = new IndexedColors(49, new HSSFColor.Aqua());
			IndexedColors.Lime = new IndexedColors(50, new HSSFColor.Lime());
			IndexedColors.Gold = new IndexedColors(51, new HSSFColor.Gold());
			IndexedColors.LightOrange = new IndexedColors(52, new HSSFColor.LightOrange());
			IndexedColors.Orange = new IndexedColors(53, new HSSFColor.Orange());
			IndexedColors.BlueGrey = new IndexedColors(54, new HSSFColor.BlueGrey());
			IndexedColors.Grey40Percent = new IndexedColors(55, new HSSFColor.Grey40Percent());
			IndexedColors.DarkTeal = new IndexedColors(56, new HSSFColor.DarkTeal());
			IndexedColors.SeaGreen = new IndexedColors(57, new HSSFColor.SeaGreen());
			IndexedColors.DarkGreen = new IndexedColors(58, new HSSFColor.DarkGreen());
			IndexedColors.OliveGreen = new IndexedColors(59, new HSSFColor.OliveGreen());
			IndexedColors.Brown = new IndexedColors(60, new HSSFColor.Brown());
			IndexedColors.Plum = new IndexedColors(61, new HSSFColor.Plum());
			IndexedColors.Indigo = new IndexedColors(62, new HSSFColor.Indigo());
			IndexedColors.Grey80Percent = new IndexedColors(63, new HSSFColor.Grey80Percent());
			IndexedColors.Automatic = new IndexedColors(64, new HSSFColor.Automatic());
			IndexedColors.mappingName = new Dictionary<string, IndexedColors>();
			IndexedColors.mappingName.Add("black", IndexedColors.Black);
			IndexedColors.mappingName.Add("white", IndexedColors.White);
			IndexedColors.mappingName.Add("red", IndexedColors.Red);
			IndexedColors.mappingName.Add("brightgreen", IndexedColors.BrightGreen);
			IndexedColors.mappingName.Add("blue", IndexedColors.Blue);
			IndexedColors.mappingName.Add("yellow", IndexedColors.Yellow);
			IndexedColors.mappingName.Add("pink", IndexedColors.Pink);
			IndexedColors.mappingName.Add("turquoise", IndexedColors.Turquoise);
			IndexedColors.mappingName.Add("darkred", IndexedColors.DarkRed);
			IndexedColors.mappingName.Add("green", IndexedColors.Green);
			IndexedColors.mappingName.Add("darkblue", IndexedColors.DarkBlue);
			IndexedColors.mappingName.Add("darkyellow", IndexedColors.DarkYellow);
			IndexedColors.mappingName.Add("violet", IndexedColors.Violet);
			IndexedColors.mappingName.Add("teal", IndexedColors.Teal);
			IndexedColors.mappingName.Add("grey25percent", IndexedColors.Grey25Percent);
			IndexedColors.mappingName.Add("grey50percent", IndexedColors.Grey50Percent);
			IndexedColors.mappingName.Add("cornflowerblue", IndexedColors.CornflowerBlue);
			IndexedColors.mappingName.Add("maroon", IndexedColors.Maroon);
			IndexedColors.mappingName.Add("lemonchilffon", IndexedColors.LemonChiffon);
			IndexedColors.mappingName.Add("orchid", IndexedColors.Orchid);
			IndexedColors.mappingName.Add("coral", IndexedColors.Coral);
			IndexedColors.mappingName.Add("royalblue", IndexedColors.RoyalBlue);
			IndexedColors.mappingName.Add("lightcornflowerblue", IndexedColors.LightCornflowerBlue);
			IndexedColors.mappingName.Add("skyblue", IndexedColors.SkyBlue);
			IndexedColors.mappingName.Add("lightturquoise", IndexedColors.LightTurquoise);
			IndexedColors.mappingName.Add("lightgreen", IndexedColors.LightGreen);
			IndexedColors.mappingName.Add("lightyellow", IndexedColors.LightYellow);
			IndexedColors.mappingName.Add("paleblue", IndexedColors.PaleBlue);
			IndexedColors.mappingName.Add("rose", IndexedColors.Rose);
			IndexedColors.mappingName.Add("lavender", IndexedColors.Lavender);
			IndexedColors.mappingName.Add("tan", IndexedColors.Tan);
			IndexedColors.mappingName.Add("lightblue", IndexedColors.LightBlue);
			IndexedColors.mappingName.Add("aqua", IndexedColors.Aqua);
			IndexedColors.mappingName.Add("lime", IndexedColors.Lime);
			IndexedColors.mappingName.Add("gold", IndexedColors.Gold);
			IndexedColors.mappingName.Add("lightorange", IndexedColors.LightOrange);
			IndexedColors.mappingName.Add("orange", IndexedColors.Orange);
			IndexedColors.mappingName.Add("bluegrey", IndexedColors.BlueGrey);
			IndexedColors.mappingName.Add("grey40percent", IndexedColors.Grey40Percent);
			IndexedColors.mappingName.Add("darkteal", IndexedColors.DarkTeal);
			IndexedColors.mappingName.Add("seagreen", IndexedColors.SeaGreen);
			IndexedColors.mappingName.Add("darkgreen", IndexedColors.DarkGreen);
			IndexedColors.mappingName.Add("olivergreen", IndexedColors.OliveGreen);
			IndexedColors.mappingName.Add("brown", IndexedColors.Brown);
			IndexedColors.mappingName.Add("plum", IndexedColors.Plum);
			IndexedColors.mappingName.Add("indigo", IndexedColors.Indigo);
			IndexedColors.mappingName.Add("grey80percent", IndexedColors.Grey80Percent);
			IndexedColors.mappingName.Add("automatic", IndexedColors.Automatic);
			IndexedColors.mappingIndex = new Dictionary<int, IndexedColors>();
			IndexedColors.mappingIndex.Add(8, IndexedColors.Black);
			IndexedColors.mappingIndex.Add(9, IndexedColors.White);
			IndexedColors.mappingIndex.Add(10, IndexedColors.Red);
			IndexedColors.mappingIndex.Add(11, IndexedColors.BrightGreen);
			IndexedColors.mappingIndex.Add(12, IndexedColors.Blue);
			IndexedColors.mappingIndex.Add(13, IndexedColors.Yellow);
			IndexedColors.mappingIndex.Add(14, IndexedColors.Pink);
			IndexedColors.mappingIndex.Add(15, IndexedColors.Turquoise);
			IndexedColors.mappingIndex.Add(16, IndexedColors.DarkRed);
			IndexedColors.mappingIndex.Add(17, IndexedColors.Green);
			IndexedColors.mappingIndex.Add(18, IndexedColors.DarkBlue);
			IndexedColors.mappingIndex.Add(19, IndexedColors.DarkYellow);
			IndexedColors.mappingIndex.Add(20, IndexedColors.Violet);
			IndexedColors.mappingIndex.Add(21, IndexedColors.Teal);
			IndexedColors.mappingIndex.Add(22, IndexedColors.Grey25Percent);
			IndexedColors.mappingIndex.Add(23, IndexedColors.Grey50Percent);
			IndexedColors.mappingIndex.Add(24, IndexedColors.CornflowerBlue);
			IndexedColors.mappingIndex.Add(25, IndexedColors.Maroon);
			IndexedColors.mappingIndex.Add(26, IndexedColors.LemonChiffon);
			IndexedColors.mappingIndex.Add(28, IndexedColors.Orchid);
			IndexedColors.mappingIndex.Add(29, IndexedColors.Coral);
			IndexedColors.mappingIndex.Add(30, IndexedColors.RoyalBlue);
			IndexedColors.mappingIndex.Add(31, IndexedColors.LightCornflowerBlue);
			IndexedColors.mappingIndex.Add(40, IndexedColors.SkyBlue);
			IndexedColors.mappingIndex.Add(41, IndexedColors.LightTurquoise);
			IndexedColors.mappingIndex.Add(42, IndexedColors.LightGreen);
			IndexedColors.mappingIndex.Add(43, IndexedColors.LightYellow);
			IndexedColors.mappingIndex.Add(44, IndexedColors.PaleBlue);
			IndexedColors.mappingIndex.Add(45, IndexedColors.Rose);
			IndexedColors.mappingIndex.Add(46, IndexedColors.Lavender);
			IndexedColors.mappingIndex.Add(47, IndexedColors.Tan);
			IndexedColors.mappingIndex.Add(48, IndexedColors.LightBlue);
			IndexedColors.mappingIndex.Add(49, IndexedColors.Aqua);
			IndexedColors.mappingIndex.Add(50, IndexedColors.Lime);
			IndexedColors.mappingIndex.Add(51, IndexedColors.Gold);
			IndexedColors.mappingIndex.Add(52, IndexedColors.LightOrange);
			IndexedColors.mappingIndex.Add(53, IndexedColors.Orange);
			IndexedColors.mappingIndex.Add(54, IndexedColors.BlueGrey);
			IndexedColors.mappingIndex.Add(55, IndexedColors.Grey40Percent);
			IndexedColors.mappingIndex.Add(56, IndexedColors.DarkTeal);
			IndexedColors.mappingIndex.Add(57, IndexedColors.SeaGreen);
			IndexedColors.mappingIndex.Add(58, IndexedColors.DarkGreen);
			IndexedColors.mappingIndex.Add(59, IndexedColors.OliveGreen);
			IndexedColors.mappingIndex.Add(60, IndexedColors.Brown);
			IndexedColors.mappingIndex.Add(61, IndexedColors.Plum);
			IndexedColors.mappingIndex.Add(62, IndexedColors.Indigo);
			IndexedColors.mappingIndex.Add(63, IndexedColors.Grey80Percent);
			IndexedColors.mappingIndex.Add(64, IndexedColors.Automatic);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005A8B File Offset: 0x00003C8B
		public static IndexedColors ValueOf(string colorName)
		{
			if (IndexedColors.mappingName.ContainsKey(colorName.ToLower()))
			{
				return IndexedColors.mappingName[colorName.ToLower()];
			}
			return null;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005AB1 File Offset: 0x00003CB1
		public static IndexedColors ValueOf(int index)
		{
			if (IndexedColors.mappingIndex.ContainsKey(index))
			{
				return IndexedColors.mappingIndex[index];
			}
			return null;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005ACD File Offset: 0x00003CCD
		public byte[] RGB
		{
			get
			{
				return this.hssfColor.RGB;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005ADC File Offset: 0x00003CDC
		public string HexString
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(7);
				stringBuilder.Append('#');
				byte[] rgb = this.hssfColor.RGB;
				foreach (byte b in rgb)
				{
					stringBuilder.Append(b.ToString("x2"));
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005B37 File Offset: 0x00003D37
		public short Index
		{
			get
			{
				return (short)this.index;
			}
		}

		// Token: 0x0400002D RID: 45
		public static readonly IndexedColors Black;

		// Token: 0x0400002E RID: 46
		public static readonly IndexedColors White;

		// Token: 0x0400002F RID: 47
		public static readonly IndexedColors Red;

		// Token: 0x04000030 RID: 48
		public static readonly IndexedColors BrightGreen;

		// Token: 0x04000031 RID: 49
		public static readonly IndexedColors Blue;

		// Token: 0x04000032 RID: 50
		public static readonly IndexedColors Yellow;

		// Token: 0x04000033 RID: 51
		public static readonly IndexedColors Pink;

		// Token: 0x04000034 RID: 52
		public static readonly IndexedColors Turquoise;

		// Token: 0x04000035 RID: 53
		public static readonly IndexedColors DarkRed;

		// Token: 0x04000036 RID: 54
		public static readonly IndexedColors Green;

		// Token: 0x04000037 RID: 55
		public static readonly IndexedColors DarkBlue;

		// Token: 0x04000038 RID: 56
		public static readonly IndexedColors DarkYellow;

		// Token: 0x04000039 RID: 57
		public static readonly IndexedColors Violet;

		// Token: 0x0400003A RID: 58
		public static readonly IndexedColors Teal;

		// Token: 0x0400003B RID: 59
		public static readonly IndexedColors Grey25Percent;

		// Token: 0x0400003C RID: 60
		public static readonly IndexedColors Grey50Percent;

		// Token: 0x0400003D RID: 61
		public static readonly IndexedColors CornflowerBlue;

		// Token: 0x0400003E RID: 62
		public static readonly IndexedColors Maroon;

		// Token: 0x0400003F RID: 63
		public static readonly IndexedColors LemonChiffon;

		// Token: 0x04000040 RID: 64
		public static readonly IndexedColors Orchid;

		// Token: 0x04000041 RID: 65
		public static readonly IndexedColors Coral;

		// Token: 0x04000042 RID: 66
		public static readonly IndexedColors RoyalBlue;

		// Token: 0x04000043 RID: 67
		public static readonly IndexedColors LightCornflowerBlue;

		// Token: 0x04000044 RID: 68
		public static readonly IndexedColors SkyBlue;

		// Token: 0x04000045 RID: 69
		public static readonly IndexedColors LightTurquoise;

		// Token: 0x04000046 RID: 70
		public static readonly IndexedColors LightGreen;

		// Token: 0x04000047 RID: 71
		public static readonly IndexedColors LightYellow;

		// Token: 0x04000048 RID: 72
		public static readonly IndexedColors PaleBlue;

		// Token: 0x04000049 RID: 73
		public static readonly IndexedColors Rose;

		// Token: 0x0400004A RID: 74
		public static readonly IndexedColors Lavender;

		// Token: 0x0400004B RID: 75
		public static readonly IndexedColors Tan;

		// Token: 0x0400004C RID: 76
		public static readonly IndexedColors LightBlue;

		// Token: 0x0400004D RID: 77
		public static readonly IndexedColors Aqua;

		// Token: 0x0400004E RID: 78
		public static readonly IndexedColors Lime;

		// Token: 0x0400004F RID: 79
		public static readonly IndexedColors Gold;

		// Token: 0x04000050 RID: 80
		public static readonly IndexedColors LightOrange;

		// Token: 0x04000051 RID: 81
		public static readonly IndexedColors Orange;

		// Token: 0x04000052 RID: 82
		public static readonly IndexedColors BlueGrey;

		// Token: 0x04000053 RID: 83
		public static readonly IndexedColors Grey40Percent;

		// Token: 0x04000054 RID: 84
		public static readonly IndexedColors DarkTeal;

		// Token: 0x04000055 RID: 85
		public static readonly IndexedColors SeaGreen;

		// Token: 0x04000056 RID: 86
		public static readonly IndexedColors DarkGreen;

		// Token: 0x04000057 RID: 87
		public static readonly IndexedColors OliveGreen;

		// Token: 0x04000058 RID: 88
		public static readonly IndexedColors Brown;

		// Token: 0x04000059 RID: 89
		public static readonly IndexedColors Plum;

		// Token: 0x0400005A RID: 90
		public static readonly IndexedColors Indigo;

		// Token: 0x0400005B RID: 91
		public static readonly IndexedColors Grey80Percent;

		// Token: 0x0400005C RID: 92
		public static readonly IndexedColors Automatic;

		// Token: 0x0400005D RID: 93
		private int index;

		// Token: 0x0400005E RID: 94
		private HSSFColor hssfColor;

		// Token: 0x0400005F RID: 95
		private static Dictionary<string, IndexedColors> mappingName = null;

		// Token: 0x04000060 RID: 96
		private static Dictionary<int, IndexedColors> mappingIndex = null;
	}
}
