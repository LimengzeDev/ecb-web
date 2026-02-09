using System;

namespace System.Web.UI
{
	// Token: 0x0200025B RID: 603
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ConstructorNeedsTagAttribute : Attribute
	{
		// Token: 0x06001BB0 RID: 7088 RVA: 0x00049940 File Offset: 0x00047B40
		public ConstructorNeedsTagAttribute()
		{
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x000573C4 File Offset: 0x000555C4
		public ConstructorNeedsTagAttribute(bool needsTag)
		{
			this.needsTag = needsTag;
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x000573D3 File Offset: 0x000555D3
		public bool NeedsTag
		{
			get
			{
				return this.needsTag;
			}
		}

		// Token: 0x040018D1 RID: 6353
		private bool needsTag;
	}
}
