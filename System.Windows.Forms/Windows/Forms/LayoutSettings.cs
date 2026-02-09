using System;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200043A RID: 1082
	public abstract class LayoutSettings
	{
		// Token: 0x06004B54 RID: 19284 RVA: 0x000027DB File Offset: 0x000009DB
		protected LayoutSettings()
		{
		}

		// Token: 0x06004B55 RID: 19285 RVA: 0x00136B4D File Offset: 0x00134D4D
		internal LayoutSettings(IArrangedElement owner)
		{
			this._owner = owner;
		}

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06004B56 RID: 19286 RVA: 0x0000DE8C File Offset: 0x0000C08C
		public virtual LayoutEngine LayoutEngine
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x06004B57 RID: 19287 RVA: 0x00136B5C File Offset: 0x00134D5C
		internal IArrangedElement Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x04002789 RID: 10121
		private IArrangedElement _owner;
	}
}
