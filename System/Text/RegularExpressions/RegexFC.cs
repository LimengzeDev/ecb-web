using System;
using System.Globalization;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000694 RID: 1684
	internal sealed class RegexFC
	{
		// Token: 0x06003EAC RID: 16044 RVA: 0x001049A0 File Offset: 0x00102BA0
		internal RegexFC(bool nullable)
		{
			this._cc = new RegexCharClass();
			this._nullable = nullable;
		}

		// Token: 0x06003EAD RID: 16045 RVA: 0x001049BC File Offset: 0x00102BBC
		internal RegexFC(char ch, bool not, bool nullable, bool caseInsensitive)
		{
			this._cc = new RegexCharClass();
			if (not)
			{
				if (ch > '\0')
				{
					this._cc.AddRange('\0', ch - '\u0001');
				}
				if (ch < '￿')
				{
					this._cc.AddRange(ch + '\u0001', char.MaxValue);
				}
			}
			else
			{
				this._cc.AddRange(ch, ch);
			}
			this._caseInsensitive = caseInsensitive;
			this._nullable = nullable;
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x00104A2B File Offset: 0x00102C2B
		internal RegexFC(string charClass, bool nullable, bool caseInsensitive)
		{
			this._cc = RegexCharClass.Parse(charClass);
			this._nullable = nullable;
			this._caseInsensitive = caseInsensitive;
		}

		// Token: 0x06003EAF RID: 16047 RVA: 0x00104A50 File Offset: 0x00102C50
		internal bool AddFC(RegexFC fc, bool concatenate)
		{
			if (!this._cc.CanMerge || !fc._cc.CanMerge)
			{
				return false;
			}
			if (concatenate)
			{
				if (!this._nullable)
				{
					return true;
				}
				if (!fc._nullable)
				{
					this._nullable = false;
				}
			}
			else if (fc._nullable)
			{
				this._nullable = true;
			}
			this._caseInsensitive |= fc._caseInsensitive;
			this._cc.AddCharClass(fc._cc);
			return true;
		}

		// Token: 0x06003EB0 RID: 16048 RVA: 0x00104ACB File Offset: 0x00102CCB
		internal string GetFirstChars(CultureInfo culture)
		{
			if (this._caseInsensitive)
			{
				this._cc.AddLowercase(culture);
			}
			return this._cc.ToStringClass();
		}

		// Token: 0x06003EB1 RID: 16049 RVA: 0x00104AEC File Offset: 0x00102CEC
		internal bool IsCaseInsensitive()
		{
			return this._caseInsensitive;
		}

		// Token: 0x04002DB1 RID: 11697
		internal RegexCharClass _cc;

		// Token: 0x04002DB2 RID: 11698
		internal bool _nullable;

		// Token: 0x04002DB3 RID: 11699
		internal bool _caseInsensitive;
	}
}
