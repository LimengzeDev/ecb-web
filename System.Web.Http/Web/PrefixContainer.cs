using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web
{
	// Token: 0x02000006 RID: 6
	internal class PrefixContainer
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002704 File Offset: 0x00000904
		internal PrefixContainer(ICollection<string> values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			this._originalValues = values;
			this._sortedValues = (from val in values
			where val != null
			select val).ToArray<string>();
			Array.Sort<string>(this._sortedValues, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000276A File Offset: 0x0000096A
		internal bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			if (prefix.Length == 0)
			{
				return this._sortedValues.Length > 0;
			}
			return Array.BinarySearch<string>(this._sortedValues, prefix, new PrefixContainer.PrefixComparer(prefix)) > -1;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000027A4 File Offset: 0x000009A4
		internal IDictionary<string, string> GetKeysFromPrefix(string prefix)
		{
			IDictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (string text in this._originalValues)
			{
				if (text != null && text.Length != prefix.Length)
				{
					if (prefix.Length == 0)
					{
						PrefixContainer.GetKeyFromEmptyPrefix(text, dictionary);
					}
					else if (text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
					{
						PrefixContainer.GetKeyFromNonEmptyPrefix(prefix, text, dictionary);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000282C File Offset: 0x00000A2C
		private static void GetKeyFromEmptyPrefix(string entry, IDictionary<string, string> results)
		{
			int num = entry.IndexOf('.');
			int num2 = entry.IndexOf('[');
			int num3 = -1;
			if (num == -1)
			{
				if (num2 != -1)
				{
					num3 = num2;
				}
			}
			else if (num2 == -1)
			{
				num3 = num;
			}
			else
			{
				num3 = Math.Min(num, num2);
			}
			string text = (num3 == -1) ? entry : entry.Substring(0, num3);
			results[text] = text;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002884 File Offset: 0x00000A84
		private static void GetKeyFromNonEmptyPrefix(string prefix, string entry, IDictionary<string, string> results)
		{
			int num = prefix.Length + 1;
			char c = entry[prefix.Length];
			string key;
			string value;
			if (c != '.')
			{
				if (c != '[')
				{
					return;
				}
				int num2 = entry.IndexOf(']', num);
				if (num2 == -1)
				{
					return;
				}
				key = entry.Substring(num, num2 - num);
				value = entry.Substring(0, num2 + 1);
			}
			else
			{
				int num3 = entry.IndexOf('.', num);
				if (num3 == -1)
				{
					num3 = entry.Length;
				}
				key = entry.Substring(num, num3 - num);
				value = entry.Substring(0, num3);
			}
			if (!results.ContainsKey(key))
			{
				results.Add(key, value);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002920 File Offset: 0x00000B20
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

		// Token: 0x04000002 RID: 2
		private readonly ICollection<string> _originalValues;

		// Token: 0x04000003 RID: 3
		private readonly string[] _sortedValues;

		// Token: 0x02000007 RID: 7
		private class PrefixComparer : IComparer<string>
		{
			// Token: 0x06000025 RID: 37 RVA: 0x00002982 File Offset: 0x00000B82
			public PrefixComparer(string prefix)
			{
				this._prefix = prefix;
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00002994 File Offset: 0x00000B94
			public int Compare(string x, string y)
			{
				string testString = object.ReferenceEquals(x, this._prefix) ? y : x;
				if (PrefixContainer.IsPrefixMatch(this._prefix, testString))
				{
					return 0;
				}
				return StringComparer.OrdinalIgnoreCase.Compare(x, y);
			}

			// Token: 0x04000005 RID: 5
			private string _prefix;
		}
	}
}
