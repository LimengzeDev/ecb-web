using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Util
{
	// Token: 0x02000375 RID: 885
	public class HSSFColor : IColor
	{
		// Token: 0x060022C4 RID: 8900 RVA: 0x00073540 File Offset: 0x00071740
		public static Hashtable GetIndexHash()
		{
			if (HSSFColor.indexHash == null)
			{
				HSSFColor.indexHash = HSSFColor.CreateColorsByIndexMap();
			}
			return HSSFColor.indexHash;
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x00073558 File Offset: 0x00071758
		public static Hashtable GetMutableIndexHash()
		{
			return HSSFColor.CreateColorsByIndexMap();
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x00073560 File Offset: 0x00071760
		private static Hashtable CreateColorsByIndexMap()
		{
			HSSFColor[] allColors = HSSFColor.GetAllColors();
			Hashtable hashtable = new Hashtable(allColors.Length * 3 / 2);
			foreach (HSSFColor hssfcolor in allColors)
			{
				int indexed = (int)hssfcolor.Indexed;
				if (hashtable.ContainsKey(indexed))
				{
					HSSFColor hssfcolor2 = (HSSFColor)hashtable[indexed];
					throw new InvalidDataException(string.Concat(new object[]
					{
						"Dup color index (",
						indexed,
						") for colors (",
						hssfcolor2.GetType().Name,
						"),(",
						hssfcolor.GetType().Name,
						")"
					}));
				}
				hashtable[indexed] = hssfcolor;
			}
			foreach (HSSFColor hssfcolor3 in allColors)
			{
				int index = HSSFColor.GetIndex2(hssfcolor3);
				if (index != -1)
				{
					hashtable[index] = hssfcolor3;
				}
			}
			return hashtable;
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x0007366C File Offset: 0x0007186C
		private static int GetIndex2(HSSFColor color)
		{
			FieldInfo field = color.GetType().GetField("Index2", BindingFlags.Static | BindingFlags.Public);
			if (field == null)
			{
				return -1;
			}
			short value = (short)field.GetValue(color);
			return Convert.ToInt32(value);
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000736AC File Offset: 0x000718AC
		internal static HSSFColor[] GetAllColors()
		{
			return new HSSFColor[]
			{
				new HSSFColor.Black(),
				new HSSFColor.Brown(),
				new HSSFColor.OliveGreen(),
				new HSSFColor.DarkGreen(),
				new HSSFColor.DarkTeal(),
				new HSSFColor.DarkBlue(),
				new HSSFColor.Indigo(),
				new HSSFColor.Grey80Percent(),
				new HSSFColor.Orange(),
				new HSSFColor.DarkYellow(),
				new HSSFColor.Green(),
				new HSSFColor.Teal(),
				new HSSFColor.Blue(),
				new HSSFColor.BlueGrey(),
				new HSSFColor.Grey50Percent(),
				new HSSFColor.Red(),
				new HSSFColor.LightOrange(),
				new HSSFColor.Lime(),
				new HSSFColor.SeaGreen(),
				new HSSFColor.Aqua(),
				new HSSFColor.LightBlue(),
				new HSSFColor.Violet(),
				new HSSFColor.Grey40Percent(),
				new HSSFColor.Pink(),
				new HSSFColor.Gold(),
				new HSSFColor.Yellow(),
				new HSSFColor.BrightGreen(),
				new HSSFColor.Turquoise(),
				new HSSFColor.DarkRed(),
				new HSSFColor.SkyBlue(),
				new HSSFColor.Plum(),
				new HSSFColor.Grey25Percent(),
				new HSSFColor.Rose(),
				new HSSFColor.LightYellow(),
				new HSSFColor.LightGreen(),
				new HSSFColor.LightTurquoise(),
				new HSSFColor.PaleBlue(),
				new HSSFColor.Lavender(),
				new HSSFColor.White(),
				new HSSFColor.CornflowerBlue(),
				new HSSFColor.LemonChiffon(),
				new HSSFColor.Maroon(),
				new HSSFColor.Orchid(),
				new HSSFColor.Coral(),
				new HSSFColor.RoyalBlue(),
				new HSSFColor.LightCornflowerBlue(),
				new HSSFColor.Tan()
			};
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x00073860 File Offset: 0x00071A60
		public static Hashtable GetTripletHash()
		{
			return HSSFColor.CreateColorsByHexStringMap();
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x00073868 File Offset: 0x00071A68
		private static Hashtable CreateColorsByHexStringMap()
		{
			HSSFColor[] allColors = HSSFColor.GetAllColors();
			Hashtable hashtable = new Hashtable(allColors.Length * 3 / 2);
			foreach (HSSFColor hssfcolor in allColors)
			{
				string hexString = hssfcolor.GetHexString();
				if (hashtable.ContainsKey(hexString))
				{
					throw new InvalidDataException(string.Concat(new string[]
					{
						"Dup color hexString (",
						hexString,
						") for color (",
						hssfcolor.GetType().Name,
						")"
					}));
				}
				hashtable[hexString] = hssfcolor;
			}
			return hashtable;
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060022CB RID: 8907 RVA: 0x000738FB File Offset: 0x00071AFB
		public virtual short Indexed
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060022CC RID: 8908 RVA: 0x000738FE File Offset: 0x00071AFE
		public byte[] RGB
		{
			get
			{
				return this.GetTriplet();
			}
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x00073906 File Offset: 0x00071B06
		[Obsolete]
		public virtual byte[] GetTriplet()
		{
			return HSSFColor.Black.Triplet;
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x0007390D File Offset: 0x00071B0D
		public virtual string GetHexString()
		{
			return "0:0:0";
		}

		// Token: 0x040011BD RID: 4541
		public const short COLOR_NORMAL = 32767;

		// Token: 0x040011BE RID: 4542
		private static Hashtable indexHash;

		// Token: 0x02000376 RID: 886
		public class Black : HSSFColor
		{
			// Token: 0x17000A76 RID: 2678
			// (get) Token: 0x060022CF RID: 8911 RVA: 0x00073914 File Offset: 0x00071B14
			public override short Indexed
			{
				get
				{
					return 8;
				}
			}

			// Token: 0x060022D0 RID: 8912 RVA: 0x00073917 File Offset: 0x00071B17
			public override byte[] GetTriplet()
			{
				return HSSFColor.Black.Triplet;
			}

			// Token: 0x060022D1 RID: 8913 RVA: 0x0007391E File Offset: 0x00071B1E
			public override string GetHexString()
			{
				return "0:0:0";
			}

			// Token: 0x060022D3 RID: 8915 RVA: 0x00073928 File Offset: 0x00071B28
			// Note: this type is marked as 'beforefieldinit'.
			static Black()
			{
				byte[] triplet = new byte[3];
				HSSFColor.Black.Triplet = triplet;
			}

			// Token: 0x040011BF RID: 4543
			public const short Index = 8;

			// Token: 0x040011C0 RID: 4544
			public const string HexString = "0:0:0";

			// Token: 0x040011C1 RID: 4545
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000377 RID: 887
		public class Brown : HSSFColor
		{
			// Token: 0x17000A77 RID: 2679
			// (get) Token: 0x060022D4 RID: 8916 RVA: 0x0007394A File Offset: 0x00071B4A
			public override short Indexed
			{
				get
				{
					return 60;
				}
			}

			// Token: 0x060022D5 RID: 8917 RVA: 0x0007394E File Offset: 0x00071B4E
			public override byte[] GetTriplet()
			{
				return HSSFColor.Brown.Triplet;
			}

			// Token: 0x060022D6 RID: 8918 RVA: 0x00073955 File Offset: 0x00071B55
			public override string GetHexString()
			{
				return "9999:3333:0";
			}

			// Token: 0x060022D8 RID: 8920 RVA: 0x0007395C File Offset: 0x00071B5C
			// Note: this type is marked as 'beforefieldinit'.
			static Brown()
			{
				byte[] array = new byte[3];
				array[0] = 153;
				array[1] = 51;
				HSSFColor.Brown.Triplet = array;
			}

			// Token: 0x040011C2 RID: 4546
			public const short Index = 60;

			// Token: 0x040011C3 RID: 4547
			public const string HexString = "9999:3333:0";

			// Token: 0x040011C4 RID: 4548
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000378 RID: 888
		public class OliveGreen : HSSFColor
		{
			// Token: 0x17000A78 RID: 2680
			// (get) Token: 0x060022D9 RID: 8921 RVA: 0x0007398B File Offset: 0x00071B8B
			public override short Indexed
			{
				get
				{
					return 59;
				}
			}

			// Token: 0x060022DA RID: 8922 RVA: 0x0007398F File Offset: 0x00071B8F
			public override byte[] GetTriplet()
			{
				return HSSFColor.OliveGreen.Triplet;
			}

			// Token: 0x060022DB RID: 8923 RVA: 0x00073996 File Offset: 0x00071B96
			public override string GetHexString()
			{
				return "3333:3333:0";
			}

			// Token: 0x060022DD RID: 8925 RVA: 0x000739A0 File Offset: 0x00071BA0
			// Note: this type is marked as 'beforefieldinit'.
			static OliveGreen()
			{
				byte[] array = new byte[3];
				array[0] = 51;
				array[1] = 51;
				HSSFColor.OliveGreen.Triplet = array;
			}

			// Token: 0x040011C5 RID: 4549
			public const short Index = 59;

			// Token: 0x040011C6 RID: 4550
			public const string HexString = "3333:3333:0";

			// Token: 0x040011C7 RID: 4551
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000379 RID: 889
		public class DarkGreen : HSSFColor
		{
			// Token: 0x17000A79 RID: 2681
			// (get) Token: 0x060022DE RID: 8926 RVA: 0x000739CC File Offset: 0x00071BCC
			public override short Indexed
			{
				get
				{
					return 58;
				}
			}

			// Token: 0x060022DF RID: 8927 RVA: 0x000739D0 File Offset: 0x00071BD0
			public override byte[] GetTriplet()
			{
				return HSSFColor.DarkGreen.Triplet;
			}

			// Token: 0x060022E0 RID: 8928 RVA: 0x000739D7 File Offset: 0x00071BD7
			public override string GetHexString()
			{
				return "0:3333:0";
			}

			// Token: 0x060022E2 RID: 8930 RVA: 0x000739E0 File Offset: 0x00071BE0
			// Note: this type is marked as 'beforefieldinit'.
			static DarkGreen()
			{
				byte[] array = new byte[3];
				array[1] = 51;
				HSSFColor.DarkGreen.Triplet = array;
			}

			// Token: 0x040011C8 RID: 4552
			public const short Index = 58;

			// Token: 0x040011C9 RID: 4553
			public const string HexString = "0:3333:0";

			// Token: 0x040011CA RID: 4554
			public static readonly byte[] Triplet;
		}

		// Token: 0x0200037A RID: 890
		public class DarkTeal : HSSFColor
		{
			// Token: 0x17000A7A RID: 2682
			// (get) Token: 0x060022E3 RID: 8931 RVA: 0x00073A07 File Offset: 0x00071C07
			public override short Indexed
			{
				get
				{
					return 56;
				}
			}

			// Token: 0x060022E4 RID: 8932 RVA: 0x00073A0B File Offset: 0x00071C0B
			public override byte[] GetTriplet()
			{
				return HSSFColor.DarkTeal.Triplet;
			}

			// Token: 0x060022E5 RID: 8933 RVA: 0x00073A12 File Offset: 0x00071C12
			public override string GetHexString()
			{
				return "0:3333:6666";
			}

			// Token: 0x040011CB RID: 4555
			public const short Index = 56;

			// Token: 0x040011CC RID: 4556
			public const string HexString = "0:3333:6666";

			// Token: 0x040011CD RID: 4557
			public static readonly byte[] Triplet = new byte[]
			{
				0,
				51,
				102
			};
		}

		// Token: 0x0200037B RID: 891
		public class DarkBlue : HSSFColor
		{
			// Token: 0x17000A7B RID: 2683
			// (get) Token: 0x060022E8 RID: 8936 RVA: 0x00073A48 File Offset: 0x00071C48
			public override short Indexed
			{
				get
				{
					return 18;
				}
			}

			// Token: 0x060022E9 RID: 8937 RVA: 0x00073A4C File Offset: 0x00071C4C
			public override byte[] GetTriplet()
			{
				return HSSFColor.DarkBlue.Triplet;
			}

			// Token: 0x060022EA RID: 8938 RVA: 0x00073A53 File Offset: 0x00071C53
			public override string GetHexString()
			{
				return "0:0:8080";
			}

			// Token: 0x040011CE RID: 4558
			public const short Index = 18;

			// Token: 0x040011CF RID: 4559
			public const short Index2 = 32;

			// Token: 0x040011D0 RID: 4560
			public const string HexString = "0:0:8080";

			// Token: 0x040011D1 RID: 4561
			public static readonly byte[] Triplet = new byte[]
			{
				0,
				0,
				128
			};
		}

		// Token: 0x0200037C RID: 892
		public class Indigo : HSSFColor
		{
			// Token: 0x17000A7C RID: 2684
			// (get) Token: 0x060022ED RID: 8941 RVA: 0x00073A86 File Offset: 0x00071C86
			public override short Indexed
			{
				get
				{
					return 62;
				}
			}

			// Token: 0x060022EE RID: 8942 RVA: 0x00073A8A File Offset: 0x00071C8A
			public override byte[] GetTriplet()
			{
				return HSSFColor.Indigo.Triplet;
			}

			// Token: 0x060022EF RID: 8943 RVA: 0x00073A91 File Offset: 0x00071C91
			public override string GetHexString()
			{
				return "3333:3333:9999";
			}

			// Token: 0x040011D2 RID: 4562
			public const short Index = 62;

			// Token: 0x040011D3 RID: 4563
			public const string HexString = "3333:3333:9999";

			// Token: 0x040011D4 RID: 4564
			public static readonly byte[] Triplet = new byte[]
			{
				51,
				51,
				153
			};
		}

		// Token: 0x0200037D RID: 893
		public class Grey80Percent : HSSFColor
		{
			// Token: 0x17000A7D RID: 2685
			// (get) Token: 0x060022F2 RID: 8946 RVA: 0x00073ABB File Offset: 0x00071CBB
			public override short Indexed
			{
				get
				{
					return 63;
				}
			}

			// Token: 0x060022F3 RID: 8947 RVA: 0x00073ABF File Offset: 0x00071CBF
			public override byte[] GetTriplet()
			{
				return HSSFColor.Grey80Percent.Triplet;
			}

			// Token: 0x060022F4 RID: 8948 RVA: 0x00073AC6 File Offset: 0x00071CC6
			public override string GetHexString()
			{
				return "3333:3333:3333";
			}

			// Token: 0x040011D5 RID: 4565
			public const short Index = 63;

			// Token: 0x040011D6 RID: 4566
			public const string HexString = "3333:3333:3333";

			// Token: 0x040011D7 RID: 4567
			public static readonly byte[] Triplet = new byte[]
			{
				51,
				51,
				51
			};
		}

		// Token: 0x0200037E RID: 894
		public class DarkRed : HSSFColor
		{
			// Token: 0x17000A7E RID: 2686
			// (get) Token: 0x060022F7 RID: 8951 RVA: 0x00073AF3 File Offset: 0x00071CF3
			public override short Indexed
			{
				get
				{
					return 16;
				}
			}

			// Token: 0x060022F8 RID: 8952 RVA: 0x00073AF7 File Offset: 0x00071CF7
			public override byte[] GetTriplet()
			{
				return HSSFColor.DarkRed.Triplet;
			}

			// Token: 0x060022F9 RID: 8953 RVA: 0x00073AFE File Offset: 0x00071CFE
			public override string GetHexString()
			{
				return "8080:0:0";
			}

			// Token: 0x060022FB RID: 8955 RVA: 0x00073B08 File Offset: 0x00071D08
			// Note: this type is marked as 'beforefieldinit'.
			static DarkRed()
			{
				byte[] array = new byte[3];
				array[0] = 128;
				HSSFColor.DarkRed.Triplet = array;
			}

			// Token: 0x040011D8 RID: 4568
			public const short Index = 16;

			// Token: 0x040011D9 RID: 4569
			public const short Index2 = 37;

			// Token: 0x040011DA RID: 4570
			public const string HexString = "8080:0:0";

			// Token: 0x040011DB RID: 4571
			public static readonly byte[] Triplet;
		}

		// Token: 0x0200037F RID: 895
		public class Orange : HSSFColor
		{
			// Token: 0x17000A7F RID: 2687
			// (get) Token: 0x060022FC RID: 8956 RVA: 0x00073B32 File Offset: 0x00071D32
			public override short Indexed
			{
				get
				{
					return 53;
				}
			}

			// Token: 0x060022FD RID: 8957 RVA: 0x00073B36 File Offset: 0x00071D36
			public override byte[] GetTriplet()
			{
				return HSSFColor.Orange.Triplet;
			}

			// Token: 0x060022FE RID: 8958 RVA: 0x00073B3D File Offset: 0x00071D3D
			public override string GetHexString()
			{
				return "FFFF:6666:0";
			}

			// Token: 0x06002300 RID: 8960 RVA: 0x00073B44 File Offset: 0x00071D44
			// Note: this type is marked as 'beforefieldinit'.
			static Orange()
			{
				byte[] array = new byte[3];
				array[0] = byte.MaxValue;
				array[1] = 102;
				HSSFColor.Orange.Triplet = array;
			}

			// Token: 0x040011DC RID: 4572
			public const short Index = 53;

			// Token: 0x040011DD RID: 4573
			public const string HexString = "FFFF:6666:0";

			// Token: 0x040011DE RID: 4574
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000380 RID: 896
		public class DarkYellow : HSSFColor
		{
			// Token: 0x17000A80 RID: 2688
			// (get) Token: 0x06002301 RID: 8961 RVA: 0x00073B73 File Offset: 0x00071D73
			public override short Indexed
			{
				get
				{
					return 19;
				}
			}

			// Token: 0x06002302 RID: 8962 RVA: 0x00073B77 File Offset: 0x00071D77
			public override byte[] GetTriplet()
			{
				return HSSFColor.DarkYellow.Triplet;
			}

			// Token: 0x06002303 RID: 8963 RVA: 0x00073B7E File Offset: 0x00071D7E
			public override string GetHexString()
			{
				return "8080:8080:0";
			}

			// Token: 0x06002305 RID: 8965 RVA: 0x00073B88 File Offset: 0x00071D88
			// Note: this type is marked as 'beforefieldinit'.
			static DarkYellow()
			{
				byte[] array = new byte[3];
				array[0] = 128;
				array[1] = 128;
				HSSFColor.DarkYellow.Triplet = array;
			}

			// Token: 0x040011DF RID: 4575
			public const short Index = 19;

			// Token: 0x040011E0 RID: 4576
			public const string HexString = "8080:8080:0";

			// Token: 0x040011E1 RID: 4577
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000381 RID: 897
		public class Green : HSSFColor
		{
			// Token: 0x17000A81 RID: 2689
			// (get) Token: 0x06002306 RID: 8966 RVA: 0x00073BBA File Offset: 0x00071DBA
			public override short Indexed
			{
				get
				{
					return 17;
				}
			}

			// Token: 0x06002307 RID: 8967 RVA: 0x00073BBE File Offset: 0x00071DBE
			public override byte[] GetTriplet()
			{
				return HSSFColor.Green.Triplet;
			}

			// Token: 0x06002308 RID: 8968 RVA: 0x00073BC5 File Offset: 0x00071DC5
			public override string GetHexString()
			{
				return "0:8080:0";
			}

			// Token: 0x0600230A RID: 8970 RVA: 0x00073BCC File Offset: 0x00071DCC
			// Note: this type is marked as 'beforefieldinit'.
			static Green()
			{
				byte[] array = new byte[3];
				array[1] = 128;
				HSSFColor.Green.Triplet = array;
			}

			// Token: 0x040011E2 RID: 4578
			public const short Index = 17;

			// Token: 0x040011E3 RID: 4579
			public const string HexString = "0:8080:0";

			// Token: 0x040011E4 RID: 4580
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000382 RID: 898
		public class Teal : HSSFColor
		{
			// Token: 0x17000A82 RID: 2690
			// (get) Token: 0x0600230B RID: 8971 RVA: 0x00073BF6 File Offset: 0x00071DF6
			public override short Indexed
			{
				get
				{
					return 21;
				}
			}

			// Token: 0x0600230C RID: 8972 RVA: 0x00073BFA File Offset: 0x00071DFA
			public override byte[] GetTriplet()
			{
				return HSSFColor.Teal.Triplet;
			}

			// Token: 0x0600230D RID: 8973 RVA: 0x00073C01 File Offset: 0x00071E01
			public override string GetHexString()
			{
				return "0:8080:8080";
			}

			// Token: 0x040011E5 RID: 4581
			public const short Index = 21;

			// Token: 0x040011E6 RID: 4582
			public const short Index2 = 38;

			// Token: 0x040011E7 RID: 4583
			public const string HexString = "0:8080:8080";

			// Token: 0x040011E8 RID: 4584
			public static readonly byte[] Triplet = new byte[]
			{
				0,
				128,
				128
			};
		}

		// Token: 0x02000383 RID: 899
		public class Blue : HSSFColor
		{
			// Token: 0x17000A83 RID: 2691
			// (get) Token: 0x06002310 RID: 8976 RVA: 0x00073C3A File Offset: 0x00071E3A
			public override short Indexed
			{
				get
				{
					return 12;
				}
			}

			// Token: 0x06002311 RID: 8977 RVA: 0x00073C3E File Offset: 0x00071E3E
			public override byte[] GetTriplet()
			{
				return HSSFColor.Blue.Triplet;
			}

			// Token: 0x06002312 RID: 8978 RVA: 0x00073C45 File Offset: 0x00071E45
			public override string GetHexString()
			{
				return "0:0:FFFF";
			}

			// Token: 0x040011E9 RID: 4585
			public const short Index = 12;

			// Token: 0x040011EA RID: 4586
			public const short Index2 = 39;

			// Token: 0x040011EB RID: 4587
			public const string HexString = "0:0:FFFF";

			// Token: 0x040011EC RID: 4588
			public static readonly byte[] Triplet = new byte[]
			{
				0,
				0,
				byte.MaxValue
			};
		}

		// Token: 0x02000384 RID: 900
		public class BlueGrey : HSSFColor
		{
			// Token: 0x17000A84 RID: 2692
			// (get) Token: 0x06002315 RID: 8981 RVA: 0x00073C76 File Offset: 0x00071E76
			public override short Indexed
			{
				get
				{
					return 54;
				}
			}

			// Token: 0x06002316 RID: 8982 RVA: 0x00073C7A File Offset: 0x00071E7A
			public override byte[] GetTriplet()
			{
				return HSSFColor.BlueGrey.Triplet;
			}

			// Token: 0x06002317 RID: 8983 RVA: 0x00073C81 File Offset: 0x00071E81
			public override string GetHexString()
			{
				return "6666:6666:9999";
			}

			// Token: 0x040011ED RID: 4589
			public const short Index = 54;

			// Token: 0x040011EE RID: 4590
			public const string HexString = "6666:6666:9999";

			// Token: 0x040011EF RID: 4591
			public static readonly byte[] Triplet = new byte[]
			{
				102,
				102,
				153
			};
		}

		// Token: 0x02000385 RID: 901
		public class Grey50Percent : HSSFColor
		{
			// Token: 0x17000A85 RID: 2693
			// (get) Token: 0x0600231A RID: 8986 RVA: 0x00073CAB File Offset: 0x00071EAB
			public override short Indexed
			{
				get
				{
					return 23;
				}
			}

			// Token: 0x0600231B RID: 8987 RVA: 0x00073CAF File Offset: 0x00071EAF
			public override byte[] GetTriplet()
			{
				return HSSFColor.Grey50Percent.Triplet;
			}

			// Token: 0x0600231C RID: 8988 RVA: 0x00073CB6 File Offset: 0x00071EB6
			public override string GetHexString()
			{
				return "8080:8080:8080";
			}

			// Token: 0x040011F0 RID: 4592
			public const short Index = 23;

			// Token: 0x040011F1 RID: 4593
			public const string HexString = "8080:8080:8080";

			// Token: 0x040011F2 RID: 4594
			public static readonly byte[] Triplet = new byte[]
			{
				128,
				128,
				128
			};
		}

		// Token: 0x02000386 RID: 902
		public class Red : HSSFColor
		{
			// Token: 0x17000A86 RID: 2694
			// (get) Token: 0x0600231F RID: 8991 RVA: 0x00073CE3 File Offset: 0x00071EE3
			public override short Indexed
			{
				get
				{
					return 10;
				}
			}

			// Token: 0x06002320 RID: 8992 RVA: 0x00073CE7 File Offset: 0x00071EE7
			public override byte[] GetTriplet()
			{
				return HSSFColor.Red.Triplet;
			}

			// Token: 0x06002321 RID: 8993 RVA: 0x00073CEE File Offset: 0x00071EEE
			public override string GetHexString()
			{
				return "FFFF:0:0";
			}

			// Token: 0x06002323 RID: 8995 RVA: 0x00073CF8 File Offset: 0x00071EF8
			// Note: this type is marked as 'beforefieldinit'.
			static Red()
			{
				byte[] array = new byte[3];
				array[0] = byte.MaxValue;
				HSSFColor.Red.Triplet = array;
			}

			// Token: 0x040011F3 RID: 4595
			public const short Index = 10;

			// Token: 0x040011F4 RID: 4596
			public const string HexString = "FFFF:0:0";

			// Token: 0x040011F5 RID: 4597
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000387 RID: 903
		public class LightOrange : HSSFColor
		{
			// Token: 0x17000A87 RID: 2695
			// (get) Token: 0x06002324 RID: 8996 RVA: 0x00073D22 File Offset: 0x00071F22
			public override short Indexed
			{
				get
				{
					return 52;
				}
			}

			// Token: 0x06002325 RID: 8997 RVA: 0x00073D26 File Offset: 0x00071F26
			public override byte[] GetTriplet()
			{
				return HSSFColor.LightOrange.Triplet;
			}

			// Token: 0x06002326 RID: 8998 RVA: 0x00073D2D File Offset: 0x00071F2D
			public override string GetHexString()
			{
				return "FFFF:9999:0";
			}

			// Token: 0x06002328 RID: 9000 RVA: 0x00073D34 File Offset: 0x00071F34
			// Note: this type is marked as 'beforefieldinit'.
			static LightOrange()
			{
				byte[] array = new byte[3];
				array[0] = byte.MaxValue;
				array[1] = 153;
				HSSFColor.LightOrange.Triplet = array;
			}

			// Token: 0x040011F6 RID: 4598
			public const short Index = 52;

			// Token: 0x040011F7 RID: 4599
			public const string HexString = "FFFF:9999:0";

			// Token: 0x040011F8 RID: 4600
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000388 RID: 904
		public class Lime : HSSFColor
		{
			// Token: 0x17000A88 RID: 2696
			// (get) Token: 0x06002329 RID: 9001 RVA: 0x00073D66 File Offset: 0x00071F66
			public override short Indexed
			{
				get
				{
					return 50;
				}
			}

			// Token: 0x0600232A RID: 9002 RVA: 0x00073D6A File Offset: 0x00071F6A
			public override byte[] GetTriplet()
			{
				return HSSFColor.Lime.Triplet;
			}

			// Token: 0x0600232B RID: 9003 RVA: 0x00073D71 File Offset: 0x00071F71
			public override string GetHexString()
			{
				return "9999:CCCC:0";
			}

			// Token: 0x0600232D RID: 9005 RVA: 0x00073D78 File Offset: 0x00071F78
			// Note: this type is marked as 'beforefieldinit'.
			static Lime()
			{
				byte[] array = new byte[3];
				array[0] = 153;
				array[1] = 204;
				HSSFColor.Lime.Triplet = array;
			}

			// Token: 0x040011F9 RID: 4601
			public const short Index = 50;

			// Token: 0x040011FA RID: 4602
			public const string HexString = "9999:CCCC:0";

			// Token: 0x040011FB RID: 4603
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000389 RID: 905
		public class SeaGreen : HSSFColor
		{
			// Token: 0x17000A89 RID: 2697
			// (get) Token: 0x0600232E RID: 9006 RVA: 0x00073DAA File Offset: 0x00071FAA
			public override short Indexed
			{
				get
				{
					return 57;
				}
			}

			// Token: 0x0600232F RID: 9007 RVA: 0x00073DAE File Offset: 0x00071FAE
			public override byte[] GetTriplet()
			{
				return HSSFColor.SeaGreen.Triplet;
			}

			// Token: 0x06002330 RID: 9008 RVA: 0x00073DB5 File Offset: 0x00071FB5
			public override string GetHexString()
			{
				return "3333:9999:6666";
			}

			// Token: 0x040011FC RID: 4604
			public const short Index = 57;

			// Token: 0x040011FD RID: 4605
			public const string HexString = "3333:9999:6666";

			// Token: 0x040011FE RID: 4606
			public static readonly byte[] Triplet = new byte[]
			{
				51,
				153,
				102
			};
		}

		// Token: 0x0200038A RID: 906
		public class Aqua : HSSFColor
		{
			// Token: 0x17000A8A RID: 2698
			// (get) Token: 0x06002333 RID: 9011 RVA: 0x00073DE3 File Offset: 0x00071FE3
			public override short Indexed
			{
				get
				{
					return 49;
				}
			}

			// Token: 0x06002334 RID: 9012 RVA: 0x00073DE7 File Offset: 0x00071FE7
			public override byte[] GetTriplet()
			{
				return HSSFColor.Aqua.Triplet;
			}

			// Token: 0x06002335 RID: 9013 RVA: 0x00073DEE File Offset: 0x00071FEE
			public override string GetHexString()
			{
				return "3333:CCCC:CCCC";
			}

			// Token: 0x040011FF RID: 4607
			public const short Index = 49;

			// Token: 0x04001200 RID: 4608
			public const string HexString = "3333:CCCC:CCCC";

			// Token: 0x04001201 RID: 4609
			public static readonly byte[] Triplet = new byte[]
			{
				51,
				204,
				204
			};
		}

		// Token: 0x0200038B RID: 907
		public class LightBlue : HSSFColor
		{
			// Token: 0x17000A8B RID: 2699
			// (get) Token: 0x06002338 RID: 9016 RVA: 0x00073E1B File Offset: 0x0007201B
			public override short Indexed
			{
				get
				{
					return 48;
				}
			}

			// Token: 0x06002339 RID: 9017 RVA: 0x00073E1F File Offset: 0x0007201F
			public override byte[] GetTriplet()
			{
				return HSSFColor.LightBlue.Triplet;
			}

			// Token: 0x0600233A RID: 9018 RVA: 0x00073E26 File Offset: 0x00072026
			public override string GetHexString()
			{
				return "3333:6666:FFFF";
			}

			// Token: 0x04001202 RID: 4610
			public const short Index = 48;

			// Token: 0x04001203 RID: 4611
			public const string HexString = "3333:6666:FFFF";

			// Token: 0x04001204 RID: 4612
			public static readonly byte[] Triplet = new byte[]
			{
				51,
				102,
				byte.MaxValue
			};
		}

		// Token: 0x0200038C RID: 908
		public class Violet : HSSFColor
		{
			// Token: 0x17000A8C RID: 2700
			// (get) Token: 0x0600233D RID: 9021 RVA: 0x00073E53 File Offset: 0x00072053
			public override short Indexed
			{
				get
				{
					return 20;
				}
			}

			// Token: 0x0600233E RID: 9022 RVA: 0x00073E57 File Offset: 0x00072057
			public override byte[] GetTriplet()
			{
				return HSSFColor.Violet.Triplet;
			}

			// Token: 0x0600233F RID: 9023 RVA: 0x00073E5E File Offset: 0x0007205E
			public override string GetHexString()
			{
				return "8080:0:8080";
			}

			// Token: 0x04001205 RID: 4613
			public const short Index = 20;

			// Token: 0x04001206 RID: 4614
			public const short Index2 = 36;

			// Token: 0x04001207 RID: 4615
			public const string HexString = "8080:0:8080";

			// Token: 0x04001208 RID: 4616
			public static readonly byte[] Triplet = new byte[]
			{
				128,
				0,
				128
			};
		}

		// Token: 0x0200038D RID: 909
		public class Grey40Percent : HSSFColor
		{
			// Token: 0x17000A8D RID: 2701
			// (get) Token: 0x06002342 RID: 9026 RVA: 0x00073E9A File Offset: 0x0007209A
			public override short Indexed
			{
				get
				{
					return 55;
				}
			}

			// Token: 0x06002343 RID: 9027 RVA: 0x00073E9E File Offset: 0x0007209E
			public override byte[] GetTriplet()
			{
				return HSSFColor.Grey40Percent.Triplet;
			}

			// Token: 0x06002344 RID: 9028 RVA: 0x00073EA5 File Offset: 0x000720A5
			public override string GetHexString()
			{
				return "9696:9696:9696";
			}

			// Token: 0x04001209 RID: 4617
			public const short Index = 55;

			// Token: 0x0400120A RID: 4618
			public const string HexString = "9696:9696:9696";

			// Token: 0x0400120B RID: 4619
			public static readonly byte[] Triplet = new byte[]
			{
				150,
				150,
				150
			};
		}

		// Token: 0x0200038E RID: 910
		public class Pink : HSSFColor
		{
			// Token: 0x17000A8E RID: 2702
			// (get) Token: 0x06002347 RID: 9031 RVA: 0x00073ED3 File Offset: 0x000720D3
			public override short Indexed
			{
				get
				{
					return 14;
				}
			}

			// Token: 0x06002348 RID: 9032 RVA: 0x00073ED7 File Offset: 0x000720D7
			public override byte[] GetTriplet()
			{
				return HSSFColor.Pink.Triplet;
			}

			// Token: 0x06002349 RID: 9033 RVA: 0x00073EDE File Offset: 0x000720DE
			public override string GetHexString()
			{
				return "FFFF:0:FFFF";
			}

			// Token: 0x0400120C RID: 4620
			public const short Index = 14;

			// Token: 0x0400120D RID: 4621
			public const short Index2 = 33;

			// Token: 0x0400120E RID: 4622
			public const string HexString = "FFFF:0:FFFF";

			// Token: 0x0400120F RID: 4623
			public static readonly byte[] Triplet = new byte[]
			{
				byte.MaxValue,
				0,
				byte.MaxValue
			};
		}

		// Token: 0x0200038F RID: 911
		public class Gold : HSSFColor
		{
			// Token: 0x17000A8F RID: 2703
			// (get) Token: 0x0600234C RID: 9036 RVA: 0x00073F1A File Offset: 0x0007211A
			public override short Indexed
			{
				get
				{
					return 51;
				}
			}

			// Token: 0x0600234D RID: 9037 RVA: 0x00073F1E File Offset: 0x0007211E
			public override byte[] GetTriplet()
			{
				return HSSFColor.Gold.Triplet;
			}

			// Token: 0x0600234E RID: 9038 RVA: 0x00073F25 File Offset: 0x00072125
			public override string GetHexString()
			{
				return "FFFF:CCCC:0";
			}

			// Token: 0x06002350 RID: 9040 RVA: 0x00073F2C File Offset: 0x0007212C
			// Note: this type is marked as 'beforefieldinit'.
			static Gold()
			{
				byte[] array = new byte[3];
				array[0] = byte.MaxValue;
				array[1] = 204;
				HSSFColor.Gold.Triplet = array;
			}

			// Token: 0x04001210 RID: 4624
			public const short Index = 51;

			// Token: 0x04001211 RID: 4625
			public const string HexString = "FFFF:CCCC:0";

			// Token: 0x04001212 RID: 4626
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000390 RID: 912
		public class Yellow : HSSFColor
		{
			// Token: 0x17000A90 RID: 2704
			// (get) Token: 0x06002351 RID: 9041 RVA: 0x00073F5E File Offset: 0x0007215E
			public override short Indexed
			{
				get
				{
					return 13;
				}
			}

			// Token: 0x06002352 RID: 9042 RVA: 0x00073F62 File Offset: 0x00072162
			public override byte[] GetTriplet()
			{
				return HSSFColor.Yellow.Triplet;
			}

			// Token: 0x06002353 RID: 9043 RVA: 0x00073F69 File Offset: 0x00072169
			public override string GetHexString()
			{
				return "FFFF:FFFF:0";
			}

			// Token: 0x06002355 RID: 9045 RVA: 0x00073F70 File Offset: 0x00072170
			// Note: this type is marked as 'beforefieldinit'.
			static Yellow()
			{
				byte[] array = new byte[3];
				array[0] = byte.MaxValue;
				array[1] = byte.MaxValue;
				HSSFColor.Yellow.Triplet = array;
			}

			// Token: 0x04001213 RID: 4627
			public const short Index = 13;

			// Token: 0x04001214 RID: 4628
			public const short Index2 = 34;

			// Token: 0x04001215 RID: 4629
			public const string HexString = "FFFF:FFFF:0";

			// Token: 0x04001216 RID: 4630
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000391 RID: 913
		public class BrightGreen : HSSFColor
		{
			// Token: 0x06002356 RID: 9046 RVA: 0x00073FA2 File Offset: 0x000721A2
			public override string GetHexString()
			{
				return "0:FFFF:0";
			}

			// Token: 0x17000A91 RID: 2705
			// (get) Token: 0x06002357 RID: 9047 RVA: 0x00073FA9 File Offset: 0x000721A9
			public override short Indexed
			{
				get
				{
					return 11;
				}
			}

			// Token: 0x06002358 RID: 9048 RVA: 0x00073FAD File Offset: 0x000721AD
			public override byte[] GetTriplet()
			{
				return HSSFColor.BrightGreen.Triplet;
			}

			// Token: 0x0600235A RID: 9050 RVA: 0x00073FB4 File Offset: 0x000721B4
			// Note: this type is marked as 'beforefieldinit'.
			static BrightGreen()
			{
				byte[] array = new byte[3];
				array[1] = byte.MaxValue;
				HSSFColor.BrightGreen.Triplet = array;
			}

			// Token: 0x04001217 RID: 4631
			public const short Index = 11;

			// Token: 0x04001218 RID: 4632
			public const short Index2 = 35;

			// Token: 0x04001219 RID: 4633
			public const string HexString = "0:FFFF:0";

			// Token: 0x0400121A RID: 4634
			public static readonly byte[] Triplet;
		}

		// Token: 0x02000392 RID: 914
		public class Turquoise : HSSFColor
		{
			// Token: 0x17000A92 RID: 2706
			// (get) Token: 0x0600235B RID: 9051 RVA: 0x00073FDE File Offset: 0x000721DE
			public override short Indexed
			{
				get
				{
					return 15;
				}
			}

			// Token: 0x0600235C RID: 9052 RVA: 0x00073FE2 File Offset: 0x000721E2
			public override byte[] GetTriplet()
			{
				return HSSFColor.Turquoise.Triplet;
			}

			// Token: 0x0600235D RID: 9053 RVA: 0x00073FE9 File Offset: 0x000721E9
			public override string GetHexString()
			{
				return "0:FFFF:FFFF";
			}

			// Token: 0x0400121B RID: 4635
			public const short Index = 15;

			// Token: 0x0400121C RID: 4636
			public const short Index2 = 35;

			// Token: 0x0400121D RID: 4637
			public const string HexString = "0:FFFF:FFFF";

			// Token: 0x0400121E RID: 4638
			public static readonly byte[] Triplet = new byte[]
			{
				0,
				byte.MaxValue,
				byte.MaxValue
			};
		}

		// Token: 0x02000393 RID: 915
		public class SkyBlue : HSSFColor
		{
			// Token: 0x17000A93 RID: 2707
			// (get) Token: 0x06002360 RID: 9056 RVA: 0x00074022 File Offset: 0x00072222
			public override short Indexed
			{
				get
				{
					return 40;
				}
			}

			// Token: 0x06002361 RID: 9057 RVA: 0x00074026 File Offset: 0x00072226
			public override byte[] GetTriplet()
			{
				return HSSFColor.SkyBlue.Triplet;
			}

			// Token: 0x06002362 RID: 9058 RVA: 0x0007402D File Offset: 0x0007222D
			public override string GetHexString()
			{
				return "0:CCCC:FFFF";
			}

			// Token: 0x0400121F RID: 4639
			public const short Index = 40;

			// Token: 0x04001220 RID: 4640
			public const string HexString = "0:CCCC:FFFF";

			// Token: 0x04001221 RID: 4641
			public static readonly byte[] Triplet = new byte[]
			{
				0,
				204,
				byte.MaxValue
			};
		}

		// Token: 0x02000394 RID: 916
		public class Plum : HSSFColor
		{
			// Token: 0x17000A94 RID: 2708
			// (get) Token: 0x06002365 RID: 9061 RVA: 0x00074066 File Offset: 0x00072266
			public override short Indexed
			{
				get
				{
					return 61;
				}
			}

			// Token: 0x06002366 RID: 9062 RVA: 0x0007406A File Offset: 0x0007226A
			public override byte[] GetTriplet()
			{
				return HSSFColor.Plum.Triplet;
			}

			// Token: 0x06002367 RID: 9063 RVA: 0x00074071 File Offset: 0x00072271
			public override string GetHexString()
			{
				return "9999:3333:6666";
			}

			// Token: 0x04001222 RID: 4642
			public const short Index = 61;

			// Token: 0x04001223 RID: 4643
			public const short Index2 = 25;

			// Token: 0x04001224 RID: 4644
			public const string HexString = "9999:3333:6666";

			// Token: 0x04001225 RID: 4645
			public static readonly byte[] Triplet = new byte[]
			{
				153,
				51,
				102
			};
		}

		// Token: 0x02000395 RID: 917
		public class Grey25Percent : HSSFColor
		{
			// Token: 0x17000A95 RID: 2709
			// (get) Token: 0x0600236A RID: 9066 RVA: 0x0007409B File Offset: 0x0007229B
			public override short Indexed
			{
				get
				{
					return 22;
				}
			}

			// Token: 0x0600236B RID: 9067 RVA: 0x0007409F File Offset: 0x0007229F
			public override byte[] GetTriplet()
			{
				return HSSFColor.Grey25Percent.Triplet;
			}

			// Token: 0x0600236C RID: 9068 RVA: 0x000740A6 File Offset: 0x000722A6
			public override string GetHexString()
			{
				return "C0C0:C0C0:C0C0";
			}

			// Token: 0x04001226 RID: 4646
			public const short Index = 22;

			// Token: 0x04001227 RID: 4647
			public const string HexString = "C0C0:C0C0:C0C0";

			// Token: 0x04001228 RID: 4648
			public static readonly byte[] Triplet = new byte[]
			{
				192,
				192,
				192
			};
		}

		// Token: 0x02000396 RID: 918
		public class Rose : HSSFColor
		{
			// Token: 0x17000A96 RID: 2710
			// (get) Token: 0x0600236F RID: 9071 RVA: 0x000740D3 File Offset: 0x000722D3
			public override short Indexed
			{
				get
				{
					return 45;
				}
			}

			// Token: 0x06002370 RID: 9072 RVA: 0x000740D7 File Offset: 0x000722D7
			public override byte[] GetTriplet()
			{
				return HSSFColor.Rose.Triplet;
			}

			// Token: 0x06002371 RID: 9073 RVA: 0x000740DE File Offset: 0x000722DE
			public override string GetHexString()
			{
				return "FFFF:9999:CCCC";
			}

			// Token: 0x04001229 RID: 4649
			public const short Index = 45;

			// Token: 0x0400122A RID: 4650
			public const string HexString = "FFFF:9999:CCCC";

			// Token: 0x0400122B RID: 4651
			public static readonly byte[] Triplet = new byte[]
			{
				byte.MaxValue,
				153,
				204
			};
		}

		// Token: 0x02000397 RID: 919
		public class Tan : HSSFColor
		{
			// Token: 0x17000A97 RID: 2711
			// (get) Token: 0x06002374 RID: 9076 RVA: 0x0007410B File Offset: 0x0007230B
			public override short Indexed
			{
				get
				{
					return 47;
				}
			}

			// Token: 0x06002375 RID: 9077 RVA: 0x0007410F File Offset: 0x0007230F
			public override byte[] GetTriplet()
			{
				return HSSFColor.Tan.Triplet;
			}

			// Token: 0x06002376 RID: 9078 RVA: 0x00074116 File Offset: 0x00072316
			public override string GetHexString()
			{
				return "FFFF:CCCC:9999";
			}

			// Token: 0x0400122C RID: 4652
			public const short Index = 47;

			// Token: 0x0400122D RID: 4653
			public const string HexString = "FFFF:CCCC:9999";

			// Token: 0x0400122E RID: 4654
			public static readonly byte[] Triplet = new byte[]
			{
				byte.MaxValue,
				204,
				153
			};
		}

		// Token: 0x02000398 RID: 920
		public class LightYellow : HSSFColor
		{
			// Token: 0x17000A98 RID: 2712
			// (get) Token: 0x06002379 RID: 9081 RVA: 0x00074143 File Offset: 0x00072343
			public override short Indexed
			{
				get
				{
					return 43;
				}
			}

			// Token: 0x0600237A RID: 9082 RVA: 0x00074147 File Offset: 0x00072347
			public override byte[] GetTriplet()
			{
				return HSSFColor.LightYellow.Triplet;
			}

			// Token: 0x0600237B RID: 9083 RVA: 0x0007414E File Offset: 0x0007234E
			public override string GetHexString()
			{
				return "FFFF:FFFF:9999";
			}

			// Token: 0x0400122F RID: 4655
			public const short Index = 43;

			// Token: 0x04001230 RID: 4656
			public const string HexString = "FFFF:FFFF:9999";

			// Token: 0x04001231 RID: 4657
			public static readonly byte[] Triplet = new byte[]
			{
				byte.MaxValue,
				byte.MaxValue,
				153
			};
		}

		// Token: 0x02000399 RID: 921
		public class LightGreen : HSSFColor
		{
			// Token: 0x17000A99 RID: 2713
			// (get) Token: 0x0600237E RID: 9086 RVA: 0x0007417B File Offset: 0x0007237B
			public override short Indexed
			{
				get
				{
					return 42;
				}
			}

			// Token: 0x0600237F RID: 9087 RVA: 0x0007417F File Offset: 0x0007237F
			public override byte[] GetTriplet()
			{
				return HSSFColor.LightGreen.Triplet;
			}

			// Token: 0x06002380 RID: 9088 RVA: 0x00074186 File Offset: 0x00072386
			public override string GetHexString()
			{
				return "CCCC:FFFF:CCCC";
			}

			// Token: 0x04001232 RID: 4658
			public const short Index = 42;

			// Token: 0x04001233 RID: 4659
			public const string HexString = "CCCC:FFFF:CCCC";

			// Token: 0x04001234 RID: 4660
			public static readonly byte[] Triplet = new byte[]
			{
				204,
				byte.MaxValue,
				204
			};
		}

		// Token: 0x0200039A RID: 922
		public class LightTurquoise : HSSFColor
		{
			// Token: 0x17000A9A RID: 2714
			// (get) Token: 0x06002383 RID: 9091 RVA: 0x000741B3 File Offset: 0x000723B3
			public override short Indexed
			{
				get
				{
					return 41;
				}
			}

			// Token: 0x06002384 RID: 9092 RVA: 0x000741B7 File Offset: 0x000723B7
			public override byte[] GetTriplet()
			{
				return HSSFColor.LightTurquoise.Triplet;
			}

			// Token: 0x06002385 RID: 9093 RVA: 0x000741BE File Offset: 0x000723BE
			public override string GetHexString()
			{
				return "CCCC:FFFF:FFFF";
			}

			// Token: 0x04001235 RID: 4661
			public const short Index = 41;

			// Token: 0x04001236 RID: 4662
			public const short Index2 = 27;

			// Token: 0x04001237 RID: 4663
			public const string HexString = "CCCC:FFFF:FFFF";

			// Token: 0x04001238 RID: 4664
			public static readonly byte[] Triplet = new byte[]
			{
				204,
				byte.MaxValue,
				byte.MaxValue
			};
		}

		// Token: 0x0200039B RID: 923
		public class PaleBlue : HSSFColor
		{
			// Token: 0x17000A9B RID: 2715
			// (get) Token: 0x06002388 RID: 9096 RVA: 0x000741EB File Offset: 0x000723EB
			public override short Indexed
			{
				get
				{
					return 44;
				}
			}

			// Token: 0x06002389 RID: 9097 RVA: 0x000741EF File Offset: 0x000723EF
			public override byte[] GetTriplet()
			{
				return HSSFColor.PaleBlue.Triplet;
			}

			// Token: 0x0600238A RID: 9098 RVA: 0x000741F6 File Offset: 0x000723F6
			public override string GetHexString()
			{
				return "9999:CCCC:FFFF";
			}

			// Token: 0x04001239 RID: 4665
			public const short Index = 44;

			// Token: 0x0400123A RID: 4666
			public const string HexString = "9999:CCCC:FFFF";

			// Token: 0x0400123B RID: 4667
			public static readonly byte[] Triplet = new byte[]
			{
				153,
				204,
				byte.MaxValue
			};
		}

		// Token: 0x0200039C RID: 924
		public class Lavender : HSSFColor
		{
			// Token: 0x17000A9C RID: 2716
			// (get) Token: 0x0600238D RID: 9101 RVA: 0x00074223 File Offset: 0x00072423
			public override short Indexed
			{
				get
				{
					return 46;
				}
			}

			// Token: 0x0600238E RID: 9102 RVA: 0x00074227 File Offset: 0x00072427
			public override byte[] GetTriplet()
			{
				return HSSFColor.Lavender.Triplet;
			}

			// Token: 0x0600238F RID: 9103 RVA: 0x0007422E File Offset: 0x0007242E
			public override string GetHexString()
			{
				return "CCCC:9999:FFFF";
			}

			// Token: 0x0400123C RID: 4668
			public const short Index = 46;

			// Token: 0x0400123D RID: 4669
			public const string HexString = "CCCC:9999:FFFF";

			// Token: 0x0400123E RID: 4670
			public static readonly byte[] Triplet = new byte[]
			{
				204,
				153,
				byte.MaxValue
			};
		}

		// Token: 0x0200039D RID: 925
		public class White : HSSFColor
		{
			// Token: 0x17000A9D RID: 2717
			// (get) Token: 0x06002392 RID: 9106 RVA: 0x0007425B File Offset: 0x0007245B
			public override short Indexed
			{
				get
				{
					return 9;
				}
			}

			// Token: 0x06002393 RID: 9107 RVA: 0x0007425F File Offset: 0x0007245F
			public override byte[] GetTriplet()
			{
				return HSSFColor.White.Triplet;
			}

			// Token: 0x06002394 RID: 9108 RVA: 0x00074266 File Offset: 0x00072466
			public override string GetHexString()
			{
				return "FFFF:FFFF:FFFF";
			}

			// Token: 0x0400123F RID: 4671
			public const short Index = 9;

			// Token: 0x04001240 RID: 4672
			public const string HexString = "FFFF:FFFF:FFFF";

			// Token: 0x04001241 RID: 4673
			public static readonly byte[] Triplet = new byte[]
			{
				byte.MaxValue,
				byte.MaxValue,
				byte.MaxValue
			};
		}

		// Token: 0x0200039E RID: 926
		public class CornflowerBlue : HSSFColor
		{
			// Token: 0x17000A9E RID: 2718
			// (get) Token: 0x06002397 RID: 9111 RVA: 0x00074293 File Offset: 0x00072493
			public override short Indexed
			{
				get
				{
					return 24;
				}
			}

			// Token: 0x06002398 RID: 9112 RVA: 0x00074297 File Offset: 0x00072497
			public override byte[] GetTriplet()
			{
				return HSSFColor.CornflowerBlue.Triplet;
			}

			// Token: 0x06002399 RID: 9113 RVA: 0x0007429E File Offset: 0x0007249E
			public override string GetHexString()
			{
				return "9999:9999:FFFF";
			}

			// Token: 0x04001242 RID: 4674
			public const short Index = 24;

			// Token: 0x04001243 RID: 4675
			public const string HexString = "9999:9999:FFFF";

			// Token: 0x04001244 RID: 4676
			public static readonly byte[] Triplet = new byte[]
			{
				153,
				153,
				byte.MaxValue
			};
		}

		// Token: 0x0200039F RID: 927
		public class LemonChiffon : HSSFColor
		{
			// Token: 0x17000A9F RID: 2719
			// (get) Token: 0x0600239C RID: 9116 RVA: 0x000742CB File Offset: 0x000724CB
			public override short Indexed
			{
				get
				{
					return 26;
				}
			}

			// Token: 0x0600239D RID: 9117 RVA: 0x000742CF File Offset: 0x000724CF
			public override byte[] GetTriplet()
			{
				return HSSFColor.LemonChiffon.Triplet;
			}

			// Token: 0x0600239E RID: 9118 RVA: 0x000742D6 File Offset: 0x000724D6
			public override string GetHexString()
			{
				return "FFFF:FFFF:CCCC";
			}

			// Token: 0x04001245 RID: 4677
			public const short Index = 26;

			// Token: 0x04001246 RID: 4678
			public const string HexString = "FFFF:FFFF:CCCC";

			// Token: 0x04001247 RID: 4679
			public static readonly byte[] Triplet = new byte[]
			{
				byte.MaxValue,
				byte.MaxValue,
				204
			};
		}

		// Token: 0x020003A0 RID: 928
		public class Maroon : HSSFColor
		{
			// Token: 0x17000AA0 RID: 2720
			// (get) Token: 0x060023A1 RID: 9121 RVA: 0x00074303 File Offset: 0x00072503
			public override short Indexed
			{
				get
				{
					return 25;
				}
			}

			// Token: 0x060023A2 RID: 9122 RVA: 0x00074307 File Offset: 0x00072507
			public override byte[] GetTriplet()
			{
				return HSSFColor.Maroon.Triplet;
			}

			// Token: 0x060023A3 RID: 9123 RVA: 0x0007430E File Offset: 0x0007250E
			public override string GetHexString()
			{
				return "8000:0:0";
			}

			// Token: 0x060023A5 RID: 9125 RVA: 0x00074318 File Offset: 0x00072518
			// Note: this type is marked as 'beforefieldinit'.
			static Maroon()
			{
				byte[] array = new byte[3];
				array[0] = 127;
				HSSFColor.Maroon.Triplet = array;
			}

			// Token: 0x04001248 RID: 4680
			public const short Index = 25;

			// Token: 0x04001249 RID: 4681
			public const string HexString = "8000:0:0";

			// Token: 0x0400124A RID: 4682
			public static readonly byte[] Triplet;
		}

		// Token: 0x020003A1 RID: 929
		public class Orchid : HSSFColor
		{
			// Token: 0x17000AA1 RID: 2721
			// (get) Token: 0x060023A6 RID: 9126 RVA: 0x0007433F File Offset: 0x0007253F
			public override short Indexed
			{
				get
				{
					return 28;
				}
			}

			// Token: 0x060023A7 RID: 9127 RVA: 0x00074343 File Offset: 0x00072543
			public override byte[] GetTriplet()
			{
				return HSSFColor.Orchid.Triplet;
			}

			// Token: 0x060023A8 RID: 9128 RVA: 0x0007434A File Offset: 0x0007254A
			public override string GetHexString()
			{
				return "6666:0:6666";
			}

			// Token: 0x0400124B RID: 4683
			public const short Index = 28;

			// Token: 0x0400124C RID: 4684
			public const string HexString = "6666:0:6666";

			// Token: 0x0400124D RID: 4685
			public static readonly byte[] Triplet = new byte[]
			{
				102,
				0,
				102
			};
		}

		// Token: 0x020003A2 RID: 930
		public class Coral : HSSFColor
		{
			// Token: 0x17000AA2 RID: 2722
			// (get) Token: 0x060023AB RID: 9131 RVA: 0x00074380 File Offset: 0x00072580
			public override short Indexed
			{
				get
				{
					return 29;
				}
			}

			// Token: 0x060023AC RID: 9132 RVA: 0x00074384 File Offset: 0x00072584
			public override byte[] GetTriplet()
			{
				return HSSFColor.Coral.Triplet;
			}

			// Token: 0x060023AD RID: 9133 RVA: 0x0007438B File Offset: 0x0007258B
			public override string GetHexString()
			{
				return "FFFF:8080:8080";
			}

			// Token: 0x0400124E RID: 4686
			public const short Index = 29;

			// Token: 0x0400124F RID: 4687
			public const string HexString = "FFFF:8080:8080";

			// Token: 0x04001250 RID: 4688
			public static readonly byte[] Triplet = new byte[]
			{
				byte.MaxValue,
				128,
				128
			};
		}

		// Token: 0x020003A3 RID: 931
		public class RoyalBlue : HSSFColor
		{
			// Token: 0x17000AA3 RID: 2723
			// (get) Token: 0x060023B0 RID: 9136 RVA: 0x000743BB File Offset: 0x000725BB
			public override short Indexed
			{
				get
				{
					return 30;
				}
			}

			// Token: 0x060023B1 RID: 9137 RVA: 0x000743BF File Offset: 0x000725BF
			public override byte[] GetTriplet()
			{
				return HSSFColor.RoyalBlue.Triplet;
			}

			// Token: 0x060023B2 RID: 9138 RVA: 0x000743C6 File Offset: 0x000725C6
			public override string GetHexString()
			{
				return "0:6666:CCCC";
			}

			// Token: 0x04001251 RID: 4689
			public const short Index = 30;

			// Token: 0x04001252 RID: 4690
			public const string HexString = "0:6666:CCCC";

			// Token: 0x04001253 RID: 4691
			public static readonly byte[] Triplet = new byte[]
			{
				0,
				102,
				204
			};
		}

		// Token: 0x020003A4 RID: 932
		public class LightCornflowerBlue : HSSFColor
		{
			// Token: 0x17000AA4 RID: 2724
			// (get) Token: 0x060023B5 RID: 9141 RVA: 0x000743FF File Offset: 0x000725FF
			public override short Indexed
			{
				get
				{
					return 31;
				}
			}

			// Token: 0x060023B6 RID: 9142 RVA: 0x00074403 File Offset: 0x00072603
			public override byte[] GetTriplet()
			{
				return HSSFColor.LightCornflowerBlue.Triplet;
			}

			// Token: 0x060023B7 RID: 9143 RVA: 0x0007440A File Offset: 0x0007260A
			public override string GetHexString()
			{
				return "CCCC:CCCC:FFFF";
			}

			// Token: 0x04001254 RID: 4692
			public const short Index = 31;

			// Token: 0x04001255 RID: 4693
			public const string HexString = "CCCC:CCCC:FFFF";

			// Token: 0x04001256 RID: 4694
			public static readonly byte[] Triplet = new byte[]
			{
				204,
				204,
				byte.MaxValue
			};
		}

		// Token: 0x020003A5 RID: 933
		public class Automatic : HSSFColor
		{
			// Token: 0x060023BA RID: 9146 RVA: 0x0007443B File Offset: 0x0007263B
			public override byte[] GetTriplet()
			{
				return HSSFColor.Black.Triplet;
			}

			// Token: 0x060023BB RID: 9147 RVA: 0x00074442 File Offset: 0x00072642
			public override string GetHexString()
			{
				return "0:0:0";
			}

			// Token: 0x060023BC RID: 9148 RVA: 0x00074449 File Offset: 0x00072649
			public static HSSFColor GetInstance()
			{
				return HSSFColor.Automatic.instance;
			}

			// Token: 0x04001257 RID: 4695
			public const short Index = 64;

			// Token: 0x04001258 RID: 4696
			private static HSSFColor instance = new HSSFColor.Automatic();
		}
	}
}
