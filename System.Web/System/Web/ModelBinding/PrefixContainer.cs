using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000628 RID: 1576
	internal sealed class PrefixContainer
	{
		// Token: 0x06004ED4 RID: 20180 RVA: 0x00112268 File Offset: 0x00110468
		internal PrefixContainer(IEnumerable<string> values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			this._sortedValues = (from val in values
			where val != null
			select val).ToArray<string>();
			Array.Sort<string>(this._sortedValues, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06004ED5 RID: 20181 RVA: 0x001122C9 File Offset: 0x001104C9
		internal bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			if (prefix.Length == 0)
			{
				return this._sortedValues.Length != 0;
			}
			return Array.BinarySearch<string>(this._sortedValues, prefix, new PrefixContainer.PrefixComparer(prefix)) > -1;
		}

		// Token: 0x06004ED6 RID: 20182 RVA: 0x00112304 File Offset: 0x00110504
		internal static bool IsPrefixMatch(string prefix, string testString)
		{
			if (testString == null)
			{
				return false;
			}
			if (prefix.Length == 0)
			{
				return true;
			}
			if (prefix.Length > testString.Length)
			{
				return false;
			}
			if (!testString.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (testString.Length == prefix.Length)
			{
				return true;
			}
			char c = testString[prefix.Length];
			return c == '.' || c == '[';
		}

		// Token: 0x04002A4E RID: 10830
		private readonly string[] _sortedValues;

		// Token: 0x02000A16 RID: 2582
		private sealed class PrefixComparer : IComparer<string>
		{
			// Token: 0x06006DEA RID: 28138 RVA: 0x00188BAB File Offset: 0x00186DAB
			public PrefixComparer(string prefix)
			{
				this._prefix = prefix;
			}

			// Token: 0x06006DEB RID: 28139 RVA: 0x00188BBC File Offset: 0x00186DBC
			public int Compare(string x, string y)
			{
				string testString = (x == this._prefix) ? y : x;
				if (PrefixContainer.IsPrefixMatch(this._prefix, testString))
				{
					return 0;
				}
				return StringComparer.OrdinalIgnoreCase.Compare(x, y);
			}

			// Token: 0x04003A98 RID: 15000
			private string _prefix;
		}
	}
}
