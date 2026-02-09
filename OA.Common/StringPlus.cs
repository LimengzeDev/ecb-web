using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace OA.Common
{
	// Token: 0x02000031 RID: 49
	public class StringPlus
	{
		// Token: 0x06000159 RID: 345 RVA: 0x00008F9E File Offset: 0x0000719E
		public static string[] GetStrArray(string str)
		{
			return str.Split(new char[44]);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00008FB0 File Offset: 0x000071B0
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

		// Token: 0x0600015B RID: 347 RVA: 0x0000900B File Offset: 0x0000720B
		public static string DelLastComma(string str)
		{
			return str.Substring(0, str.LastIndexOf(","));
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000901F File Offset: 0x0000721F
		public static string DelLastChar(string str, string strchar)
		{
			return str.Substring(0, str.LastIndexOf(strchar));
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00009030 File Offset: 0x00007230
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

		// Token: 0x0600015E RID: 350 RVA: 0x000090C4 File Offset: 0x000072C4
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

		// Token: 0x0600015F RID: 351 RVA: 0x00009140 File Offset: 0x00007340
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

		// Token: 0x06000160 RID: 352 RVA: 0x000092A0 File Offset: 0x000074A0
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

		// Token: 0x06000161 RID: 353 RVA: 0x0000944A File Offset: 0x0000764A
		public static string DelHTMLSource(string Htmlstring, string Pattern)
		{
			Htmlstring = Regex.Replace(Htmlstring, Pattern, string.Empty, RegexOptions.IgnoreCase);
			return Htmlstring;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000945C File Offset: 0x0000765C
		public static string HTMLEncode(string FString)
		{
			FString = FString.Trim();
			FString = FString.Replace(">", "&gt;");
			FString = FString.Replace("<", "&lt;");
			FString = FString.Replace(" ", "&nbsp;");
			FString = FString.Replace(Convert.ToChar(32).ToString(), "&nbsp;");
			FString = FString.Replace(Convert.ToChar(34).ToString(), "&quot;");
			FString = FString.Replace(Convert.ToChar(39).ToString(), "&#39;");
			FString = FString.Replace(Convert.ToChar(13).ToString(), "");
			FString = FString.Replace(Convert.ToChar(10).ToString() + Convert.ToChar(13).ToString(), "</p><p>");
			FString = FString.Replace(Convert.ToChar(10).ToString(), "<br>");
			return FString;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00009567 File Offset: 0x00007767
		public static string PrefixFileUrl(string FileUrl, string Prefix)
		{
			if (Prefix.Equals(""))
			{
				return FileUrl;
			}
			if (FileUrl.ToLower().StartsWith("/userfiles/"))
			{
				return Prefix + FileUrl.Replace("//", "/");
			}
			return FileUrl;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000095A4 File Offset: 0x000077A4
		public static string StripSQLInjection(string sql)
		{
			if (!string.IsNullOrEmpty(sql))
			{
				string pattern = "(\\')|(\\')|(\\-\\-)";
				string pattern2 = "((\\')|(\\'))\\s*((\\o)|o|(\\O))((\\r)|r|(\\R))";
				string pattern3 = "\\s+exec(\\s|\\+)+(s|x)p\\w+";
				sql = Regex.Replace(sql, pattern, string.Empty, RegexOptions.IgnoreCase);
				sql = Regex.Replace(sql, pattern2, string.Empty, RegexOptions.IgnoreCase);
				sql = Regex.Replace(sql, pattern3, string.Empty, RegexOptions.IgnoreCase);
			}
			return sql;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000095FC File Offset: 0x000077FC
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

		// Token: 0x06000166 RID: 358 RVA: 0x0000966C File Offset: 0x0000786C
		public static string Filter(string str, string mode)
		{
			mode = mode.ToLower();
			string a;
			if ((a = mode) != null)
			{
				if (a == "html")
				{
					str = str.Replace("\r\n", "\n");
					str = str.Replace("'", "&#39;");
					str = str.Replace("\"", "&#34;");
					str = str.Replace("<", "&#60;");
					str = str.Replace(">", "&#62;");
					return str.Replace("\n", "<br />");
				}
				if (a == "nohtml")
				{
					return Regex.Replace(str, "<[^>]*>", "");
				}
				if (a == "sql")
				{
					str = str.Replace("'", "");
					return str.Replace(";", "");
				}
				if (a == "htmltojs")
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

		// Token: 0x06000167 RID: 359 RVA: 0x00009824 File Offset: 0x00007A24
		public static bool CheckBadStr(string strString)
		{
			bool result = false;
			if (strString != null && strString.Length > 0)
			{
				string[] array = new string[9];
				array[0] = "'";
				array[1] = ";";
				array[2] = ":";
				array[3] = "%";
				array[4] = "@";
				array[5] = "&";
				array[6] = "#";
				array[7] = "\"";
				array[8] = "net user";
				array[9] = "exec";
				array[10] = "net localgroup";
				array[11] = "select";
				array[12] = "asc";
				array[13] = "char";
				array[14] = "mid";
				array[15] = "insert";
				array[19] = "order";
				array[20] = "exec";
				array[21] = "delete";
				array[22] = "drop";
				array[23] = "truncate";
				array[24] = "xp_cmdshell";
				array[25] = "<";
				array[26] = ">";
				string text = strString.ToLower();
				for (int i = 0; i < array.Length; i++)
				{
					if (text.IndexOf(array[i]) != -1)
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00009944 File Offset: 0x00007B44
		public static string GetCheckOrUnCheckImage(string chk)
		{
			bool flag = false;
			bool.TryParse(chk, out flag);
			if (flag)
			{
				return "/oa/Assets/images/True.gif";
			}
			return "/oa/Assets/images/False.gif";
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000996A File Offset: 0x00007B6A
		public static string GetFileTypeImage(string filetype)
		{
			filetype = filetype.Replace(".", "");
			return "/oa/Assets/images/filetype/" + filetype + ".gif";
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00009990 File Offset: 0x00007B90
		public static string GetFileTypeName(string filetype)
		{
			filetype = filetype.Replace(".", "");
			string key;
			switch (key = filetype)
			{
			case "folder":
				return "文件夹";
			case "rar":
			case "zip":
				return "压缩文件";
			case "jpg":
			case "jpeg":
			case "gif":
			case "bmp":
			case "png":
				return "图片文件";
			case "css":
				return "样式表";
			case "js":
				return "JavaScript 文件";
			}
			return filetype + " 文件";
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00009AC6 File Offset: 0x00007CC6
		public static string Left(string sSource, int iLength)
		{
			return sSource.Substring(0, (iLength > sSource.Length) ? sSource.Length : iLength);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00009AE1 File Offset: 0x00007CE1
		public static string LeftWith(string sSource, int iLength)
		{
			if (sSource.Length > iLength)
			{
				return StringPlus.Left(sSource, iLength) + "...";
			}
			return sSource;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00009AFF File Offset: 0x00007CFF
		public static string Right(string sSource, int iLength)
		{
			return sSource.Substring((iLength > sSource.Length) ? 0 : (sSource.Length - iLength));
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00009B1C File Offset: 0x00007D1C
		public static string Mid(string sSource, int iStart, int iLength)
		{
			int num = (iStart > sSource.Length) ? sSource.Length : iStart;
			return sSource.Substring(num, (num + iLength > sSource.Length) ? (sSource.Length - num) : iLength);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00009B5C File Offset: 0x00007D5C
		public static TimeSpan DateDiff(DateTime DateTime_One, DateTime DateTime_Two)
		{
			TimeSpan timeSpan = new TimeSpan(DateTime_One.Ticks);
			TimeSpan ts = new TimeSpan(DateTime_Two.Ticks);
			return timeSpan.Subtract(ts).Duration();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00009B97 File Offset: 0x00007D97
		public static string RandomCode(string byChar, int CodeCount)
		{
			return StringPlus.RandomCode(byChar, CodeCount, false);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00009BA4 File Offset: 0x00007DA4
		public static string RandomCode(string byChar, int CodeCount, bool tSleep)
		{
			string text;
			switch (byChar)
			{
			case "num":
				text = "1,2,3,4,5,6,7,8,9";
				goto IL_D2;
			case "maxen":
				text = "A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
				goto IL_D2;
			case "minien":
				text = "a,b,c,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z";
				goto IL_D2;
			case "minien&num":
				text = "1,2,3,4,5,6,7,8,9,a,b,c,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z";
				goto IL_D2;
			case "all":
				text = "1,2,3,4,5,6,7,8,9,a,b,c,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z";
				goto IL_D2;
			case "verificationcode":
				text = "2,3,4,5,6,7,8,9,A,B,C,D,E,F,G,H,J,K,L,M,N,P,Q,R,S,T,U,V,W,X,Y,Z";
				goto IL_D2;
			}
			text = byChar;
			IL_D2:
			text = text.Replace(",", "");
			string text2 = "";
			if (tSleep)
			{
				Thread.Sleep(3);
			}
			char[] array = text.ToCharArray();
			int maxValue = array.Length;
			Random random = new Random(~(int)DateTime.Now.Ticks);
			for (int i = 0; i < CodeCount; i++)
			{
				int num2 = random.Next(0, maxValue);
				text2 += array[num2];
			}
			return text2;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00009CF4 File Offset: 0x00007EF4
		public static string LostHTML(string Str)
		{
			string text = "";
			if (Str != null && Str != string.Empty)
			{
				string pattern = "<\\/*[^<>]*>";
				text = Regex.Replace(Str, pattern, "");
			}
			return text.Replace("\\r\\n", "").Replace("\\r", "").Replace("&nbsp;", "");
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00009D58 File Offset: 0x00007F58
		public static string changeToJson(string s, string change)
		{
			string text = "";
			for (int i = 0; i < s.Split(new char[]
			{
				','
			}).Length; i++)
			{
				string text2 = s.Split(new char[]
				{
					','
				})[i];
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = text;
					text = string.Concat(new string[]
					{
						text3,
						"{\"",
						change,
						"\" : \"",
						text2,
						"\"},"
					});
				}
			}
			if (text.Length > 0)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}
	}
}
