using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace XueYun.Common
{
	// Token: 0x02000030 RID: 48
	public class StringPlus
	{
		// Token: 0x0600014F RID: 335 RVA: 0x0000E550 File Offset: 0x0000C750
		public static string[] GetStrArray(string str)
		{
			return str.Split(new char[44]);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000E570 File Offset: 0x0000C770
		public static string GetArrayStr(List<string> list, string speater)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				if (i == list.Count - 1)
				{
					stringBuilder.Append(list[i]);
				}
				else
				{
					stringBuilder.Append(list[i]);
					stringBuilder.Append(speater);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000E5E4 File Offset: 0x0000C7E4
		public static string DelLastComma(string str)
		{
			return str.Substring(0, str.LastIndexOf(","));
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000E608 File Offset: 0x0000C808
		public static string DelLastChar(string str, string strchar)
		{
			return str.Substring(0, str.LastIndexOf(strchar));
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000E628 File Offset: 0x0000C828
		public static ArrayList GetDirectoryName(string path, string modelSearchPattern)
		{
			ArrayList arrayList = new ArrayList();
			foreach (string text in Directory.GetDirectories(path, modelSearchPattern))
			{
				int startIndex = text.LastIndexOf("\\") + 1;
				arrayList.Add(text.Substring(startIndex));
			}
			return arrayList;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000E688 File Offset: 0x0000C888
		public static string GetFirstString(string stringToSub, int length)
		{
			string text = StringPlus.DelHTML(stringToSub);
			Regex regex = new Regex("[一-龥]+", RegexOptions.Compiled);
			char[] array = text.ToCharArray();
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (regex.IsMatch(array[i].ToString()))
				{
					num += 2;
				}
				else
				{
					num++;
				}
				if (num > length)
				{
					break;
				}
				stringBuilder.Append(array[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000E72C File Offset: 0x0000C92C
		public static string DelHTML(string Htmlstring)
		{
			Htmlstring = Regex.Replace(Htmlstring, "<script[^>]*?>.*?</script>", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "<(.[^>]*)>", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "([\\r\\n])[\\s]+", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "-->", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "<!--.*", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(quot|#34);", "\"", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(amp|#38);", "&", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(lt|#60);", "<", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(gt|#62);", ">", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(nbsp|#160);", " ", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(iexcl|#161);", "¡", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(cent|#162);", "¢", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(pound|#163);", "£", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(copy|#169);", "©", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&#(\\d+);", "", RegexOptions.IgnoreCase);
			Htmlstring.Replace("<", "");
			Htmlstring.Replace(">", "");
			Htmlstring.Replace("\r\n", "");
			return Htmlstring;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000E890 File Offset: 0x0000CA90
		public static string DelHTML1(string Htmlstring)
		{
			Htmlstring = Regex.Replace(Htmlstring, "<script[^>]*?>.*?</script>", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "<(.[^>]*)>", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "([\\r\\n])[\\s]+", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "-->", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "<!--.*", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&mdash;", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&hellip;", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&rdquo;", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&ldquo;", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(quot|#34);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(amp|#38);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(lt|#60);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(gt|#62);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(nbsp|#160);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(iexcl|#161);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(cent|#162);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(pound|#163);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&(copy|#169);", "", RegexOptions.IgnoreCase);
			Htmlstring = Regex.Replace(Htmlstring, "&#(\\d+);", "", RegexOptions.IgnoreCase);
			Htmlstring.Replace("<", "");
			Htmlstring.Replace(">", "");
			Htmlstring.Replace("\r\n", "");
			return Htmlstring;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000EA40 File Offset: 0x0000CC40
		public static string DelHTMLSource(string Htmlstring, string Pattern)
		{
			Htmlstring = Regex.Replace(Htmlstring, Pattern, string.Empty, RegexOptions.IgnoreCase);
			return Htmlstring;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000EA64 File Offset: 0x0000CC64
		public static string Filter(string str, string mode)
		{
			mode = mode.ToLower();
			string text = mode;
			if (text != null)
			{
				if (text == "html")
				{
					str = str.Replace("\r\n", "\n");
					str = str.Replace("'", "&#39;");
					str = str.Replace("\"", "&#34;");
					str = str.Replace("<", "&#60;");
					str = str.Replace(">", "&#62;");
					return str.Replace("\n", "<br />");
				}
				if (text == "nohtml")
				{
					return Regex.Replace(str, "<[^>]*>", "");
				}
				if (text == "sql")
				{
					str = str.Replace("'", "");
					return str.Replace(";", "");
				}
				if (text == "htmltojs")
				{
					str = str.Replace("\r\n", "\n");
					str = str.Replace("\\", "\\\\");
					str = str.Replace("'", "\\'");
					str = str.Replace("\"", "\\\"");
					str = str.Replace("/", "\\/");
					str = str.Replace("\n", "<br />");
					return str.Replace(" ", "&nbsp;");
				}
			}
			str = str.Replace("'", "''");
			str = str.Replace(";", "；");
			return str;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000EC20 File Offset: 0x0000CE20
		public static ArrayList GetDirectoryName(string path, string modelSearchPattern, bool ShowHomeDefault)
		{
			ArrayList arrayList = new ArrayList();
			foreach (string text in Directory.GetDirectories(path, modelSearchPattern))
			{
				int startIndex = text.LastIndexOf("\\") + 1;
				if (!ShowHomeDefault)
				{
					if (!text.Substring(startIndex).ToLower().Equals("home_jxteacher4") && !text.Substring(startIndex).ToLower().Equals("home_taozhihelp3"))
					{
						arrayList.Add(text.Substring(startIndex));
					}
				}
				else
				{
					arrayList.Add(text.Substring(startIndex));
				}
			}
			return arrayList;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000ECD8 File Offset: 0x0000CED8
		public static string SQLSafe(string Parameter)
		{
			Parameter = Parameter.ToLower();
			Parameter = Parameter.Replace("'", "");
			Parameter = Parameter.Replace(">", "");
			Parameter = Parameter.Replace("<", "");
			Parameter = Parameter.Replace("\n", "");
			Parameter = Parameter.Replace("\0", "");
			return Parameter;
		}
	}
}
