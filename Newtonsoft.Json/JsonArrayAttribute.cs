using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200004B RID: 75
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonArrayAttribute : JsonContainerAttribute
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000B20C File Offset: 0x0000940C
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000B214 File Offset: 0x00009414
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

		// Token: 0x060002DB RID: 731 RVA: 0x0000B21D File Offset: 0x0000941D
		public JsonArrayAttribute()
		{
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000B225 File Offset: 0x00009425
		public JsonArrayAttribute(bool allowNullItems)
		{
			this._allowNullItems = allowNullItems;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000B234 File Offset: 0x00009434
		public JsonArrayAttribute(string id) : base(id)
		{
		}

		// Token: 0x040000F1 RID: 241
		private bool _allowNullItems;
	}
}
