using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020005AD RID: 1453
	public abstract class WebPartTransformer
	{
		// Token: 0x06004995 RID: 18837 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public virtual Control CreateConfigurationControl()
		{
			return null;
		}

		// Token: 0x06004996 RID: 18838 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void LoadConfigurationState(object savedState)
		{
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x00002AA3 File Offset: 0x00000CA3
		protected internal virtual object SaveConfigurationState()
		{
			return null;
		}

		// Token: 0x06004998 RID: 18840
		public abstract object Transform(object providerData);
	}
}
