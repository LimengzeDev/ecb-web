using System;
using System.Text.RegularExpressions;

namespace System.Web.Util
{
	// Token: 0x0200022E RID: 558
	internal class WildcardUrl : WildcardPath
	{
		// Token: 0x06001A84 RID: 6788 RVA: 0x00053514 File Offset: 0x00051714
		internal WildcardUrl(string pattern, bool caseInsensitive) : base(pattern, caseInsensitive)
		{
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0005351E File Offset: 0x0005171E
		protected override string[] SplitDirs(string input)
		{
			return Wildcard.slashRegex.Split(input);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x0005352C File Offset: 0x0005172C
		protected override Regex RegexFromWildcard(string pattern, bool caseInsensitive)
		{
			RegexOptions regexOptions;
			if (pattern.Length > 0 && pattern[0] == '*')
			{
				regexOptions = RegexOptions.RightToLeft;
			}
			else
			{
				regexOptions = RegexOptions.None;
			}
			if (caseInsensitive)
			{
				regexOptions |= (RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			}
			pattern = Wildcard.metaRegex.Replace(pattern, "\\$0");
			pattern = Wildcard.questRegex.Replace(pattern, "[^/]");
			pattern = Wildcard.starRegex.Replace(pattern, "[^/]*");
			pattern = Wildcard.commaRegex.Replace(pattern, "\\z|\\A");
			return new Regex("\\A" + pattern + "\\z", regexOptions);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000535C0 File Offset: 0x000517C0
		protected override Regex SuffixFromWildcard(string pattern, bool caseInsensitive)
		{
			RegexOptions regexOptions = RegexOptions.RightToLeft;
			if (caseInsensitive)
			{
				regexOptions |= (RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			}
			pattern = Wildcard.metaRegex.Replace(pattern, "\\$0");
			pattern = Wildcard.questRegex.Replace(pattern, "[^/]");
			pattern = Wildcard.starRegex.Replace(pattern, "[^/]*");
			pattern = Wildcard.commaRegex.Replace(pattern, "\\z|(?:\\A|(?<=/))");
			return new Regex("(?:\\A|(?<=/))" + pattern + "\\z", regexOptions);
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x0005363C File Offset: 0x0005183C
		protected override Regex[][] DirsFromWildcard(string pattern)
		{
			string[] array = Wildcard.commaRegex.Split(pattern);
			Regex[][] array2 = new Regex[array.Length][];
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = Wildcard.slashRegex.Split(array[i]);
				Regex[] array4 = new Regex[array3.Length];
				if (array.Length == 1 && array3.Length == 1)
				{
					base.EnsureRegex();
					array4[0] = this._regex;
				}
				else
				{
					for (int j = 0; j < array3.Length; j++)
					{
						array4[j] = this.RegexFromWildcard(array3[j], this._caseInsensitive);
					}
				}
				array2[i] = array4;
			}
			return array2;
		}
	}
}
