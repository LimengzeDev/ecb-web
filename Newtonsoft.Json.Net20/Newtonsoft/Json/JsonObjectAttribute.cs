using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000022 RID: 34
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonObjectAttribute : JsonContainerAttribute
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600018C RID: 396 RVA: 0x000073DC File Offset: 0x000055DC
		// (set) Token: 0x0600018D RID: 397 RVA: 0x000073E4 File Offset: 0x000055E4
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

		// Token: 0x0600018E RID: 398 RVA: 0x000073F0 File Offset: 0x000055F0
		public JsonObjectAttribute()
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000073F8 File Offset: 0x000055F8
		public JsonObjectAttribute(MemberSerialization memberSerialization)
		{
			this.MemberSerialization = memberSerialization;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00007408 File Offset: 0x00005608
		public JsonObjectAttribute(string id) : base(id)
		{
		}

		// Token: 0x0400005D RID: 93
		private MemberSerialization _memberSerialization;
	}
}
