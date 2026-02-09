using System;
using System.Collections;
using System.Text;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000619 RID: 1561
	internal static class HtmlParameterEncoder
	{
		// Token: 0x06004DED RID: 19949 RVA: 0x0010E796 File Offset: 0x0010C996
		internal static string QueryStringParameterEncode(string s, Encoding encoding)
		{
			return HtmlParameterEncoder.FormQueryEncode(s, encoding, EncodingType.QueryString);
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x0010E7A0 File Offset: 0x0010C9A0
		internal static string FormStringParameterEncode(string s, Encoding encoding)
		{
			return HtmlParameterEncoder.FormQueryEncode(s, encoding, EncodingType.HtmlForm);
		}

		// Token: 0x06004DEF RID: 19951 RVA: 0x0010E7AA File Offset: 0x0010C9AA
		private static string FormQueryEncode(string s, Encoding encoding, EncodingType encodingType)
		{
			return HtmlParameterEncoder.FormQueryEncode(s, encoding, encodingType, HtmlParameterEncoder.characterValuesLazy);
		}

		// Token: 0x06004DF0 RID: 19952 RVA: 0x0010E7BC File Offset: 0x0010C9BC
		private static string FormQueryEncode(string s, Encoding encoding, EncodingType encodingType, Lazy<char[][]> characterValuesLazy)
		{
			if (string.IsNullOrEmpty(s))
			{
				return s;
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			char[][] value = characterValuesLazy.Value;
			byte[] bytes = encoding.GetBytes(s.ToCharArray());
			char[] array = new char[bytes.Length * 3];
			int length = 0;
			foreach (byte b in bytes)
			{
				if (b == 0 || b == 32 || (int)b > value.Length || value[(int)b] != null)
				{
					char[] array2;
					if (b == 32)
					{
						if (encodingType != EncodingType.QueryString)
						{
							if (encodingType != EncodingType.HtmlForm)
							{
								throw new ArgumentOutOfRangeException("encodingType");
							}
							array2 = HtmlParameterEncoder.FormStringSpace;
						}
						else
						{
							array2 = HtmlParameterEncoder.QueryStringSpace;
						}
					}
					else
					{
						array2 = value[(int)b];
					}
					for (int j = 0; j < array2.Length; j++)
					{
						array[length++] = array2[j];
					}
				}
				else
				{
					array[length++] = (char)b;
				}
			}
			return new string(array, 0, length);
		}

		// Token: 0x06004DF1 RID: 19953 RVA: 0x0010E89C File Offset: 0x0010CA9C
		private static char[][] InitialiseSafeList()
		{
			char[][] result = SafeList.Generate(255, new SafeList.GenerateSafeValue(SafeList.PercentThenHexValueGenerator));
			SafeList.PunchSafeList(ref result, HtmlParameterEncoder.UrlParameterSafeList());
			return result;
		}

		// Token: 0x06004DF2 RID: 19954 RVA: 0x0010E8CD File Offset: 0x0010CACD
		private static IEnumerable UrlParameterSafeList()
		{
			yield return 45;
			yield return 46;
			int num;
			for (int i = 48; i <= 57; i = num + 1)
			{
				yield return i;
				num = i;
			}
			for (int j = 65; j <= 90; j = num + 1)
			{
				yield return j;
				num = j;
			}
			yield return 95;
			for (int k = 97; k <= 122; k = num + 1)
			{
				yield return k;
				num = k;
			}
			yield return 126;
			yield break;
		}

		// Token: 0x06004DF3 RID: 19955 RVA: 0x0010E8D6 File Offset: 0x0010CAD6
		internal static string UrlPathEncode(string s, Encoding encoding)
		{
			return HtmlParameterEncoder.FormQueryEncode(s, encoding, EncodingType.QueryString, HtmlParameterEncoder.pathCharacterValuesLazy);
		}

		// Token: 0x06004DF4 RID: 19956 RVA: 0x0010E8E8 File Offset: 0x0010CAE8
		private static char[][] InitialisePathSafeList()
		{
			char[][] result = SafeList.Generate(255, new SafeList.GenerateSafeValue(SafeList.PercentThenHexValueGenerator));
			SafeList.PunchSafeList(ref result, HtmlParameterEncoder.UrlPathSafeList());
			return result;
		}

		// Token: 0x06004DF5 RID: 19957 RVA: 0x0010E919 File Offset: 0x0010CB19
		private static IEnumerable UrlPathSafeList()
		{
			foreach (object obj in HtmlParameterEncoder.UrlParameterSafeList())
			{
				yield return obj;
			}
			IEnumerator enumerator = null;
			yield return 35;
			yield return 37;
			yield return 47;
			yield return 92;
			yield return 40;
			yield return 41;
			yield break;
			yield break;
		}

		// Token: 0x04002A3A RID: 10810
		private static readonly char[] QueryStringSpace = "%20".ToCharArray();

		// Token: 0x04002A3B RID: 10811
		private static readonly char[] FormStringSpace = "+".ToCharArray();

		// Token: 0x04002A3C RID: 10812
		private static Lazy<char[][]> characterValuesLazy = new Lazy<char[][]>(new Func<char[][]>(HtmlParameterEncoder.InitialiseSafeList));

		// Token: 0x04002A3D RID: 10813
		private static Lazy<char[][]> pathCharacterValuesLazy = new Lazy<char[][]>(new Func<char[][]>(HtmlParameterEncoder.InitialisePathSafeList));
	}
}
