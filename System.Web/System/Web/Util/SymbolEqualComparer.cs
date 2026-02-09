using System;
using System.Collections;
using System.Globalization;

namespace System.Web.Util
{
	// Token: 0x02000222 RID: 546
	internal class SymbolEqualComparer : IComparer
	{
		// Token: 0x06001A3B RID: 6715 RVA: 0x000031C1 File Offset: 0x000013C1
		internal SymbolEqualComparer()
		{
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x000522E0 File Offset: 0x000504E0
		int IComparer.Compare(object keyLeft, object keyRight)
		{
			string text = keyLeft as string;
			string text2 = keyRight as string;
			if (text == null)
			{
				throw new ArgumentNullException("keyLeft");
			}
			if (text2 == null)
			{
				throw new ArgumentNullException("keyRight");
			}
			int length = text.Length;
			int length2 = text2.Length;
			if (length != length2)
			{
				return 1;
			}
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				char c2 = text2[i];
				if (c != c2)
				{
					UnicodeCategory unicodeCategory = char.GetUnicodeCategory(c);
					UnicodeCategory unicodeCategory2 = char.GetUnicodeCategory(c2);
					if (unicodeCategory == UnicodeCategory.UppercaseLetter && unicodeCategory2 == UnicodeCategory.LowercaseLetter)
					{
						if (char.ToLower(c, CultureInfo.InvariantCulture) == c2)
						{
							goto IL_A5;
						}
					}
					else if (unicodeCategory2 == UnicodeCategory.UppercaseLetter && unicodeCategory == UnicodeCategory.LowercaseLetter && char.ToLower(c2, CultureInfo.InvariantCulture) == c)
					{
						goto IL_A5;
					}
					return 1;
				}
				IL_A5:;
			}
			return 0;
		}

		// Token: 0x04001815 RID: 6165
		internal static readonly IComparer Default = new SymbolEqualComparer();
	}
}
