using System;
using System.Collections.Generic;
using System.Globalization;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000517 RID: 1303
	public class BuiltinFormats
	{
		// Token: 0x06002CD9 RID: 11481 RVA: 0x0008FA34 File Offset: 0x0008DC34
		static BuiltinFormats()
		{
			List<string> list = new List<string>();
			BuiltinFormats.PutFormat(list, 0, "General");
			BuiltinFormats.PutFormat(list, 1, "0");
			BuiltinFormats.PutFormat(list, 2, "0.00");
			BuiltinFormats.PutFormat(list, 3, "#,##0");
			BuiltinFormats.PutFormat(list, 4, "#,##0.00");
			BuiltinFormats.PutFormat(list, 5, "\"$\"#,##0_);(\"$\"#,##0)");
			BuiltinFormats.PutFormat(list, 6, "\"$\"#,##0_);[Red](\"$\"#,##0)");
			BuiltinFormats.PutFormat(list, 7, "\"$\"#,##0.00_);(\"$\"#,##0.00)");
			BuiltinFormats.PutFormat(list, 8, "\"$\"#,##0.00_);[Red](\"$\"#,##0.00)");
			BuiltinFormats.PutFormat(list, 9, "0%");
			BuiltinFormats.PutFormat(list, 10, "0.00%");
			BuiltinFormats.PutFormat(list, 11, "0.00E+00");
			BuiltinFormats.PutFormat(list, 12, "# ?/?");
			BuiltinFormats.PutFormat(list, 13, "# ??/??");
			BuiltinFormats.PutFormat(list, 14, "m/d/yy");
			BuiltinFormats.PutFormat(list, 15, "d-mmm-yy");
			BuiltinFormats.PutFormat(list, 16, "d-mmm");
			BuiltinFormats.PutFormat(list, 17, "mmm-yy");
			BuiltinFormats.PutFormat(list, 18, "h:mm AM/PM");
			BuiltinFormats.PutFormat(list, 19, "h:mm:ss AM/PM");
			BuiltinFormats.PutFormat(list, 20, "h:mm");
			BuiltinFormats.PutFormat(list, 21, "h:mm:ss");
			BuiltinFormats.PutFormat(list, 22, "m/d/yy h:mm");
			for (int i = 23; i <= 36; i++)
			{
				BuiltinFormats.PutFormat(list, i, "reserved-0x" + i.ToString("X", CultureInfo.CurrentCulture));
			}
			BuiltinFormats.PutFormat(list, 37, "#,##0_);(#,##0)");
			BuiltinFormats.PutFormat(list, 38, "#,##0_);[Red](#,##0)");
			BuiltinFormats.PutFormat(list, 39, "#,##0.00_);(#,##0.00)");
			BuiltinFormats.PutFormat(list, 40, "#,##0.00_);[Red](#,##0.00)");
			BuiltinFormats.PutFormat(list, 41, "_(\"$\"* #,##0_);_(\"$\"* (#,##0);_(\"$\"* \"-\"_);_(@_)");
			BuiltinFormats.PutFormat(list, 42, "_(* #,##0_);_(* (#,##0);_(* \"-\"_);_(@_)");
			BuiltinFormats.PutFormat(list, 43, "_(* #,##0.00_);_(* (#,##0.00);_(* \"-\"??_);_(@_)");
			BuiltinFormats.PutFormat(list, 44, "_(\"$\"* #,##0.00_);_(\"$\"* (#,##0.00);_(\"$\"* \"-\"??_);_(@_)");
			BuiltinFormats.PutFormat(list, 45, "mm:ss");
			BuiltinFormats.PutFormat(list, 46, "[h]:mm:ss");
			BuiltinFormats.PutFormat(list, 47, "mm:ss.0");
			BuiltinFormats.PutFormat(list, 48, "##0.0E+0");
			BuiltinFormats.PutFormat(list, 49, "@");
			string[] formats = list.ToArray();
			BuiltinFormats._formats = formats;
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x0008FC4F File Offset: 0x0008DE4F
		private static void PutFormat(List<string> m, int index, string value)
		{
			if (m.Count != index)
			{
				throw new InvalidOperationException("index " + index + " is wrong");
			}
			m.Add(value);
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x0008FC7C File Offset: 0x0008DE7C
		[Obsolete]
		public static Dictionary<int, string> GetBuiltinFormats()
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			for (int i = 0; i < BuiltinFormats._formats.Length; i++)
			{
				dictionary.Add(i, BuiltinFormats._formats[i]);
			}
			return dictionary;
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x0008FCB0 File Offset: 0x0008DEB0
		public static string[] GetAll()
		{
			return (string[])BuiltinFormats._formats.Clone();
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x0008FCC1 File Offset: 0x0008DEC1
		public static string GetBuiltinFormat(int index)
		{
			if (index < 0 || index >= BuiltinFormats._formats.Length)
			{
				return null;
			}
			return BuiltinFormats._formats[index];
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x0008FCDC File Offset: 0x0008DEDC
		public static int GetBuiltinFormat(string pFmt)
		{
			string text;
			if (string.Compare(pFmt, "TEXT", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text = "@";
			}
			else
			{
				text = pFmt;
			}
			for (int i = 0; i < BuiltinFormats._formats.Length; i++)
			{
				if (text.Equals(BuiltinFormats._formats[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x040014FD RID: 5373
		public const int FIRST_USER_DEFINED_FORMAT_INDEX = 164;

		// Token: 0x040014FE RID: 5374
		private static string[] _formats;
	}
}
