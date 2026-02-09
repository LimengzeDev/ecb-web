using System;

namespace System.Web.UI
{
	// Token: 0x0200024E RID: 590
	public abstract class BuilderPropertyEntry : PropertyEntry
	{
		// Token: 0x06001B3A RID: 6970 RVA: 0x00055117 File Offset: 0x00053317
		internal BuilderPropertyEntry()
		{
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001B3B RID: 6971 RVA: 0x00055264 File Offset: 0x00053464
		// (set) Token: 0x06001B3C RID: 6972 RVA: 0x0005526C File Offset: 0x0005346C
		public ControlBuilder Builder
		{
			get
			{
				return this._builder;
			}
			set
			{
				this._builder = value;
			}
		}

		// Token: 0x0400188E RID: 6286
		private ControlBuilder _builder;
	}
}
