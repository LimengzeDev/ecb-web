using System;
using System.Collections;
using System.Text;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000617 RID: 1559
	internal static class CssEncoder
	{
		// Token: 0x06004DE9 RID: 19945 RVA: 0x0010E6C0 File Offset: 0x0010C8C0
		internal static string Encode(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return input;
			}
			char[][] value = CssEncoder.characterValuesLazy.Value;
			StringBuilder outputStringBuilder = EncoderUtil.GetOutputStringBuilder(input.Length, 7);
			Utf16StringReader utf16StringReader = new Utf16StringReader(input);
			for (;;)
			{
				int num = utf16StringReader.ReadNextScalarValue();
				if (num < 0)
				{
					break;
				}
				if (num >= value.Length)
				{
					char[] value2 = SafeList.SlashThenSixDigitHexValueGenerator(num);
					outputStringBuilder.Append(value2);
				}
				else if (value[num] != null)
				{
					char[] value3 = value[num];
					outputStringBuilder.Append(value3);
				}
				else
				{
					outputStringBuilder.Append((char)num);
				}
			}
			return outputStringBuilder.ToString();
		}

		// Token: 0x06004DEA RID: 19946 RVA: 0x0010E744 File Offset: 0x0010C944
		private static char[][] InitialiseSafeList()
		{
			char[][] result = SafeList.Generate(255, new SafeList.GenerateSafeValue(SafeList.SlashThenSixDigitHexValueGenerator));
			SafeList.PunchSafeList(ref result, CssEncoder.CssSafeList());
			return result;
		}

		// Token: 0x06004DEB RID: 19947 RVA: 0x0010E775 File Offset: 0x0010C975
		private static IEnumerable CssSafeList()
		{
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
			for (int k = 97; k <= 122; k = num + 1)
			{
				yield return k;
				num = k;
			}
			yield break;
		}

		// Token: 0x04002A36 RID: 10806
		private static Lazy<char[][]> characterValuesLazy = new Lazy<char[][]>(new Func<char[][]>(CssEncoder.InitialiseSafeList));
	}
}
