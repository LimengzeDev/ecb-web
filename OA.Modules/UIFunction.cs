using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using OA.Common;

namespace OA.Modules
{
	// Token: 0x02000009 RID: 9
	public class UIFunction
	{
		// Token: 0x06000030 RID: 48 RVA: 0x000035E0 File Offset: 0x000017E0
		public static string SpaceLength(int i)
		{
			string text = "";
			for (int j = 0; j < i; j++)
			{
				text += HttpContext.Current.Server.HtmlDecode("&nbsp;&nbsp;&nbsp;");
			}
			return text;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000361B File Offset: 0x0000181B
		public static string GetFileExt(string FullPath)
		{
			if (FullPath != "")
			{
				return FullPath.Substring(FullPath.LastIndexOf('.') + 1).ToLower();
			}
			return "";
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003645 File Offset: 0x00001845
		public static void CreateFolder(string FolderPath)
		{
			if (!Directory.Exists(FolderPath))
			{
				Directory.CreateDirectory(FolderPath);
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003658 File Offset: 0x00001858
		public static string Fun_GetHttpUrl()
		{
			string absoluteUri = HttpContext.Current.Request.Url.AbsoluteUri;
			string pathAndQuery = HttpContext.Current.Request.Url.PathAndQuery;
			return absoluteUri.Replace(pathAndQuery, "");
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000369C File Offset: 0x0000189C
		public static string Fun_GetDomain()
		{
			string text = HttpContext.Current.Request.Url.Host;
			string[] array = new string[]
			{
				".com.cn",
				".edu.cn",
				".net.cn",
				".org.cn",
				".co.jp",
				".gov.cn",
				".co.uk",
				"ac.cn",
				".edu",
				".tv",
				".info",
				".com",
				".ac",
				".ag",
				".am",
				".at",
				".be",
				".biz",
				".bz",
				".cc",
				".cn",
				".com",
				".de",
				".es",
				".eu",
				".fm",
				".gs",
				".hk",
				".in",
				".info",
				".io",
				".it",
				".jp",
				".la",
				".md",
				".ms",
				".name",
				".net",
				".nl",
				".nu",
				".org",
				".pl",
				".ru",
				".sc",
				".se",
				".sg",
				".sh",
				".tc",
				".tk",
				".tv",
				".tw",
				".us",
				".co",
				".uk",
				".vc",
				".vg",
				".ws",
				".il",
				".li",
				".nz"
			};
			foreach (string str in array)
			{
				string text2 = str + " ";
				if (text.IndexOf(text2) != -1)
				{
					text = text.Replace(text2, string.Empty);
					break;
				}
			}
			int num = text.LastIndexOf(".");
			return text.Substring(num + 1);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003974 File Offset: 0x00001B74
		public static string Fun_AddQueryToURL(string url, string key, string value)
		{
			int num = url.LastIndexOf("#");
			string str = string.Empty;
			if (num > -1)
			{
				str = url.Substring(num);
				url = url.Substring(0, num);
			}
			int num2 = url.IndexOf("?");
			if (num2 < 0)
			{
				string text = url;
				url = string.Concat(new string[]
				{
					text,
					"?",
					key,
					"=",
					value
				});
			}
			else
			{
				Regex regex = new Regex("(?<=[&\\?])" + key + "=[^\\s&#]*", RegexOptions.Compiled);
				if (regex.IsMatch(url))
				{
					url = regex.Replace(url, key + "=" + value);
				}
				else
				{
					string text2 = url;
					url = string.Concat(new string[]
					{
						text2,
						"&",
						key,
						"=",
						value
					});
				}
			}
			return url + str;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003A68 File Offset: 0x00001C68
		public static string Fun_RemoveQueryFromURL(string url, string key)
		{
			Regex regex = new Regex("[&\\?]" + key + "=[^\\s&#]*&?", RegexOptions.Compiled);
			return regex.Replace(url, new MatchEvaluator(UIFunction.PutAwayGarbageFromURL));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003AA0 File Offset: 0x00001CA0
		private static string PutAwayGarbageFromURL(Match match)
		{
			string value = match.Value;
			if (value.EndsWith("&"))
			{
				return value.Substring(0, 1);
			}
			return string.Empty;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public static string Fun_GetDictTypeName_FromDictType(object byDictType)
		{
			int num = int.Parse(byDictType.ToString());
			int num2 = num;
			string result;
			if (num2 == 1)
			{
				result = "友情链接";
			}
			else
			{
				result = "-";
			}
			return result;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003B00 File Offset: 0x00001D00
		public static string Fun_GetFieldsInfo(string byCustomFieldsKey, string byFieldsInfo)
		{
			string result = "";
			int num = byFieldsInfo.IndexOf("<" + byCustomFieldsKey + ">", StringComparison.OrdinalIgnoreCase);
			int num2 = byFieldsInfo.IndexOf("</" + byCustomFieldsKey + ">", StringComparison.OrdinalIgnoreCase);
			if (num >= 0 && num2 >= 0)
			{
				num = num + byCustomFieldsKey.Length + 2;
				num2 -= num;
				result = StringPlus.Mid(byFieldsInfo, num, num2);
			}
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003B64 File Offset: 0x00001D64
		public static string Fun_ReplaceX(string byHtml, string byPatterns, string byReplaceval)
		{
			Regex regex = new Regex(byPatterns, RegexOptions.IgnoreCase);
			return regex.Replace(byHtml, byReplaceval);
		}
	}
}
