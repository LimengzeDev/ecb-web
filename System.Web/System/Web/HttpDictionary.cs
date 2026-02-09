using System;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x02000097 RID: 151
	internal class HttpDictionary : NameObjectCollectionBase
	{
		// Token: 0x060009C9 RID: 2505 RVA: 0x00016B6C File Offset: 0x00014D6C
		internal HttpDictionary() : base(Misc.CaseInsensitiveInvariantKeyComparer)
		{
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00016B79 File Offset: 0x00014D79
		internal int Size
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00016B81 File Offset: 0x00014D81
		internal object GetValue(string key)
		{
			return base.BaseGet(key);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00016B8A File Offset: 0x00014D8A
		internal void SetValue(string key, object value)
		{
			base.BaseSet(key, value);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00016B94 File Offset: 0x00014D94
		internal object GetValue(int index)
		{
			return base.BaseGet(index);
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x000167F9 File Offset: 0x000149F9
		internal string GetKey(int index)
		{
			return base.BaseGetKey(index);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00016B9D File Offset: 0x00014D9D
		internal string[] GetAllKeys()
		{
			return base.BaseGetAllKeys();
		}
	}
}
