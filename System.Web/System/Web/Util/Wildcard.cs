using System;
using System.Text.RegularExpressions;

namespace System.Web.Util
{
	// Token: 0x0200022C RID: 556
	internal class Wildcard
	{
		// Token: 0x06001A79 RID: 6777 RVA: 0x0005337C File Offset: 0x0005157C
		internal Wildcard(string pattern, bool caseInsensitive)
		{
			this._pattern = pattern;
			this._caseInsensitive = caseInsensitive;
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x00053394 File Offset: 0x00051594
		internal bool IsMatch(string input)
		{
			this.EnsureRegex();
			return this._regex.IsMatch(input);
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x000533B5 File Offset: 0x000515B5
		protected void EnsureRegex()
		{
			if (this._regex != null)
			{
				return;
			}
			this._regex = this.RegexFromWildcard(this._pattern, this._caseInsensitive);
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x000533D8 File Offset: 0x000515D8
		protected virtual Regex RegexFromWildcard(string pattern, bool caseInsensitive)
		{
			RegexOptions regexOptions;
			if (pattern.Length > 0 && pattern[0] == '*')
			{
				regexOptions = (RegexOptions.Singleline | RegexOptions.RightToLeft);
			}
			else
			{
				regexOptions = RegexOptions.Singleline;
			}
			if (caseInsensitive)
			{
				regexOptions |= (RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			}
			pattern = Wildcard.metaRegex.Replace(pattern, "\\$0");
			pattern = Wildcard.questRegex.Replace(pattern, ".");
			pattern = Wildcard.starRegex.Replace(pattern, ".*");
			pattern = Wildcard.commaRegex.Replace(pattern, "\\z|\\A");
			return new Regex("\\A" + pattern + "\\z", regexOptions);
		}

		// Token: 0x04001838 RID: 6200
		internal string _pattern;

		// Token: 0x04001839 RID: 6201
		internal bool _caseInsensitive;

		// Token: 0x0400183A RID: 6202
		internal Regex _regex;

		// Token: 0x0400183B RID: 6203
		protected static Regex metaRegex = new Regex("[\\+\\{\\\\\\[\\|\\(\\)\\.\\^\\$]");

		// Token: 0x0400183C RID: 6204
		protected static Regex questRegex = new Regex("\\?");

		// Token: 0x0400183D RID: 6205
		protected static Regex starRegex = new Regex("\\*");

		// Token: 0x0400183E RID: 6206
		protected static Regex commaRegex = new Regex(",");

		// Token: 0x0400183F RID: 6207
		protected static Regex slashRegex = new Regex("(?=/)");

		// Token: 0x04001840 RID: 6208
		protected static Regex backslashRegex = new Regex("(?=[\\\\:])");
	}
}
