using System;

namespace ThoughtWorks.QRCode.Codec.Util
{
	// Token: 0x0200000C RID: 12
	public class ContentConverter
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00006014 File Offset: 0x00005014
		public static string convert(string targetString)
		{
			string result;
			if (targetString == null)
			{
				result = targetString;
			}
			else
			{
				if (targetString.IndexOf("MEBKM:") > -1)
				{
					targetString = ContentConverter.convertDocomoBookmark(targetString);
				}
				if (targetString.IndexOf("MECARD:") > -1)
				{
					targetString = ContentConverter.convertDocomoAddressBook(targetString);
				}
				if (targetString.IndexOf("MATMSG:") > -1)
				{
					targetString = ContentConverter.convertDocomoMailto(targetString);
				}
				if (targetString.IndexOf("http\\://") > -1)
				{
					targetString = ContentConverter.replaceString(targetString, "http\\://", "\nhttp://");
				}
				result = targetString;
			}
			return result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000060B8 File Offset: 0x000050B8
		private static string convertDocomoBookmark(string targetString)
		{
			targetString = ContentConverter.removeString(targetString, "MEBKM:");
			targetString = ContentConverter.removeString(targetString, "TITLE:");
			targetString = ContentConverter.removeString(targetString, ";");
			targetString = ContentConverter.removeString(targetString, "URL:");
			return targetString;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00006100 File Offset: 0x00005100
		private static string convertDocomoAddressBook(string targetString)
		{
			targetString = ContentConverter.removeString(targetString, "MECARD:");
			targetString = ContentConverter.removeString(targetString, ";");
			targetString = ContentConverter.replaceString(targetString, "N:", "NAME1:");
			targetString = ContentConverter.replaceString(targetString, "SOUND:", ContentConverter.n + "NAME2:");
			targetString = ContentConverter.replaceString(targetString, "TEL:", ContentConverter.n + "TEL1:");
			targetString = ContentConverter.replaceString(targetString, "EMAIL:", ContentConverter.n + "MAIL1:");
			targetString += ContentConverter.n;
			return targetString;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000061B4 File Offset: 0x000051B4
		private static string convertDocomoMailto(string s)
		{
			char c = '\n';
			string text = ContentConverter.removeString(s, "MATMSG:");
			text = ContentConverter.removeString(text, ";");
			text = ContentConverter.replaceString(text, "TO:", "MAILTO:");
			text = ContentConverter.replaceString(text, "SUB:", c + "SUBJECT:");
			text = ContentConverter.replaceString(text, "BODY:", c + "BODY:");
			return text + c;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000623C File Offset: 0x0000523C
		private static string replaceString(string s, string s1, string s2)
		{
			string text = s;
			for (int i = text.IndexOf(s1, 0); i > -1; i = text.IndexOf(s1, i + s2.Length))
			{
				text = text.Substring(0, i) + s2 + text.Substring(i + s1.Length);
			}
			return text;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006294 File Offset: 0x00005294
		private static string removeString(string s, string s1)
		{
			return ContentConverter.replaceString(s, s1, "");
		}

		// Token: 0x04000025 RID: 37
		internal static char n = '\n';
	}
}
