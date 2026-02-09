using System;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000A4 RID: 164
	public sealed class HttpModuleCollection : NameObjectCollectionBase
	{
		// Token: 0x06000A55 RID: 2645 RVA: 0x00016B6C File Offset: 0x00014D6C
		internal HttpModuleCollection() : base(Misc.CaseInsensitiveInvariantKeyComparer)
		{
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00017DF8 File Offset: 0x00015FF8
		public void CopyTo(Array dest, int index)
		{
			if (this._all == null)
			{
				int count = this.Count;
				this._all = new IHttpModule[count];
				for (int i = 0; i < count; i++)
				{
					this._all[i] = this.Get(i);
				}
			}
			if (this._all != null)
			{
				this._all.CopyTo(dest, index);
			}
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00017E50 File Offset: 0x00016050
		internal void AddModule(string name, IHttpModule m)
		{
			this._all = null;
			this._allKeys = null;
			base.BaseAdd(name, m);
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x00017E68 File Offset: 0x00016068
		internal void AppendCollection(HttpModuleCollection other)
		{
			for (int i = 0; i < other.Count; i++)
			{
				this.AddModule(other.BaseGetKey(i), other.Get(i));
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00017E9A File Offset: 0x0001609A
		public IHttpModule Get(string name)
		{
			return (IHttpModule)base.BaseGet(name);
		}

		// Token: 0x170003F9 RID: 1017
		public IHttpModule this[string name]
		{
			get
			{
				return this.Get(name);
			}
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00017EB1 File Offset: 0x000160B1
		public IHttpModule Get(int index)
		{
			return (IHttpModule)base.BaseGet(index);
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x000167F9 File Offset: 0x000149F9
		public string GetKey(int index)
		{
			return base.BaseGetKey(index);
		}

		// Token: 0x170003FA RID: 1018
		public IHttpModule this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00017EC8 File Offset: 0x000160C8
		public string[] AllKeys
		{
			get
			{
				if (this._allKeys == null)
				{
					this._allKeys = base.BaseGetAllKeys();
				}
				return this._allKeys;
			}
		}

		// Token: 0x040003C6 RID: 966
		private IHttpModule[] _all;

		// Token: 0x040003C7 RID: 967
		private string[] _allKeys;
	}
}
