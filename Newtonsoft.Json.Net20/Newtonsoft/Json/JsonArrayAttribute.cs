using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200001F RID: 31
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonArrayAttribute : JsonContainerAttribute
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00007324 File Offset: 0x00005524
		// (set) Token: 0x06000185 RID: 389 RVA: 0x0000732C File Offset: 0x0000552C
		public bool AllowNullItems
		{
			get
			{
				return this._allowNullItems;
			}
			set
			{
				this._allowNullItems = value;
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00007338 File Offset: 0x00005538
		public JsonArrayAttribute()
		{
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00007340 File Offset: 0x00005540
		public JsonArrayAttribute(bool allowNullItems)
		{
			this._allowNullItems = allowNullItems;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00007350 File Offset: 0x00005550
		public JsonArrayAttribute(string id) : base(id)
		{
		}

		// Token: 0x04000058 RID: 88
		private bool _allowNullItems;
	}
}
