using System;
using System.Collections;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000697 RID: 1687
	[__DynamicallyInvokable]
	[Serializable]
	public class GroupCollection : ICollection, IEnumerable
	{
		// Token: 0x06003EBD RID: 16061 RVA: 0x00104BED File Offset: 0x00102DED
		internal GroupCollection(Match match, Hashtable caps)
		{
			this._match = match;
			this._captureMap = caps;
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06003EBE RID: 16062 RVA: 0x00104C03 File Offset: 0x00102E03
		public object SyncRoot
		{
			get
			{
				return this._match;
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06003EBF RID: 16063 RVA: 0x00104C0B File Offset: 0x00102E0B
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06003EC0 RID: 16064 RVA: 0x00104C0E File Offset: 0x00102E0E
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x00104C11 File Offset: 0x00102E11
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this._match._matchcount.Length;
			}
		}

		// Token: 0x17000EBF RID: 3775
		[__DynamicallyInvokable]
		public Group this[int groupnum]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetGroup(groupnum);
			}
		}

		// Token: 0x17000EC0 RID: 3776
		[__DynamicallyInvokable]
		public Group this[string groupname]
		{
			[__DynamicallyInvokable]
			get
			{
				if (this._match._regex == null)
				{
					return Group._emptygroup;
				}
				return this.GetGroup(this._match._regex.GroupNumberFromName(groupname));
			}
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x00104C58 File Offset: 0x00102E58
		internal Group GetGroup(int groupnum)
		{
			if (this._captureMap != null)
			{
				object obj = this._captureMap[groupnum];
				if (obj == null)
				{
					return Group._emptygroup;
				}
				return this.GetGroupImpl((int)obj);
			}
			else
			{
				if (groupnum >= this._match._matchcount.Length || groupnum < 0)
				{
					return Group._emptygroup;
				}
				return this.GetGroupImpl(groupnum);
			}
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x00104CB8 File Offset: 0x00102EB8
		internal Group GetGroupImpl(int groupnum)
		{
			if (groupnum == 0)
			{
				return this._match;
			}
			if (this._groups == null)
			{
				this._groups = new Group[this._match._matchcount.Length - 1];
				for (int i = 0; i < this._groups.Length; i++)
				{
					string name = this._match._regex.GroupNameFromNumber(i + 1);
					this._groups[i] = new Group(this._match._text, this._match._matches[i + 1], this._match._matchcount[i + 1], name);
				}
			}
			return this._groups[groupnum - 1];
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x00104D5C File Offset: 0x00102F5C
		public void CopyTo(Array array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = arrayIndex;
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], num);
				num++;
			}
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x00104D9C File Offset: 0x00102F9C
		[__DynamicallyInvokable]
		public IEnumerator GetEnumerator()
		{
			return new GroupEnumerator(this);
		}

		// Token: 0x04002DBC RID: 11708
		internal Match _match;

		// Token: 0x04002DBD RID: 11709
		internal Hashtable _captureMap;

		// Token: 0x04002DBE RID: 11710
		internal Group[] _groups;
	}
}
