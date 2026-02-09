using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace YunEdu.Common
{
	// Token: 0x02000043 RID: 67
	public class StringPlus
	{
		// Token: 0x06000267 RID: 615 RVA: 0x000196C4 File Offset: 0x000186C4
		public static string[] GetStrArray(string str)
		{
			return str.Split(new char[44]);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000196E4 File Offset: 0x000186E4
		public static string GetArrayStr(List<string> list, string speater)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				bool flag = i == list.Count - 1;
				if (flag)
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

		// Token: 0x06000269 RID: 617 RVA: 0x00019754 File Offset: 0x00018754
		public static string DelLastComma(string str)
		{
			return str.Substring(0, str.LastIndexOf(","));
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00019778 File Offset: 0x00018778
		public static string DelLastChar(string str, string strchar)
		{
			return str.Substring(0, str.LastIndexOf(strchar));
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00019798 File Offset: 0x00018798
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

		// Token: 0x0600026C RID: 620 RVA: 0x000197F0 File Offset: 0x000187F0
		public static string GetFirstString(string stringToSub, int length)
		{
			string text = StringPlus.DelHTML(stringToSub);
			Regex regex = new Regex("[一-龥]+", RegexOptions.Compiled);
			char[] array = text.ToCharArray();
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				bool flag = regex.IsMatch(array[i].ToString());
				if (flag)
				{
					num += 2;
				}
				else
				{
					num++;
				}
				bool flag2 = num <= length;
				if (!flag2)
				{
					break;
				}
				stringBuilder.Append(array[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00019894 File Offset: 0x00018894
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

		// Token: 0x0600026E RID: 622 RVA: 0x000199F8 File Offset: 0x000189F8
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

		// Token: 0x0600026F RID: 623 RVA: 0x00019BA8 File Offset: 0x00018BA8
		public static string DelHTMLSource(string Htmlstring, string Pattern)
		{
			Htmlstring = Regex.Replace(Htmlstring, Pattern, string.Empty, RegexOptions.IgnoreCase);
			return Htmlstring;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00019BCC File Offset: 0x00018BCC
		public static string Filter(string str, string mode)
		{
			mode = mode.ToLower();
			string text = mode;
			string a = text;
			if (!(a == "html"))
			{
				if (!(a == "nohtml"))
				{
					if (!(a == "sql"))
					{
						if (!(a == "htmltojs"))
						{
							str = str.Replace("'", "''");
							str = str.Replace(";", "；");
						}
						else
						{
							str = str.Replace("\r\n", "\n");
							str = str.Replace("\\", "\\\\");
							str = str.Replace("'", "\\'");
							str = str.Replace("\"", "\\\"");
							str = str.Replace("/", "\\/");
							str = str.Replace("\n", "<br />");
							str = str.Replace(" ", "&nbsp;");
						}
					}
					else
					{
						str = str.Replace("'", "");
						str = str.Replace(";", "");
					}
				}
				else
				{
					str = Regex.Replace(str, "<[^>]*>", "");
				}
			}
			else
			{
				str = str.Replace("\r\n", "\n");
				str = str.Replace("'", "&#39;");
				str = str.Replace("\"", "&#34;");
				str = str.Replace("<", "&#60;");
				str = str.Replace(">", "&#62;");
				str = str.Replace("\n", "<br />");
			}
			return str;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00019D84 File Offset: 0x00018D84
		public static ArrayList GetDirectoryName(string path, string modelSearchPattern, bool ShowHomeDefault)
		{
			ArrayList arrayList = new ArrayList();
			foreach (string text in Directory.GetDirectories(path, modelSearchPattern))
			{
				int startIndex = text.LastIndexOf("\\") + 1;
				bool flag = !ShowHomeDefault;
				if (flag)
				{
					bool flag2 = !text.Substring(startIndex).ToLower().Equals("home_jxteacher4") && !text.Substring(startIndex).ToLower().Equals("home_taozhihelp3");
					if (flag2)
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

		// Token: 0x06000272 RID: 626 RVA: 0x00019E40 File Offset: 0x00018E40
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
