using System;
using System.Collections;
using System.IO;
using System.Reflection;

namespace NPOI.HSSF.Util
{
	// Token: 0x020001D0 RID: 464
	public class HSSFColor
	{
		// Token: 0x0600116B RID: 4459 RVA: 0x0002E5E5 File Offset: 0x0002C7E5
		public static Hashtable GetIndexHash()
		{
			return HSSFColor.CreateColorsByIndexMap();
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x0002E5EC File Offset: 0x0002C7EC
		private static Hashtable CreateColorsByIndexMap()
		{
			HSSFColor[] allColors = HSSFColor.GetAllColors();
			Hashtable hashtable = new Hashtable(allColors.Length * 3 / 2);
			foreach (HSSFColor hssfcolor in allColors)
			{
				int index = (int)hssfcolor.GetIndex();
				if (hashtable.ContainsKey(index))
				{
					HSSFColor hssfcolor2 = (HSSFColor)hashtable[index];
					throw new InvalidDataException(string.Concat(new object[]
					{
						"Dup color index (",
						index,
						") for colors (",
						hssfcolor2.GetType().Name,
						"),(",
						hssfcolor.GetType().Name,
						")"
					}));
				}
				hashtable[index] = hssfcolor;
			}
			foreach (HSSFColor hssfcolor3 in allColors)
			{
				int index2 = HSSFColor.GetIndex2(hssfcolor3);
				if (index2 != -1)
				{
					hashtable[index2] = hssfcolor3;
				}
			}
			return hashtable;
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0002E6F8 File Offset: 0x0002C8F8
		private static int GetIndex2(HSSFColor color)
		{
			FieldInfo field = color.GetType().GetField("index2", BindingFlags.Static | BindingFlags.Public);
			if (field == null)
			{
				return -1;
			}
			short value;
			try
			{
				value = (short)field.GetValue(color);
			}
			catch (ArgumentException)
			{
				throw;
			}
			catch (InvalidOperationException)
			{
				throw;
			}
			return Convert.ToInt32(value);
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0002E754 File Offset: 0x0002C954
		private static HSSFColor[] GetAllColors()
		{
			return new HSSFColor[]
			{
				new HSSFColor.BLACK(),
				new HSSFColor.BROWN(),
				new HSSFColor.OLIVE_GREEN(),
				new HSSFColor.DARK_GREEN(),
				new HSSFColor.DARK_TEAL(),
				new HSSFColor.DARK_BLUE(),
				new HSSFColor.INDIGO(),
				new HSSFColor.GREY_80_PERCENT(),
				new HSSFColor.ORANGE(),
				new HSSFColor.DARK_YELLOW(),
				new HSSFColor.GREEN(),
				new HSSFColor.TEAL(),
				new HSSFColor.BLUE(),
				new HSSFColor.BLUE_GREY(),
				new HSSFColor.GREY_50_PERCENT(),
				new HSSFColor.RED(),
				new HSSFColor.LIGHT_ORANGE(),
				new HSSFColor.LIME(),
				new HSSFColor.SEA_GREEN(),
				new HSSFColor.AQUA(),
				new HSSFColor.LIGHT_BLUE(),
				new HSSFColor.VIOLET(),
				new HSSFColor.GREY_40_PERCENT(),
				new HSSFColor.PINK(),
				new HSSFColor.GOLD(),
				new HSSFColor.YELLOW(),
				new HSSFColor.BRIGHT_GREEN(),
				new HSSFColor.TURQUOISE(),
				new HSSFColor.DARK_RED(),
				new HSSFColor.SKY_BLUE(),
				new HSSFColor.PLUM(),
				new HSSFColor.GREY_25_PERCENT(),
				new HSSFColor.ROSE(),
				new HSSFColor.LIGHT_YELLOW(),
				new HSSFColor.LIGHT_GREEN(),
				new HSSFColor.LIGHT_TURQUOISE(),
				new HSSFColor.PALE_BLUE(),
				new HSSFColor.LAVENDER(),
				new HSSFColor.WHITE(),
				new HSSFColor.CORNFLOWER_BLUE(),
				new HSSFColor.LEMON_CHIFFON(),
				new HSSFColor.MAROON(),
				new HSSFColor.ORCHID(),
				new HSSFColor.CORAL(),
				new HSSFColor.ROYAL_BLUE(),
				new HSSFColor.LIGHT_CORNFLOWER_BLUE(),
				new HSSFColor.TAN()
			};
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x0002E908 File Offset: 0x0002CB08
		public static Hashtable GetTripletHash()
		{
			return HSSFColor.CreateColorsByHexStringMap();
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x0002E910 File Offset: 0x0002CB10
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

		// Token: 0x06001171 RID: 4465 RVA: 0x0002E9A3 File Offset: 0x0002CBA3
		public virtual short GetIndex()
		{
			return HSSFColor.BLACK.index;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x0002E9AA File Offset: 0x0002CBAA
		public virtual short[] GetTriplet()
		{
			return HSSFColor.BLACK.triplet;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0002E9B1 File Offset: 0x0002CBB1
		public virtual string GetHexString()
		{
			return HSSFColor.BLACK.hexString;
		}

		// Token: 0x04000787 RID: 1927
		public static short COLOR_NORMAL = short.MaxValue;

		// Token: 0x020001D1 RID: 465
		public class BLACK : HSSFColor
		{
			// Token: 0x06001175 RID: 4469 RVA: 0x0002E9C4 File Offset: 0x0002CBC4
			public override short GetIndex()
			{
				return HSSFColor.BLACK.index;
			}

			// Token: 0x06001176 RID: 4470 RVA: 0x0002E9CB File Offset: 0x0002CBCB
			public override short[] GetTriplet()
			{
				return HSSFColor.BLACK.triplet;
			}

			// Token: 0x06001177 RID: 4471 RVA: 0x0002E9D2 File Offset: 0x0002CBD2
			public override string GetHexString()
			{
				return HSSFColor.BLACK.hexString;
			}

			// Token: 0x06001179 RID: 4473 RVA: 0x0002E9DC File Offset: 0x0002CBDC
			// Note: this type is marked as 'beforefieldinit'.
			static BLACK()
			{
				short[] array = new short[3];
				HSSFColor.BLACK.triplet = array;
				HSSFColor.BLACK.hexString = "0:0:0";
			}

			// Token: 0x04000788 RID: 1928
			public static short index = 8;

			// Token: 0x04000789 RID: 1929
			public static short[] triplet;

			// Token: 0x0400078A RID: 1930
			public static string hexString;
		}

		// Token: 0x020001D2 RID: 466
		public class BROWN : HSSFColor
		{
			// Token: 0x0600117A RID: 4474 RVA: 0x0002EA0E File Offset: 0x0002CC0E
			public override short GetIndex()
			{
				return HSSFColor.BROWN.index;
			}

			// Token: 0x0600117B RID: 4475 RVA: 0x0002EA15 File Offset: 0x0002CC15
			public override short[] GetTriplet()
			{
				return HSSFColor.BROWN.triplet;
			}

			// Token: 0x0600117C RID: 4476 RVA: 0x0002EA1C File Offset: 0x0002CC1C
			public override string GetHexString()
			{
				return HSSFColor.BROWN.hexString;
			}

			// Token: 0x0600117E RID: 4478 RVA: 0x0002EA24 File Offset: 0x0002CC24
			// Note: this type is marked as 'beforefieldinit'.
			static BROWN()
			{
				short[] array = new short[3];
				array[0] = 153;
				array[1] = 51;
				HSSFColor.BROWN.triplet = array;
				HSSFColor.BROWN.hexString = "9999:3333:0";
			}

			// Token: 0x0400078B RID: 1931
			public static short index = 60;

			// Token: 0x0400078C RID: 1932
			public static short[] triplet;

			// Token: 0x0400078D RID: 1933
			public static string hexString;
		}

		// Token: 0x020001D3 RID: 467
		public class OLIVE_GREEN : HSSFColor
		{
			// Token: 0x0600117F RID: 4479 RVA: 0x0002EA64 File Offset: 0x0002CC64
			public override short GetIndex()
			{
				return HSSFColor.OLIVE_GREEN.index;
			}

			// Token: 0x06001180 RID: 4480 RVA: 0x0002EA6B File Offset: 0x0002CC6B
			public override short[] GetTriplet()
			{
				return HSSFColor.OLIVE_GREEN.triplet;
			}

			// Token: 0x06001181 RID: 4481 RVA: 0x0002EA72 File Offset: 0x0002CC72
			public override string GetHexString()
			{
				return HSSFColor.OLIVE_GREEN.hexString;
			}

			// Token: 0x06001183 RID: 4483 RVA: 0x0002EA7C File Offset: 0x0002CC7C
			// Note: this type is marked as 'beforefieldinit'.
			static OLIVE_GREEN()
			{
				short[] array = new short[3];
				array[0] = 51;
				array[1] = 51;
				HSSFColor.OLIVE_GREEN.triplet = array;
				HSSFColor.OLIVE_GREEN.hexString = "3333:3333:0";
			}

			// Token: 0x0400078E RID: 1934
			public static short index = 59;

			// Token: 0x0400078F RID: 1935
			public static short[] triplet;

			// Token: 0x04000790 RID: 1936
			public static string hexString;
		}

		// Token: 0x020001D4 RID: 468
		public class DARK_GREEN : HSSFColor
		{
			// Token: 0x06001184 RID: 4484 RVA: 0x0002EAB9 File Offset: 0x0002CCB9
			public override short GetIndex()
			{
				return HSSFColor.DARK_GREEN.index;
			}

			// Token: 0x06001185 RID: 4485 RVA: 0x0002EAC0 File Offset: 0x0002CCC0
			public override short[] GetTriplet()
			{
				return HSSFColor.DARK_GREEN.triplet;
			}

			// Token: 0x06001186 RID: 4486 RVA: 0x0002EAC7 File Offset: 0x0002CCC7
			public override string GetHexString()
			{
				return HSSFColor.DARK_GREEN.hexString;
			}

			// Token: 0x06001188 RID: 4488 RVA: 0x0002EAD0 File Offset: 0x0002CCD0
			// Note: this type is marked as 'beforefieldinit'.
			static DARK_GREEN()
			{
				short[] array = new short[3];
				array[1] = 51;
				HSSFColor.DARK_GREEN.triplet = array;
				HSSFColor.DARK_GREEN.hexString = "0:3333:0";
			}

			// Token: 0x04000791 RID: 1937
			public static short index = 58;

			// Token: 0x04000792 RID: 1938
			public static short[] triplet;

			// Token: 0x04000793 RID: 1939
			public static string hexString;
		}

		// Token: 0x020001D5 RID: 469
		public class DARK_TEAL : HSSFColor
		{
			// Token: 0x06001189 RID: 4489 RVA: 0x0002EB08 File Offset: 0x0002CD08
			public override short GetIndex()
			{
				return HSSFColor.DARK_TEAL.index;
			}

			// Token: 0x0600118A RID: 4490 RVA: 0x0002EB0F File Offset: 0x0002CD0F
			public override short[] GetTriplet()
			{
				return HSSFColor.DARK_TEAL.triplet;
			}

			// Token: 0x0600118B RID: 4491 RVA: 0x0002EB16 File Offset: 0x0002CD16
			public override string GetHexString()
			{
				return HSSFColor.DARK_TEAL.hexString;
			}

			// Token: 0x04000794 RID: 1940
			public static short index = 56;

			// Token: 0x04000795 RID: 1941
			public static short[] triplet = new short[]
			{
				0,
				51,
				102
			};

			// Token: 0x04000796 RID: 1942
			public static string hexString = "0:3333:6666";
		}

		// Token: 0x020001D6 RID: 470
		public class DARK_BLUE : HSSFColor
		{
			// Token: 0x0600118E RID: 4494 RVA: 0x0002EB5D File Offset: 0x0002CD5D
			public override short GetIndex()
			{
				return HSSFColor.DARK_BLUE.index;
			}

			// Token: 0x0600118F RID: 4495 RVA: 0x0002EB64 File Offset: 0x0002CD64
			public override short[] GetTriplet()
			{
				return HSSFColor.DARK_BLUE.triplet;
			}

			// Token: 0x06001190 RID: 4496 RVA: 0x0002EB6B File Offset: 0x0002CD6B
			public override string GetHexString()
			{
				return HSSFColor.DARK_BLUE.hexString;
			}

			// Token: 0x04000797 RID: 1943
			public static short index = 18;

			// Token: 0x04000798 RID: 1944
			public static short index2 = 32;

			// Token: 0x04000799 RID: 1945
			public static short[] triplet = new short[]
			{
				0,
				0,
				128
			};

			// Token: 0x0400079A RID: 1946
			public static string hexString = "0:0:8080";
		}

		// Token: 0x020001D7 RID: 471
		public class INDIGO : HSSFColor
		{
			// Token: 0x06001193 RID: 4499 RVA: 0x0002EBB6 File Offset: 0x0002CDB6
			public override short GetIndex()
			{
				return HSSFColor.INDIGO.index;
			}

			// Token: 0x06001194 RID: 4500 RVA: 0x0002EBBD File Offset: 0x0002CDBD
			public override short[] GetTriplet()
			{
				return HSSFColor.INDIGO.triplet;
			}

			// Token: 0x06001195 RID: 4501 RVA: 0x0002EBC4 File Offset: 0x0002CDC4
			public override string GetHexString()
			{
				return HSSFColor.INDIGO.hexString;
			}

			// Token: 0x0400079B RID: 1947
			public static short index = 62;

			// Token: 0x0400079C RID: 1948
			public static short[] triplet = new short[]
			{
				51,
				51,
				153
			};

			// Token: 0x0400079D RID: 1949
			public static string hexString = "3333:3333:9999";
		}

		// Token: 0x020001D8 RID: 472
		public class GREY_80_PERCENT : HSSFColor
		{
			// Token: 0x06001198 RID: 4504 RVA: 0x0002EC07 File Offset: 0x0002CE07
			public override short GetIndex()
			{
				return HSSFColor.GREY_80_PERCENT.index;
			}

			// Token: 0x06001199 RID: 4505 RVA: 0x0002EC0E File Offset: 0x0002CE0E
			public override short[] GetTriplet()
			{
				return HSSFColor.GREY_80_PERCENT.triplet;
			}

			// Token: 0x0600119A RID: 4506 RVA: 0x0002EC15 File Offset: 0x0002CE15
			public override string GetHexString()
			{
				return HSSFColor.GREY_80_PERCENT.hexString;
			}

			// Token: 0x0400079E RID: 1950
			public static short index = 63;

			// Token: 0x0400079F RID: 1951
			public static short[] triplet = new short[]
			{
				51,
				51,
				51
			};

			// Token: 0x040007A0 RID: 1952
			public static string hexString = "3333:3333:3333";
		}

		// Token: 0x020001D9 RID: 473
		public class DARK_RED : HSSFColor
		{
			// Token: 0x0600119D RID: 4509 RVA: 0x0002EC57 File Offset: 0x0002CE57
			public override short GetIndex()
			{
				return HSSFColor.DARK_RED.index;
			}

			// Token: 0x0600119E RID: 4510 RVA: 0x0002EC5E File Offset: 0x0002CE5E
			public override short[] GetTriplet()
			{
				return HSSFColor.DARK_RED.triplet;
			}

			// Token: 0x0600119F RID: 4511 RVA: 0x0002EC65 File Offset: 0x0002CE65
			public override string GetHexString()
			{
				return HSSFColor.DARK_RED.hexString;
			}

			// Token: 0x060011A1 RID: 4513 RVA: 0x0002EC6C File Offset: 0x0002CE6C
			// Note: this type is marked as 'beforefieldinit'.
			static DARK_RED()
			{
				short[] array = new short[3];
				array[0] = 128;
				HSSFColor.DARK_RED.triplet = array;
				HSSFColor.DARK_RED.hexString = "8080:0:0";
			}

			// Token: 0x040007A1 RID: 1953
			public static short index = 16;

			// Token: 0x040007A2 RID: 1954
			public static short index2 = 37;

			// Token: 0x040007A3 RID: 1955
			public static short[] triplet;

			// Token: 0x040007A4 RID: 1956
			public static string hexString;
		}

		// Token: 0x020001DA RID: 474
		public class ORANGE : HSSFColor
		{
			// Token: 0x060011A2 RID: 4514 RVA: 0x0002ECAE File Offset: 0x0002CEAE
			public override short GetIndex()
			{
				return HSSFColor.ORANGE.index;
			}

			// Token: 0x060011A3 RID: 4515 RVA: 0x0002ECB5 File Offset: 0x0002CEB5
			public override short[] GetTriplet()
			{
				return HSSFColor.ORANGE.triplet;
			}

			// Token: 0x060011A4 RID: 4516 RVA: 0x0002ECBC File Offset: 0x0002CEBC
			public override string GetHexString()
			{
				return HSSFColor.ORANGE.hexString;
			}

			// Token: 0x060011A6 RID: 4518 RVA: 0x0002ECC4 File Offset: 0x0002CEC4
			// Note: this type is marked as 'beforefieldinit'.
			static ORANGE()
			{
				short[] array = new short[3];
				array[0] = 255;
				array[1] = 102;
				HSSFColor.ORANGE.triplet = array;
				HSSFColor.ORANGE.hexString = "FFFF:6666:0";
			}

			// Token: 0x040007A5 RID: 1957
			public static short index = 53;

			// Token: 0x040007A6 RID: 1958
			public static short[] triplet;

			// Token: 0x040007A7 RID: 1959
			public static string hexString;
		}

		// Token: 0x020001DB RID: 475
		public class DARK_YELLOW : HSSFColor
		{
			// Token: 0x060011A7 RID: 4519 RVA: 0x0002ED04 File Offset: 0x0002CF04
			public override short GetIndex()
			{
				return HSSFColor.DARK_YELLOW.index;
			}

			// Token: 0x060011A8 RID: 4520 RVA: 0x0002ED0B File Offset: 0x0002CF0B
			public override short[] GetTriplet()
			{
				return HSSFColor.DARK_YELLOW.triplet;
			}

			// Token: 0x060011A9 RID: 4521 RVA: 0x0002ED12 File Offset: 0x0002CF12
			public override string GetHexString()
			{
				return HSSFColor.DARK_YELLOW.hexString;
			}

			// Token: 0x060011AB RID: 4523 RVA: 0x0002ED1C File Offset: 0x0002CF1C
			// Note: this type is marked as 'beforefieldinit'.
			static DARK_YELLOW()
			{
				short[] array = new short[3];
				array[0] = 128;
				array[1] = 128;
				HSSFColor.DARK_YELLOW.triplet = array;
				HSSFColor.DARK_YELLOW.hexString = "8080:8080:0";
			}

			// Token: 0x040007A8 RID: 1960
			public static short index = 19;

			// Token: 0x040007A9 RID: 1961
			public static short[] triplet;

			// Token: 0x040007AA RID: 1962
			public static string hexString;
		}

		// Token: 0x020001DC RID: 476
		public class GREEN : HSSFColor
		{
			// Token: 0x060011AC RID: 4524 RVA: 0x0002ED5F File Offset: 0x0002CF5F
			public override short GetIndex()
			{
				return HSSFColor.GREEN.index;
			}

			// Token: 0x060011AD RID: 4525 RVA: 0x0002ED66 File Offset: 0x0002CF66
			public override short[] GetTriplet()
			{
				return HSSFColor.GREEN.triplet;
			}

			// Token: 0x060011AE RID: 4526 RVA: 0x0002ED6D File Offset: 0x0002CF6D
			public override string GetHexString()
			{
				return HSSFColor.GREEN.hexString;
			}

			// Token: 0x060011B0 RID: 4528 RVA: 0x0002ED74 File Offset: 0x0002CF74
			// Note: this type is marked as 'beforefieldinit'.
			static GREEN()
			{
				short[] array = new short[3];
				array[1] = 128;
				HSSFColor.GREEN.triplet = array;
				HSSFColor.GREEN.hexString = "0:8080:0";
			}

			// Token: 0x040007AB RID: 1963
			public static short index = 17;

			// Token: 0x040007AC RID: 1964
			public static short[] triplet;

			// Token: 0x040007AD RID: 1965
			public static string hexString;
		}

		// Token: 0x020001DD RID: 477
		public class TEAL : HSSFColor
		{
			// Token: 0x060011B1 RID: 4529 RVA: 0x0002EDAF File Offset: 0x0002CFAF
			public override short GetIndex()
			{
				return HSSFColor.TEAL.index;
			}

			// Token: 0x060011B2 RID: 4530 RVA: 0x0002EDB6 File Offset: 0x0002CFB6
			public override short[] GetTriplet()
			{
				return HSSFColor.TEAL.triplet;
			}

			// Token: 0x060011B3 RID: 4531 RVA: 0x0002EDBD File Offset: 0x0002CFBD
			public override string GetHexString()
			{
				return HSSFColor.TEAL.hexString;
			}

			// Token: 0x040007AE RID: 1966
			public static short index = 21;

			// Token: 0x040007AF RID: 1967
			public static short index2 = 38;

			// Token: 0x040007B0 RID: 1968
			public static short[] triplet = new short[]
			{
				0,
				128,
				128
			};

			// Token: 0x040007B1 RID: 1969
			public static string hexString = "0:8080:8080";
		}

		// Token: 0x020001DE RID: 478
		public class BLUE : HSSFColor
		{
			// Token: 0x060011B6 RID: 4534 RVA: 0x0002EE0E File Offset: 0x0002D00E
			public override short GetIndex()
			{
				return HSSFColor.BLUE.index;
			}

			// Token: 0x060011B7 RID: 4535 RVA: 0x0002EE15 File Offset: 0x0002D015
			public override short[] GetTriplet()
			{
				return HSSFColor.BLUE.triplet;
			}

			// Token: 0x060011B8 RID: 4536 RVA: 0x0002EE1C File Offset: 0x0002D01C
			public override string GetHexString()
			{
				return HSSFColor.BLUE.hexString;
			}

			// Token: 0x040007B2 RID: 1970
			public static short index = 12;

			// Token: 0x040007B3 RID: 1971
			public static short index2 = 39;

			// Token: 0x040007B4 RID: 1972
			public static short[] triplet = new short[]
			{
				0,
				0,
				255
			};

			// Token: 0x040007B5 RID: 1973
			public static string hexString = "0:0:FFFF";
		}

		// Token: 0x020001DF RID: 479
		public class BLUE_GREY : HSSFColor
		{
			// Token: 0x060011BB RID: 4539 RVA: 0x0002EE66 File Offset: 0x0002D066
			public override short GetIndex()
			{
				return HSSFColor.BLUE_GREY.index;
			}

			// Token: 0x060011BC RID: 4540 RVA: 0x0002EE6D File Offset: 0x0002D06D
			public override short[] GetTriplet()
			{
				return HSSFColor.BLUE_GREY.triplet;
			}

			// Token: 0x060011BD RID: 4541 RVA: 0x0002EE74 File Offset: 0x0002D074
			public override string GetHexString()
			{
				return HSSFColor.BLUE_GREY.hexString;
			}

			// Token: 0x040007B6 RID: 1974
			public static short index = 54;

			// Token: 0x040007B7 RID: 1975
			public static short[] triplet = new short[]
			{
				102,
				102,
				153
			};

			// Token: 0x040007B8 RID: 1976
			public static string hexString = "6666:6666:9999";
		}

		// Token: 0x020001E0 RID: 480
		public class GREY_50_PERCENT : HSSFColor
		{
			// Token: 0x060011C0 RID: 4544 RVA: 0x0002EEB7 File Offset: 0x0002D0B7
			public override short GetIndex()
			{
				return HSSFColor.GREY_50_PERCENT.index;
			}

			// Token: 0x060011C1 RID: 4545 RVA: 0x0002EEBE File Offset: 0x0002D0BE
			public override short[] GetTriplet()
			{
				return HSSFColor.GREY_50_PERCENT.triplet;
			}

			// Token: 0x060011C2 RID: 4546 RVA: 0x0002EEC5 File Offset: 0x0002D0C5
			public override string GetHexString()
			{
				return HSSFColor.GREY_50_PERCENT.hexString;
			}

			// Token: 0x040007B9 RID: 1977
			public static short index = 23;

			// Token: 0x040007BA RID: 1978
			public static short[] triplet = new short[]
			{
				128,
				128,
				128
			};

			// Token: 0x040007BB RID: 1979
			public static string hexString = "8080:8080:8080";
		}

		// Token: 0x020001E1 RID: 481
		public class RED : HSSFColor
		{
			// Token: 0x060011C5 RID: 4549 RVA: 0x0002EF07 File Offset: 0x0002D107
			public override short GetIndex()
			{
				return HSSFColor.RED.index;
			}

			// Token: 0x060011C6 RID: 4550 RVA: 0x0002EF0E File Offset: 0x0002D10E
			public override short[] GetTriplet()
			{
				return HSSFColor.RED.triplet;
			}

			// Token: 0x060011C7 RID: 4551 RVA: 0x0002EF15 File Offset: 0x0002D115
			public override string GetHexString()
			{
				return HSSFColor.RED.hexString;
			}

			// Token: 0x060011C9 RID: 4553 RVA: 0x0002EF1C File Offset: 0x0002D11C
			// Note: this type is marked as 'beforefieldinit'.
			static RED()
			{
				short[] array = new short[3];
				array[0] = 255;
				HSSFColor.RED.triplet = array;
				HSSFColor.RED.hexString = "FFFF:0:0";
			}

			// Token: 0x040007BC RID: 1980
			public static short index = 10;

			// Token: 0x040007BD RID: 1981
			public static short[] triplet;

			// Token: 0x040007BE RID: 1982
			public static string hexString;
		}

		// Token: 0x020001E2 RID: 482
		public class LIGHT_ORANGE : HSSFColor
		{
			// Token: 0x060011CA RID: 4554 RVA: 0x0002EF57 File Offset: 0x0002D157
			public override short GetIndex()
			{
				return HSSFColor.LIGHT_ORANGE.index;
			}

			// Token: 0x060011CB RID: 4555 RVA: 0x0002EF5E File Offset: 0x0002D15E
			public override short[] GetTriplet()
			{
				return HSSFColor.LIGHT_ORANGE.triplet;
			}

			// Token: 0x060011CC RID: 4556 RVA: 0x0002EF65 File Offset: 0x0002D165
			public override string GetHexString()
			{
				return HSSFColor.LIGHT_ORANGE.hexString;
			}

			// Token: 0x060011CE RID: 4558 RVA: 0x0002EF6C File Offset: 0x0002D16C
			// Note: this type is marked as 'beforefieldinit'.
			static LIGHT_ORANGE()
			{
				short[] array = new short[3];
				array[0] = 255;
				array[1] = 153;
				HSSFColor.LIGHT_ORANGE.triplet = array;
				HSSFColor.LIGHT_ORANGE.hexString = "FFFF:9999:0";
			}

			// Token: 0x040007BF RID: 1983
			public static short index = 52;

			// Token: 0x040007C0 RID: 1984
			public static short[] triplet;

			// Token: 0x040007C1 RID: 1985
			public static string hexString;
		}

		// Token: 0x020001E3 RID: 483
		public class LIME : HSSFColor
		{
			// Token: 0x060011CF RID: 4559 RVA: 0x0002EFAF File Offset: 0x0002D1AF
			public override short GetIndex()
			{
				return HSSFColor.LIME.index;
			}

			// Token: 0x060011D0 RID: 4560 RVA: 0x0002EFB6 File Offset: 0x0002D1B6
			public override short[] GetTriplet()
			{
				return HSSFColor.LIME.triplet;
			}

			// Token: 0x060011D1 RID: 4561 RVA: 0x0002EFBD File Offset: 0x0002D1BD
			public override string GetHexString()
			{
				return HSSFColor.LIME.hexString;
			}

			// Token: 0x060011D3 RID: 4563 RVA: 0x0002EFC4 File Offset: 0x0002D1C4
			// Note: this type is marked as 'beforefieldinit'.
			static LIME()
			{
				short[] array = new short[3];
				array[0] = 153;
				array[1] = 204;
				HSSFColor.LIME.triplet = array;
				HSSFColor.LIME.hexString = "9999:CCCC:0";
			}

			// Token: 0x040007C2 RID: 1986
			public static short index = 50;

			// Token: 0x040007C3 RID: 1987
			public static short[] triplet;

			// Token: 0x040007C4 RID: 1988
			public static string hexString;
		}

		// Token: 0x020001E4 RID: 484
		public class SEA_GREEN : HSSFColor
		{
			// Token: 0x060011D4 RID: 4564 RVA: 0x0002F007 File Offset: 0x0002D207
			public override short GetIndex()
			{
				return HSSFColor.SEA_GREEN.index;
			}

			// Token: 0x060011D5 RID: 4565 RVA: 0x0002F00E File Offset: 0x0002D20E
			public override short[] GetTriplet()
			{
				return HSSFColor.SEA_GREEN.triplet;
			}

			// Token: 0x060011D6 RID: 4566 RVA: 0x0002F015 File Offset: 0x0002D215
			public override string GetHexString()
			{
				return HSSFColor.SEA_GREEN.hexString;
			}

			// Token: 0x040007C5 RID: 1989
			public static short index = 57;

			// Token: 0x040007C6 RID: 1990
			public static short[] triplet = new short[]
			{
				51,
				153,
				102
			};

			// Token: 0x040007C7 RID: 1991
			public static string hexString = "3333:9999:6666";
		}

		// Token: 0x020001E5 RID: 485
		public class AQUA : HSSFColor
		{
			// Token: 0x060011D9 RID: 4569 RVA: 0x0002F057 File Offset: 0x0002D257
			public override short GetIndex()
			{
				return HSSFColor.AQUA.index;
			}

			// Token: 0x060011DA RID: 4570 RVA: 0x0002F05E File Offset: 0x0002D25E
			public override short[] GetTriplet()
			{
				return HSSFColor.AQUA.triplet;
			}

			// Token: 0x060011DB RID: 4571 RVA: 0x0002F065 File Offset: 0x0002D265
			public override string GetHexString()
			{
				return HSSFColor.AQUA.hexString;
			}

			// Token: 0x040007C8 RID: 1992
			public static short index = 49;

			// Token: 0x040007C9 RID: 1993
			public static short[] triplet = new short[]
			{
				51,
				204,
				204
			};

			// Token: 0x040007CA RID: 1994
			public static string hexString = "3333:CCCC:CCCC";
		}

		// Token: 0x020001E6 RID: 486
		public class LIGHT_BLUE : HSSFColor
		{
			// Token: 0x060011DE RID: 4574 RVA: 0x0002F0A7 File Offset: 0x0002D2A7
			public override short GetIndex()
			{
				return HSSFColor.LIGHT_BLUE.index;
			}

			// Token: 0x060011DF RID: 4575 RVA: 0x0002F0AE File Offset: 0x0002D2AE
			public override short[] GetTriplet()
			{
				return HSSFColor.LIGHT_BLUE.triplet;
			}

			// Token: 0x060011E0 RID: 4576 RVA: 0x0002F0B5 File Offset: 0x0002D2B5
			public override string GetHexString()
			{
				return HSSFColor.LIGHT_BLUE.hexString;
			}

			// Token: 0x040007CB RID: 1995
			public static short index = 48;

			// Token: 0x040007CC RID: 1996
			public static short[] triplet = new short[]
			{
				51,
				102,
				255
			};

			// Token: 0x040007CD RID: 1997
			public static string hexString = "3333:6666:FFFF";
		}

		// Token: 0x020001E7 RID: 487
		public class VIOLET : HSSFColor
		{
			// Token: 0x060011E3 RID: 4579 RVA: 0x0002F0F7 File Offset: 0x0002D2F7
			public override short GetIndex()
			{
				return HSSFColor.VIOLET.index;
			}

			// Token: 0x060011E4 RID: 4580 RVA: 0x0002F0FE File Offset: 0x0002D2FE
			public override short[] GetTriplet()
			{
				return HSSFColor.VIOLET.triplet;
			}

			// Token: 0x060011E5 RID: 4581 RVA: 0x0002F105 File Offset: 0x0002D305
			public override string GetHexString()
			{
				return HSSFColor.VIOLET.hexString;
			}

			// Token: 0x040007CE RID: 1998
			public static short index = 20;

			// Token: 0x040007CF RID: 1999
			public static short index2 = 36;

			// Token: 0x040007D0 RID: 2000
			public static short[] triplet = new short[]
			{
				128,
				0,
				128
			};

			// Token: 0x040007D1 RID: 2001
			public static string hexString = "8080:0:8080";
		}

		// Token: 0x020001E8 RID: 488
		public class GREY_40_PERCENT : HSSFColor
		{
			// Token: 0x060011E8 RID: 4584 RVA: 0x0002F156 File Offset: 0x0002D356
			public override short GetIndex()
			{
				return HSSFColor.GREY_40_PERCENT.index;
			}

			// Token: 0x060011E9 RID: 4585 RVA: 0x0002F15D File Offset: 0x0002D35D
			public override short[] GetTriplet()
			{
				return HSSFColor.GREY_40_PERCENT.triplet;
			}

			// Token: 0x060011EA RID: 4586 RVA: 0x0002F164 File Offset: 0x0002D364
			public override string GetHexString()
			{
				return HSSFColor.GREY_40_PERCENT.hexString;
			}

			// Token: 0x040007D2 RID: 2002
			public static short index = 55;

			// Token: 0x040007D3 RID: 2003
			public static short[] triplet = new short[]
			{
				150,
				150,
				150
			};

			// Token: 0x040007D4 RID: 2004
			public static string hexString = "9696:9696:9696";
		}

		// Token: 0x020001E9 RID: 489
		public class PINK : HSSFColor
		{
			// Token: 0x060011ED RID: 4589 RVA: 0x0002F1A7 File Offset: 0x0002D3A7
			public override short GetIndex()
			{
				return HSSFColor.PINK.index;
			}

			// Token: 0x060011EE RID: 4590 RVA: 0x0002F1AE File Offset: 0x0002D3AE
			public override short[] GetTriplet()
			{
				return HSSFColor.PINK.triplet;
			}

			// Token: 0x060011EF RID: 4591 RVA: 0x0002F1B5 File Offset: 0x0002D3B5
			public override string GetHexString()
			{
				return HSSFColor.PINK.hexString;
			}

			// Token: 0x040007D5 RID: 2005
			public static short index = 14;

			// Token: 0x040007D6 RID: 2006
			public static short index2 = 33;

			// Token: 0x040007D7 RID: 2007
			public static short[] triplet = new short[]
			{
				255,
				0,
				255
			};

			// Token: 0x040007D8 RID: 2008
			public static string hexString = "FFFF:0:FFFF";
		}

		// Token: 0x020001EA RID: 490
		public class GOLD : HSSFColor
		{
			// Token: 0x060011F2 RID: 4594 RVA: 0x0002F206 File Offset: 0x0002D406
			public override short GetIndex()
			{
				return HSSFColor.GOLD.index;
			}

			// Token: 0x060011F3 RID: 4595 RVA: 0x0002F20D File Offset: 0x0002D40D
			public override short[] GetTriplet()
			{
				return HSSFColor.GOLD.triplet;
			}

			// Token: 0x060011F4 RID: 4596 RVA: 0x0002F214 File Offset: 0x0002D414
			public override string GetHexString()
			{
				return HSSFColor.GOLD.hexString;
			}

			// Token: 0x060011F6 RID: 4598 RVA: 0x0002F21C File Offset: 0x0002D41C
			// Note: this type is marked as 'beforefieldinit'.
			static GOLD()
			{
				short[] array = new short[3];
				array[0] = 255;
				array[1] = 204;
				HSSFColor.GOLD.triplet = array;
				HSSFColor.GOLD.hexString = "FFFF:CCCC:0";
			}

			// Token: 0x040007D9 RID: 2009
			public static short index = 51;

			// Token: 0x040007DA RID: 2010
			public static short[] triplet;

			// Token: 0x040007DB RID: 2011
			public static string hexString;
		}

		// Token: 0x020001EB RID: 491
		public class YELLOW : HSSFColor
		{
			// Token: 0x060011F7 RID: 4599 RVA: 0x0002F25F File Offset: 0x0002D45F
			public override short GetIndex()
			{
				return HSSFColor.YELLOW.index;
			}

			// Token: 0x060011F8 RID: 4600 RVA: 0x0002F266 File Offset: 0x0002D466
			public override short[] GetTriplet()
			{
				return HSSFColor.YELLOW.triplet;
			}

			// Token: 0x060011F9 RID: 4601 RVA: 0x0002F26D File Offset: 0x0002D46D
			public override string GetHexString()
			{
				return HSSFColor.YELLOW.hexString;
			}

			// Token: 0x060011FB RID: 4603 RVA: 0x0002F274 File Offset: 0x0002D474
			// Note: this type is marked as 'beforefieldinit'.
			static YELLOW()
			{
				short[] array = new short[3];
				array[0] = 255;
				array[1] = 255;
				HSSFColor.YELLOW.triplet = array;
				HSSFColor.YELLOW.hexString = "FFFF:FFFF:0";
			}

			// Token: 0x040007DC RID: 2012
			public static short index = 13;

			// Token: 0x040007DD RID: 2013
			public static short index2 = 34;

			// Token: 0x040007DE RID: 2014
			public static short[] triplet;

			// Token: 0x040007DF RID: 2015
			public static string hexString;
		}

		// Token: 0x020001EC RID: 492
		public class BRIGHT_GREEN : HSSFColor
		{
			// Token: 0x060011FC RID: 4604 RVA: 0x0002F2BE File Offset: 0x0002D4BE
			public override string GetHexString()
			{
				return HSSFColor.BRIGHT_GREEN.hexString;
			}

			// Token: 0x060011FD RID: 4605 RVA: 0x0002F2C5 File Offset: 0x0002D4C5
			public override short GetIndex()
			{
				return HSSFColor.BRIGHT_GREEN.index;
			}

			// Token: 0x060011FE RID: 4606 RVA: 0x0002F2CC File Offset: 0x0002D4CC
			public override short[] GetTriplet()
			{
				return HSSFColor.BRIGHT_GREEN.triplet;
			}

			// Token: 0x06001200 RID: 4608 RVA: 0x0002F2D4 File Offset: 0x0002D4D4
			// Note: this type is marked as 'beforefieldinit'.
			static BRIGHT_GREEN()
			{
				short[] array = new short[3];
				array[1] = 255;
				HSSFColor.BRIGHT_GREEN.triplet = array;
				HSSFColor.BRIGHT_GREEN.hexString = "0:FFFF:0";
			}

			// Token: 0x040007E0 RID: 2016
			public static short index = 11;

			// Token: 0x040007E1 RID: 2017
			public static short index2 = 35;

			// Token: 0x040007E2 RID: 2018
			public static short[] triplet;

			// Token: 0x040007E3 RID: 2019
			public static string hexString;
		}

		// Token: 0x020001ED RID: 493
		public class TURQUOISE : HSSFColor
		{
			// Token: 0x06001201 RID: 4609 RVA: 0x0002F316 File Offset: 0x0002D516
			public override short GetIndex()
			{
				return HSSFColor.TURQUOISE.index;
			}

			// Token: 0x06001202 RID: 4610 RVA: 0x0002F31D File Offset: 0x0002D51D
			public override short[] GetTriplet()
			{
				return HSSFColor.TURQUOISE.triplet;
			}

			// Token: 0x06001203 RID: 4611 RVA: 0x0002F324 File Offset: 0x0002D524
			public override string GetHexString()
			{
				return HSSFColor.TURQUOISE.hexString;
			}

			// Token: 0x040007E4 RID: 2020
			public static short index = 15;

			// Token: 0x040007E5 RID: 2021
			public static short index2 = 35;

			// Token: 0x040007E6 RID: 2022
			public static short[] triplet = new short[]
			{
				0,
				255,
				255
			};

			// Token: 0x040007E7 RID: 2023
			public static string hexString = "0:FFFF:FFFF";
		}

		// Token: 0x020001EE RID: 494
		public class SKY_BLUE : HSSFColor
		{
			// Token: 0x06001206 RID: 4614 RVA: 0x0002F376 File Offset: 0x0002D576
			public override short GetIndex()
			{
				return HSSFColor.SKY_BLUE.index;
			}

			// Token: 0x06001207 RID: 4615 RVA: 0x0002F37D File Offset: 0x0002D57D
			public override short[] GetTriplet()
			{
				return HSSFColor.SKY_BLUE.triplet;
			}

			// Token: 0x06001208 RID: 4616 RVA: 0x0002F384 File Offset: 0x0002D584
			public override string GetHexString()
			{
				return HSSFColor.SKY_BLUE.hexString;
			}

			// Token: 0x040007E8 RID: 2024
			public static short index = 40;

			// Token: 0x040007E9 RID: 2025
			public static short[] triplet = new short[]
			{
				0,
				204,
				255
			};

			// Token: 0x040007EA RID: 2026
			public static string hexString = "0:CCCC:FFFF";
		}

		// Token: 0x020001EF RID: 495
		public class PLUM : HSSFColor
		{
			// Token: 0x0600120B RID: 4619 RVA: 0x0002F3CF File Offset: 0x0002D5CF
			public override short GetIndex()
			{
				return HSSFColor.PLUM.index;
			}

			// Token: 0x0600120C RID: 4620 RVA: 0x0002F3D6 File Offset: 0x0002D5D6
			public override short[] GetTriplet()
			{
				return HSSFColor.PLUM.triplet;
			}

			// Token: 0x0600120D RID: 4621 RVA: 0x0002F3DD File Offset: 0x0002D5DD
			public override string GetHexString()
			{
				return HSSFColor.PLUM.hexString;
			}

			// Token: 0x040007EB RID: 2027
			public static short index = 61;

			// Token: 0x040007EC RID: 2028
			public static short index2 = 25;

			// Token: 0x040007ED RID: 2029
			public static short[] triplet = new short[]
			{
				153,
				51,
				102
			};

			// Token: 0x040007EE RID: 2030
			public static string hexString = "9999:3333:6666";
		}

		// Token: 0x020001F0 RID: 496
		public class GREY_25_PERCENT : HSSFColor
		{
			// Token: 0x06001210 RID: 4624 RVA: 0x0002F426 File Offset: 0x0002D626
			public override short GetIndex()
			{
				return HSSFColor.GREY_25_PERCENT.index;
			}

			// Token: 0x06001211 RID: 4625 RVA: 0x0002F42D File Offset: 0x0002D62D
			public override short[] GetTriplet()
			{
				return HSSFColor.GREY_25_PERCENT.triplet;
			}

			// Token: 0x06001212 RID: 4626 RVA: 0x0002F434 File Offset: 0x0002D634
			public override string GetHexString()
			{
				return HSSFColor.GREY_25_PERCENT.hexString;
			}

			// Token: 0x040007EF RID: 2031
			public static short index = 22;

			// Token: 0x040007F0 RID: 2032
			public static short[] triplet = new short[]
			{
				192,
				192,
				192
			};

			// Token: 0x040007F1 RID: 2033
			public static string hexString = "C0C0:C0C0:C0C0";
		}

		// Token: 0x020001F1 RID: 497
		public class ROSE : HSSFColor
		{
			// Token: 0x06001215 RID: 4629 RVA: 0x0002F477 File Offset: 0x0002D677
			public override short GetIndex()
			{
				return HSSFColor.ROSE.index;
			}

			// Token: 0x06001216 RID: 4630 RVA: 0x0002F47E File Offset: 0x0002D67E
			public override short[] GetTriplet()
			{
				return HSSFColor.ROSE.triplet;
			}

			// Token: 0x06001217 RID: 4631 RVA: 0x0002F485 File Offset: 0x0002D685
			public override string GetHexString()
			{
				return HSSFColor.ROSE.hexString;
			}

			// Token: 0x040007F2 RID: 2034
			public static short index = 45;

			// Token: 0x040007F3 RID: 2035
			public static short[] triplet = new short[]
			{
				255,
				153,
				204
			};

			// Token: 0x040007F4 RID: 2036
			public static string hexString = "FFFF:9999:CCCC";
		}

		// Token: 0x020001F2 RID: 498
		public class TAN : HSSFColor
		{
			// Token: 0x0600121A RID: 4634 RVA: 0x0002F4C7 File Offset: 0x0002D6C7
			public override short GetIndex()
			{
				return HSSFColor.TAN.index;
			}

			// Token: 0x0600121B RID: 4635 RVA: 0x0002F4CE File Offset: 0x0002D6CE
			public override short[] GetTriplet()
			{
				return HSSFColor.TAN.triplet;
			}

			// Token: 0x0600121C RID: 4636 RVA: 0x0002F4D5 File Offset: 0x0002D6D5
			public override string GetHexString()
			{
				return HSSFColor.TAN.hexString;
			}

			// Token: 0x040007F5 RID: 2037
			public static short index = 47;

			// Token: 0x040007F6 RID: 2038
			public static short[] triplet = new short[]
			{
				255,
				204,
				153
			};

			// Token: 0x040007F7 RID: 2039
			public static string hexString = "FFFF:CCCC:9999";
		}

		// Token: 0x020001F3 RID: 499
		public class LIGHT_YELLOW : HSSFColor
		{
			// Token: 0x0600121F RID: 4639 RVA: 0x0002F517 File Offset: 0x0002D717
			public override short GetIndex()
			{
				return HSSFColor.LIGHT_YELLOW.index;
			}

			// Token: 0x06001220 RID: 4640 RVA: 0x0002F51E File Offset: 0x0002D71E
			public override short[] GetTriplet()
			{
				return HSSFColor.LIGHT_YELLOW.triplet;
			}

			// Token: 0x06001221 RID: 4641 RVA: 0x0002F525 File Offset: 0x0002D725
			public override string GetHexString()
			{
				return HSSFColor.LIGHT_YELLOW.hexString;
			}

			// Token: 0x040007F8 RID: 2040
			public static short index = 43;

			// Token: 0x040007F9 RID: 2041
			public static short[] triplet = new short[]
			{
				255,
				255,
				153
			};

			// Token: 0x040007FA RID: 2042
			public static string hexString = "FFFF:FFFF:9999";
		}

		// Token: 0x020001F4 RID: 500
		public class LIGHT_GREEN : HSSFColor
		{
			// Token: 0x06001224 RID: 4644 RVA: 0x0002F567 File Offset: 0x0002D767
			public override short GetIndex()
			{
				return HSSFColor.LIGHT_GREEN.index;
			}

			// Token: 0x06001225 RID: 4645 RVA: 0x0002F56E File Offset: 0x0002D76E
			public override short[] GetTriplet()
			{
				return HSSFColor.LIGHT_GREEN.triplet;
			}

			// Token: 0x06001226 RID: 4646 RVA: 0x0002F575 File Offset: 0x0002D775
			public override string GetHexString()
			{
				return HSSFColor.LIGHT_GREEN.hexString;
			}

			// Token: 0x040007FB RID: 2043
			public static short index = 42;

			// Token: 0x040007FC RID: 2044
			public static short[] triplet = new short[]
			{
				204,
				255,
				204
			};

			// Token: 0x040007FD RID: 2045
			public static string hexString = "CCCC:FFFF:CCCC";
		}

		// Token: 0x020001F5 RID: 501
		public class LIGHT_TURQUOISE : HSSFColor
		{
			// Token: 0x06001229 RID: 4649 RVA: 0x0002F5B7 File Offset: 0x0002D7B7
			public override short GetIndex()
			{
				return HSSFColor.LIGHT_TURQUOISE.index;
			}

			// Token: 0x0600122A RID: 4650 RVA: 0x0002F5BE File Offset: 0x0002D7BE
			public override short[] GetTriplet()
			{
				return HSSFColor.LIGHT_TURQUOISE.triplet;
			}

			// Token: 0x0600122B RID: 4651 RVA: 0x0002F5C5 File Offset: 0x0002D7C5
			public override string GetHexString()
			{
				return HSSFColor.LIGHT_TURQUOISE.hexString;
			}

			// Token: 0x040007FE RID: 2046
			public static short index = 41;

			// Token: 0x040007FF RID: 2047
			public static short index2 = 27;

			// Token: 0x04000800 RID: 2048
			public static short[] triplet = new short[]
			{
				204,
				255,
				255
			};

			// Token: 0x04000801 RID: 2049
			public static string hexString = "CCCC:FFFF:FFFF";
		}

		// Token: 0x020001F6 RID: 502
		public class PALE_BLUE : HSSFColor
		{
			// Token: 0x0600122E RID: 4654 RVA: 0x0002F60E File Offset: 0x0002D80E
			public override short GetIndex()
			{
				return HSSFColor.PALE_BLUE.index;
			}

			// Token: 0x0600122F RID: 4655 RVA: 0x0002F615 File Offset: 0x0002D815
			public override short[] GetTriplet()
			{
				return HSSFColor.PALE_BLUE.triplet;
			}

			// Token: 0x06001230 RID: 4656 RVA: 0x0002F61C File Offset: 0x0002D81C
			public override string GetHexString()
			{
				return HSSFColor.PALE_BLUE.hexString;
			}

			// Token: 0x04000802 RID: 2050
			public static short index = 44;

			// Token: 0x04000803 RID: 2051
			public static short[] triplet = new short[]
			{
				153,
				204,
				255
			};

			// Token: 0x04000804 RID: 2052
			public static string hexString = "9999:CCCC:FFFF";
		}

		// Token: 0x020001F7 RID: 503
		public class LAVENDER : HSSFColor
		{
			// Token: 0x06001233 RID: 4659 RVA: 0x0002F65F File Offset: 0x0002D85F
			public override short GetIndex()
			{
				return HSSFColor.LAVENDER.index;
			}

			// Token: 0x06001234 RID: 4660 RVA: 0x0002F666 File Offset: 0x0002D866
			public override short[] GetTriplet()
			{
				return HSSFColor.LAVENDER.triplet;
			}

			// Token: 0x06001235 RID: 4661 RVA: 0x0002F66D File Offset: 0x0002D86D
			public override string GetHexString()
			{
				return HSSFColor.LAVENDER.hexString;
			}

			// Token: 0x04000805 RID: 2053
			public static short index = 46;

			// Token: 0x04000806 RID: 2054
			public static short[] triplet = new short[]
			{
				204,
				153,
				255
			};

			// Token: 0x04000807 RID: 2055
			public static string hexString = "CCCC:9999:FFFF";
		}

		// Token: 0x020001F8 RID: 504
		public class WHITE : HSSFColor
		{
			// Token: 0x06001238 RID: 4664 RVA: 0x0002F6AF File Offset: 0x0002D8AF
			public override short GetIndex()
			{
				return HSSFColor.WHITE.index;
			}

			// Token: 0x06001239 RID: 4665 RVA: 0x0002F6B6 File Offset: 0x0002D8B6
			public override short[] GetTriplet()
			{
				return HSSFColor.WHITE.triplet;
			}

			// Token: 0x0600123A RID: 4666 RVA: 0x0002F6BD File Offset: 0x0002D8BD
			public override string GetHexString()
			{
				return HSSFColor.WHITE.hexString;
			}

			// Token: 0x04000808 RID: 2056
			public static short index = 9;

			// Token: 0x04000809 RID: 2057
			public static short[] triplet = new short[]
			{
				255,
				255,
				255
			};

			// Token: 0x0400080A RID: 2058
			public static string hexString = "FFFF:FFFF:FFFF";
		}

		// Token: 0x020001F9 RID: 505
		public class CORNFLOWER_BLUE : HSSFColor
		{
			// Token: 0x0600123D RID: 4669 RVA: 0x0002F6FF File Offset: 0x0002D8FF
			public override short GetIndex()
			{
				return HSSFColor.CORNFLOWER_BLUE.index;
			}

			// Token: 0x0600123E RID: 4670 RVA: 0x0002F706 File Offset: 0x0002D906
			public override short[] GetTriplet()
			{
				return HSSFColor.CORNFLOWER_BLUE.triplet;
			}

			// Token: 0x0600123F RID: 4671 RVA: 0x0002F70D File Offset: 0x0002D90D
			public override string GetHexString()
			{
				return HSSFColor.CORNFLOWER_BLUE.hexString;
			}

			// Token: 0x0400080B RID: 2059
			public static short index = 24;

			// Token: 0x0400080C RID: 2060
			public static short[] triplet = new short[]
			{
				153,
				153,
				255
			};

			// Token: 0x0400080D RID: 2061
			public static string hexString = "9999:9999:FFFF";
		}

		// Token: 0x020001FA RID: 506
		public class LEMON_CHIFFON : HSSFColor
		{
			// Token: 0x06001242 RID: 4674 RVA: 0x0002F74F File Offset: 0x0002D94F
			public override short GetIndex()
			{
				return HSSFColor.LEMON_CHIFFON.index;
			}

			// Token: 0x06001243 RID: 4675 RVA: 0x0002F756 File Offset: 0x0002D956
			public override short[] GetTriplet()
			{
				return HSSFColor.LEMON_CHIFFON.triplet;
			}

			// Token: 0x06001244 RID: 4676 RVA: 0x0002F75D File Offset: 0x0002D95D
			public override string GetHexString()
			{
				return HSSFColor.LEMON_CHIFFON.hexString;
			}

			// Token: 0x0400080E RID: 2062
			public static short index = 26;

			// Token: 0x0400080F RID: 2063
			public static short[] triplet = new short[]
			{
				255,
				255,
				204
			};

			// Token: 0x04000810 RID: 2064
			public static string hexString = "FFFF:FFFF:CCCC";
		}

		// Token: 0x020001FB RID: 507
		public class MAROON : HSSFColor
		{
			// Token: 0x06001247 RID: 4679 RVA: 0x0002F79F File Offset: 0x0002D99F
			public override short GetIndex()
			{
				return HSSFColor.MAROON.index;
			}

			// Token: 0x06001248 RID: 4680 RVA: 0x0002F7A6 File Offset: 0x0002D9A6
			public override short[] GetTriplet()
			{
				return HSSFColor.MAROON.triplet;
			}

			// Token: 0x06001249 RID: 4681 RVA: 0x0002F7AD File Offset: 0x0002D9AD
			public override string GetHexString()
			{
				return HSSFColor.MAROON.hexString;
			}

			// Token: 0x0600124B RID: 4683 RVA: 0x0002F7B4 File Offset: 0x0002D9B4
			// Note: this type is marked as 'beforefieldinit'.
			static MAROON()
			{
				short[] array = new short[3];
				array[0] = 127;
				HSSFColor.MAROON.triplet = array;
				HSSFColor.MAROON.hexString = "8000:0:0";
			}

			// Token: 0x04000811 RID: 2065
			public static short index = 25;

			// Token: 0x04000812 RID: 2066
			public static short[] triplet;

			// Token: 0x04000813 RID: 2067
			public static string hexString;
		}

		// Token: 0x020001FC RID: 508
		public class ORCHID : HSSFColor
		{
			// Token: 0x0600124C RID: 4684 RVA: 0x0002F7EC File Offset: 0x0002D9EC
			public override short GetIndex()
			{
				return HSSFColor.ORCHID.index;
			}

			// Token: 0x0600124D RID: 4685 RVA: 0x0002F7F3 File Offset: 0x0002D9F3
			public override short[] GetTriplet()
			{
				return HSSFColor.ORCHID.triplet;
			}

			// Token: 0x0600124E RID: 4686 RVA: 0x0002F7FA File Offset: 0x0002D9FA
			public override string GetHexString()
			{
				return HSSFColor.ORCHID.hexString;
			}

			// Token: 0x04000814 RID: 2068
			public static short index = 28;

			// Token: 0x04000815 RID: 2069
			public static short[] triplet = new short[]
			{
				102,
				0,
				102
			};

			// Token: 0x04000816 RID: 2070
			public static string hexString = "6666:0:6666";
		}

		// Token: 0x020001FD RID: 509
		public class CORAL : HSSFColor
		{
			// Token: 0x06001251 RID: 4689 RVA: 0x0002F841 File Offset: 0x0002DA41
			public override short GetIndex()
			{
				return HSSFColor.CORAL.index;
			}

			// Token: 0x06001252 RID: 4690 RVA: 0x0002F848 File Offset: 0x0002DA48
			public override short[] GetTriplet()
			{
				return HSSFColor.CORAL.triplet;
			}

			// Token: 0x06001253 RID: 4691 RVA: 0x0002F84F File Offset: 0x0002DA4F
			public override string GetHexString()
			{
				return HSSFColor.CORAL.hexString;
			}

			// Token: 0x04000817 RID: 2071
			public static short index = 29;

			// Token: 0x04000818 RID: 2072
			public static short[] triplet = new short[]
			{
				255,
				128,
				128
			};

			// Token: 0x04000819 RID: 2073
			public static string hexString = "FFFF:8080:8080";
		}

		// Token: 0x020001FE RID: 510
		public class ROYAL_BLUE : HSSFColor
		{
			// Token: 0x06001256 RID: 4694 RVA: 0x0002F88F File Offset: 0x0002DA8F
			public override short GetIndex()
			{
				return HSSFColor.ROYAL_BLUE.index;
			}

			// Token: 0x06001257 RID: 4695 RVA: 0x0002F896 File Offset: 0x0002DA96
			public override short[] GetTriplet()
			{
				return HSSFColor.ROYAL_BLUE.triplet;
			}

			// Token: 0x06001258 RID: 4696 RVA: 0x0002F89D File Offset: 0x0002DA9D
			public override string GetHexString()
			{
				return HSSFColor.ROYAL_BLUE.hexString;
			}

			// Token: 0x0400081A RID: 2074
			public static short index = 30;

			// Token: 0x0400081B RID: 2075
			public static short[] triplet = new short[]
			{
				0,
				102,
				204
			};

			// Token: 0x0400081C RID: 2076
			public static string hexString = "0:6666:CCCC";
		}

		// Token: 0x020001FF RID: 511
		public class LIGHT_CORNFLOWER_BLUE : HSSFColor
		{
			// Token: 0x0600125B RID: 4699 RVA: 0x0002F8E4 File Offset: 0x0002DAE4
			public override short GetIndex()
			{
				return HSSFColor.LIGHT_CORNFLOWER_BLUE.index;
			}

			// Token: 0x0600125C RID: 4700 RVA: 0x0002F8EB File Offset: 0x0002DAEB
			public override short[] GetTriplet()
			{
				return HSSFColor.LIGHT_CORNFLOWER_BLUE.triplet;
			}

			// Token: 0x0600125D RID: 4701 RVA: 0x0002F8F2 File Offset: 0x0002DAF2
			public override string GetHexString()
			{
				return HSSFColor.LIGHT_CORNFLOWER_BLUE.hexString;
			}

			// Token: 0x0400081D RID: 2077
			public static short index = 31;

			// Token: 0x0400081E RID: 2078
			public static short[] triplet = new short[]
			{
				204,
				204,
				255
			};

			// Token: 0x0400081F RID: 2079
			public static string hexString = "CCCC:CCCC:FFFF";
		}

		// Token: 0x02000200 RID: 512
		public class AUTOMATIC : HSSFColor
		{
			// Token: 0x06001260 RID: 4704 RVA: 0x0002F937 File Offset: 0x0002DB37
			public override short[] GetTriplet()
			{
				return HSSFColor.BLACK.triplet;
			}

			// Token: 0x06001261 RID: 4705 RVA: 0x0002F93E File Offset: 0x0002DB3E
			public override string GetHexString()
			{
				return HSSFColor.BLACK.hexString;
			}

			// Token: 0x06001262 RID: 4706 RVA: 0x0002F945 File Offset: 0x0002DB45
			public static HSSFColor GetInstance()
			{
				return HSSFColor.AUTOMATIC.instance;
			}

			// Token: 0x04000820 RID: 2080
			private static HSSFColor instance = new HSSFColor.AUTOMATIC();

			// Token: 0x04000821 RID: 2081
			public static short index = 64;
		}
	}
}
