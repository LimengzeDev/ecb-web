using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200004E RID: 78
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonObjectAttribute : JsonContainerAttribute
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000B2AC File Offset: 0x000094AC
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000B2B4 File Offset: 0x000094B4
		public MemberSerialization MemberSerialization
		{
			get
			{
				return this._memberSerialization;
			}
			set
			{
				this._memberSerialization = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000B2C0 File Offset: 0x000094C0
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000B2E6 File Offset: 0x000094E6
		public Required ItemRequired
		{
			get
			{
				Required? itemRequired = this._itemRequired;
				if (itemRequired == null)
				{
					return Required.Default;
				}
				return itemRequired.GetValueOrDefault();
			}
			set
			{
				this._itemRequired = new Required?(value);
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000B2F4 File Offset: 0x000094F4
		public JsonObjectAttribute()
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000B2FC File Offset: 0x000094FC
		public JsonObjectAttribute(MemberSerialization memberSerialization)
		{
			this.MemberSerialization = memberSerialization;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000B30B File Offset: 0x0000950B
		public JsonObjectAttribute(string id) : base(id)
		{
		}

		// Token: 0x040000F8 RID: 248
		private MemberSerialization _memberSerialization;

		// Token: 0x040000F9 RID: 249
		internal Required? _itemRequired;
	}
}
