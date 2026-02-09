using System;

namespace Newtonsoft.Json
{
	// Token: 0x0200001E RID: 30
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public abstract class JsonContainerAttribute : Attribute
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00007290 File Offset: 0x00005490
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00007298 File Offset: 0x00005498
		public string Id { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600017C RID: 380 RVA: 0x000072A4 File Offset: 0x000054A4
		// (set) Token: 0x0600017D RID: 381 RVA: 0x000072AC File Offset: 0x000054AC
		public string Title { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600017E RID: 382 RVA: 0x000072B8 File Offset: 0x000054B8
		// (set) Token: 0x0600017F RID: 383 RVA: 0x000072C0 File Offset: 0x000054C0
		public string Description { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000180 RID: 384 RVA: 0x000072CC File Offset: 0x000054CC
		// (set) Token: 0x06000181 RID: 385 RVA: 0x000072FC File Offset: 0x000054FC
		public bool IsReference
		{
			get
			{
				return this._isReference ?? false;
			}
			set
			{
				this._isReference = new bool?(value);
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000730C File Offset: 0x0000550C
		protected JsonContainerAttribute()
		{
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007314 File Offset: 0x00005514
		protected JsonContainerAttribute(string id)
		{
			this.Id = id;
		}

		// Token: 0x04000054 RID: 84
		internal bool? _isReference;
	}
}
