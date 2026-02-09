using System;

namespace System.Collections.Specialized
{
	// Token: 0x020003B7 RID: 951
	[Serializable]
	internal class StringDictionaryWithComparer : StringDictionary
	{
		// Token: 0x060023D3 RID: 9171 RVA: 0x000A86A9 File Offset: 0x000A68A9
		public StringDictionaryWithComparer() : this(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x000A86B6 File Offset: 0x000A68B6
		public StringDictionaryWithComparer(IEqualityComparer comparer)
		{
			base.ReplaceHashtable(new Hashtable(comparer));
		}

		// Token: 0x17000911 RID: 2321
		public override string this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return (string)this.contents[key];
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this.contents[key] = value;
			}
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000A8708 File Offset: 0x000A6908
		public override void Add(string key, string value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Add(key, value);
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000A8725 File Offset: 0x000A6925
		public override bool ContainsKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this.contents.ContainsKey(key);
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x000A8741 File Offset: 0x000A6941
		public override void Remove(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Remove(key);
		}
	}
}
