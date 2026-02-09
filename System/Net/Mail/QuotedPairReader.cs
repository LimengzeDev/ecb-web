using System;
using System.Net.Mime;

namespace System.Net.Mail
{
	// Token: 0x02000274 RID: 628
	internal static class QuotedPairReader
	{
		// Token: 0x0600179F RID: 6047 RVA: 0x000786D0 File Offset: 0x000768D0
		internal static int CountQuotedChars(string data, int index, bool permitUnicodeEscaping)
		{
			if (index <= 0 || data[index - 1] != MailBnfHelper.Backslash)
			{
				return 0;
			}
			int num = QuotedPairReader.CountBackslashes(data, index - 1);
			if (num % 2 == 0)
			{
				return 0;
			}
			if (!permitUnicodeEscaping && (int)data[index] > MailBnfHelper.Ascii7bitMaxValue)
			{
				throw new FormatException(SR.GetString("MailHeaderFieldInvalidCharacter", new object[]
				{
					data[index]
				}));
			}
			return num + 1;
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x00078740 File Offset: 0x00076940
		private static int CountBackslashes(string data, int index)
		{
			int num = 0;
			do
			{
				num++;
				index--;
			}
			while (index >= 0 && data[index] == MailBnfHelper.Backslash);
			return num;
		}
	}
}
