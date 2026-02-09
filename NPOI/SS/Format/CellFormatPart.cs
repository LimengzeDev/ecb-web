using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using NPOI.HSSF.Util;

namespace NPOI.SS.Format
{
	// Token: 0x02000215 RID: 533
	public class CellFormatPart
	{
		// Token: 0x060013C1 RID: 5057 RVA: 0x000475EC File Offset: 0x000457EC
		static CellFormatPart()
		{
			CellFormatPart.NAMED_COLORS = new Dictionary<string, Color>(CellFormatPart.CASE_INSENSITIVE_ORDER);
			Hashtable indexHash = HSSFColor.GetIndexHash();
			foreach (object obj in indexHash.Values)
			{
				HSSFColor hssfcolor = (HSSFColor)obj;
				Type type = hssfcolor.GetType();
				string name = type.Name;
				if (name.Equals(name.ToUpper()))
				{
					byte[] rgb = hssfcolor.RGB;
					Color value = Color.FromArgb((int)rgb[0], (int)rgb[1], (int)rgb[2]);
					if (!CellFormatPart.NAMED_COLORS.ContainsKey(name))
					{
						CellFormatPart.NAMED_COLORS.Add(name, value);
					}
					if (name.IndexOf('_') > 0 && !CellFormatPart.NAMED_COLORS.ContainsKey(name.Replace('_', ' ')))
					{
						CellFormatPart.NAMED_COLORS.Add(name.Replace('_', ' '), value);
					}
					if (name.IndexOf("_PERCENT") > 0 && !CellFormatPart.NAMED_COLORS.ContainsKey(name.Replace("_PERCENT", "%").Replace('_', ' ')))
					{
						CellFormatPart.NAMED_COLORS.Add(name.Replace("_PERCENT", "%").Replace('_', ' '), value);
					}
				}
			}
			string text = "([<>=]=?|!=|<>)    # The operator\n  \\s*([0-9]+(?:\\.[0-9]*)?)\\s*  # The constant to test against\n";
			string text2 = "\\[(black|blue|cyan|green|magenta|red|white|yellow|color [0-9]+)\\]";
			string text3 = "\\\\.                 # Quoted single character\n|\"([^\\\\\"]|\\\\.)*\"         # Quoted string of characters (handles escaped quotes like \\\") \n|_.                             # Space as wide as a given character\n|\\*.                           # Repeating fill character\n|@                              # Text: cell text\n|([0?\\#](?:[0?\\#,]*))         # Number: digit + other digits and commas\n|e[-+]                          # Number: Scientific: Exponent\n|m{1,5}                         # Date: month or minute spec\n|d{1,4}                         # Date: day/date spec\n|y{2,4}                         # Date: year spec\n|h{1,2}                         # Date: hour spec\n|s{1,2}                         # Date: second spec\n|am?/pm?                        # Date: am/pm spec\n|\\[h{1,2}\\]                   # Elapsed time: hour spec\n|\\[m{1,2}\\]                   # Elapsed time: minute spec\n|\\[s{1,2}\\]                   # Elapsed time: second spec\n|[^;]                           # A character\n";
			string pattern = string.Concat(new string[]
			{
				"(?:",
				text2,
				")?                  # Text color\n(?:\\[",
				text,
				"\\])?                # Condition\n((?:",
				text3,
				")+)                        # Format spec\n"
			});
			RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace;
			CellFormatPart.COLOR_PAT = new Regex(text2, options);
			CellFormatPart.CONDITION_PAT = new Regex(text, options);
			CellFormatPart.SPECIFICATION_PAT = new Regex(text3, options);
			CellFormatPart.FORMAT_PAT = new Regex(pattern, options);
			CellFormatPart.COLOR_GROUP = CellFormatPart.FindGroup(CellFormatPart.FORMAT_PAT, "[Blue]@", "Blue");
			CellFormatPart.CONDITION_OPERATOR_GROUP = CellFormatPart.FindGroup(CellFormatPart.FORMAT_PAT, "[>=1]@", ">=");
			CellFormatPart.CONDITION_VALUE_GROUP = CellFormatPart.FindGroup(CellFormatPart.FORMAT_PAT, "[>=1]@", "1");
			CellFormatPart.SPECIFICATION_GROUP = CellFormatPart.FindGroup(CellFormatPart.FORMAT_PAT, "[Blue][>1]\\a ?", "\\a ?");
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x00047864 File Offset: 0x00045A64
		public CellFormatPart(string desc)
		{
			Match match = CellFormatPart.FORMAT_PAT.Match(desc);
			if (!match.Success)
			{
				throw new ArgumentException("Unrecognized format: \"" + desc + "\"");
			}
			this.color = CellFormatPart.GetColor(match);
			this.condition = this.GetCondition(match);
			this.type = this.GetCellFormatType(match);
			this.format = this.GetFormatter(match);
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x000478D4 File Offset: 0x00045AD4
		public bool Applies(object valueObject)
		{
			if (this.condition != null && valueObject.GetType().IsPrimitive)
			{
				double value = (double)valueObject;
				return this.condition.Pass(value);
			}
			if (valueObject == null)
			{
				throw new NullReferenceException("valueObject");
			}
			return true;
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0004791C File Offset: 0x00045B1C
		private static int FindGroup(Regex pat, string str, string marker)
		{
			Match match = pat.Match(str);
			if (!match.Success)
			{
				throw new ArgumentException(string.Concat(new string[]
				{
					"Pattern \"",
					pat.ToString(),
					"\" doesn't match \"",
					str,
					"\""
				}));
			}
			for (int i = 1; i <= match.Groups.Count; i++)
			{
				string value = match.Groups[i].Value;
				if (value != null && value.Equals(marker))
				{
					return i;
				}
			}
			throw new ArgumentException(string.Concat(new string[]
			{
				"\"",
				marker,
				"\" not found in \"",
				pat.ToString(),
				"\""
			}));
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x000479E8 File Offset: 0x00045BE8
		private static Color GetColor(Match m)
		{
			string text = m.Groups[CellFormatPart.COLOR_GROUP].Value.ToUpper();
			if (text == null || text.Length == 0)
			{
				return Color.Empty;
			}
			Color result = Color.Empty;
			if (CellFormatPart.NAMED_COLORS.ContainsKey(text))
			{
				result = CellFormatPart.NAMED_COLORS[text];
			}
			return result;
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00047A44 File Offset: 0x00045C44
		private CellFormatCondition GetCondition(Match m)
		{
			string value = m.Groups[CellFormatPart.CONDITION_OPERATOR_GROUP].Value;
			if (value == null || value.Length == 0)
			{
				return null;
			}
			return CellFormatCondition.GetInstance(m.Groups[CellFormatPart.CONDITION_OPERATOR_GROUP].Value, m.Groups[CellFormatPart.CONDITION_VALUE_GROUP].Value);
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x00047AA4 File Offset: 0x00045CA4
		private CellFormatType GetCellFormatType(Match matcher)
		{
			string value = matcher.Groups[CellFormatPart.SPECIFICATION_GROUP].Value;
			return this.formatType(value);
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00047AD0 File Offset: 0x00045CD0
		private CellFormatter GetFormatter(Match matcher)
		{
			string value = matcher.Groups[CellFormatPart.SPECIFICATION_GROUP].Value;
			return this.type.Formatter(value);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x00047B00 File Offset: 0x00045D00
		private CellFormatType formatType(string fdesc)
		{
			fdesc = fdesc.Trim();
			if (fdesc.Equals("") || fdesc.Equals("General", StringComparison.InvariantCultureIgnoreCase))
			{
				return CellFormatType.GENERAL;
			}
			MatchCollection matchCollection = CellFormatPart.SPECIFICATION_PAT.Matches(fdesc);
			bool flag = false;
			bool flag2 = false;
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string value = match.Groups[0].Value;
				if (value.Length > 0)
				{
					char c = value[0];
					if (c <= 'M')
					{
						if (c <= '@')
						{
							if (c != '#')
							{
								if (c == '0')
								{
									flag2 = true;
									continue;
								}
								switch (c)
								{
								case '?':
									break;
								case '@':
									return CellFormatType.TEXT;
								default:
									continue;
								}
							}
							return CellFormatType.NUMBER;
						}
						if (c == 'D')
						{
							goto IL_11B;
						}
						if (c != 'H' && c != 'M')
						{
							continue;
						}
					}
					else if (c <= 'd')
					{
						if (c != 'S')
						{
							switch (c)
							{
							case 'Y':
								goto IL_11B;
							case 'Z':
								continue;
							case '[':
								return CellFormatType.ELAPSED;
							default:
								if (c != 'd')
								{
									continue;
								}
								goto IL_11B;
							}
						}
					}
					else if (c <= 'm')
					{
						if (c != 'h' && c != 'm')
						{
							continue;
						}
					}
					else if (c != 's')
					{
						if (c != 'y')
						{
							continue;
						}
						goto IL_11B;
					}
					flag = true;
					continue;
					IL_11B:
					return CellFormatType.DATE;
				}
			}
			if (flag)
			{
				return CellFormatType.DATE;
			}
			if (flag2)
			{
				return CellFormatType.NUMBER;
			}
			return CellFormatType.TEXT;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00047CA4 File Offset: 0x00045EA4
		private static string QuoteSpecial(string repl, CellFormatType type)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in repl)
			{
				if (c == '\'' && type.IsSpecial('\''))
				{
					stringBuilder.Append('\0');
				}
				else
				{
					bool flag = type.IsSpecial(c);
					if (flag)
					{
						stringBuilder.Append("'");
					}
					stringBuilder.Append(c);
					if (flag)
					{
						stringBuilder.Append("'");
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00047D20 File Offset: 0x00045F20
		public CellFormatResult Apply(object value)
		{
			bool flag = this.Applies(value);
			string text;
			Color empty;
			if (flag)
			{
				text = this.format.Format(value);
				empty = this.color;
			}
			else
			{
				text = this.format.SimpleFormat(value);
				empty = Color.Empty;
			}
			return new CellFormatResult(flag, text, empty);
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00047D6C File Offset: 0x00045F6C
		public CellFormatResult Apply(Label label, object value)
		{
			CellFormatResult cellFormatResult = this.Apply(value);
			label.Text = cellFormatResult.Text;
			if (cellFormatResult.TextColor != Color.Empty)
			{
				label.ForeColor = cellFormatResult.TextColor;
			}
			return cellFormatResult;
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060013CD RID: 5069 RVA: 0x00047DAC File Offset: 0x00045FAC
		internal CellFormatType CellFormatType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x00047DB4 File Offset: 0x00045FB4
		internal bool HasCondition
		{
			get
			{
				return this.condition != null;
			}
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00047DC4 File Offset: 0x00045FC4
		public static StringBuilder ParseFormat(string fdesc, CellFormatType type, CellFormatPart.IPartHandler partHandler)
		{
			MatchCollection matchCollection = CellFormatPart.SPECIFICATION_PAT.Matches(fdesc);
			StringBuilder stringBuilder = new StringBuilder();
			Match match = null;
			foreach (object obj in matchCollection)
			{
				Match match2 = (Match)obj;
				string text = CellFormatPart.Group(match2, 0);
				if (text.Length > 0)
				{
					string text2 = partHandler.HandlePart(match2, text, type, stringBuilder);
					if (text2 == null)
					{
						char c = text[0];
						if (c <= '*')
						{
							if (c == '"')
							{
								text2 = CellFormatPart.QuoteSpecial(text.Substring(1, text.Length - 2), type);
								goto IL_C6;
							}
							if (c == '*')
							{
								text2 = CellFormatPart.ExpandChar(text);
								goto IL_C6;
							}
						}
						else
						{
							if (c == '\\')
							{
								text2 = CellFormatPart.QuoteSpecial(text.Substring(1), type);
								goto IL_C6;
							}
							if (c == '_')
							{
								text2 = " ";
								goto IL_C6;
							}
						}
						text2 = text;
					}
					IL_C6:
					stringBuilder.Append(text.Replace(match2.Captures[0].Value, text2));
					if (match2.NextMatch().Index - (match2.Index + text.Length) > 0)
					{
						stringBuilder.Append(fdesc.Substring(match2.Index + text.Length, match2.NextMatch().Index - (match2.Index + text.Length)));
					}
					match = match2;
				}
			}
			if (match != null)
			{
				stringBuilder.Append(fdesc.Substring(match.Index + match.Groups[0].Value.Length));
			}
			if (type.IsSpecial('\''))
			{
				int num = 0;
				while ((num = stringBuilder.ToString().IndexOf("''", num)) >= 0)
				{
					stringBuilder.Remove(num, 2);
				}
				num = 0;
				while ((num = stringBuilder.ToString().IndexOf("\0", num)) >= 0)
				{
					stringBuilder.Remove(num, 1);
					stringBuilder.Insert(num, "''");
				}
			}
			return stringBuilder;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00047FE0 File Offset: 0x000461E0
		public static string QuoteReplacement(string s)
		{
			if (s.IndexOf('\\') == -1 && s.IndexOf('$') == -1)
			{
				return s;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in s)
			{
				if (c == '\\' || c == '$')
				{
					stringBuilder.Append('\\');
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00048048 File Offset: 0x00046248
		internal static string ExpandChar(string part)
		{
			char c = part[1];
			return c + c + c;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00048078 File Offset: 0x00046278
		public static string Group(Match m, int g)
		{
			string value = m.Groups[g].Value;
			if (value != null)
			{
				return value;
			}
			return "";
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x000480A1 File Offset: 0x000462A1
		public override string ToString()
		{
			return this.format.ToString();
		}

		// Token: 0x04000B0E RID: 2830
		private Color color;

		// Token: 0x04000B0F RID: 2831
		private CellFormatCondition condition;

		// Token: 0x04000B10 RID: 2832
		private CellFormatter format;

		// Token: 0x04000B11 RID: 2833
		private CellFormatType type;

		// Token: 0x04000B12 RID: 2834
		private static Dictionary<string, Color> NAMED_COLORS;

		// Token: 0x04000B13 RID: 2835
		public static IEqualityComparer<string> CASE_INSENSITIVE_ORDER = new CellFormatPart.CaseInsensitiveComparator();

		// Token: 0x04000B14 RID: 2836
		public static Regex COLOR_PAT;

		// Token: 0x04000B15 RID: 2837
		public static Regex CONDITION_PAT;

		// Token: 0x04000B16 RID: 2838
		public static Regex SPECIFICATION_PAT;

		// Token: 0x04000B17 RID: 2839
		public static Regex FORMAT_PAT;

		// Token: 0x04000B18 RID: 2840
		public static int COLOR_GROUP;

		// Token: 0x04000B19 RID: 2841
		public static int CONDITION_OPERATOR_GROUP;

		// Token: 0x04000B1A RID: 2842
		public static int CONDITION_VALUE_GROUP;

		// Token: 0x04000B1B RID: 2843
		public static int SPECIFICATION_GROUP;

		// Token: 0x02000216 RID: 534
		private class CaseInsensitiveComparator : IEqualityComparer<string>
		{
			// Token: 0x060013D4 RID: 5076 RVA: 0x000480AE File Offset: 0x000462AE
			public bool Equals(string x, string y)
			{
				return x.Equals(y, StringComparison.InvariantCultureIgnoreCase);
			}

			// Token: 0x060013D5 RID: 5077 RVA: 0x000480B8 File Offset: 0x000462B8
			public int GetHashCode(string obj)
			{
				return obj.GetHashCode();
			}
		}

		// Token: 0x02000217 RID: 535
		public interface IPartHandler
		{
			// Token: 0x060013D7 RID: 5079
			string HandlePart(Match m, string part, CellFormatType type, StringBuilder desc);
		}
	}
}
