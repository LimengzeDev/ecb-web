using System;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A6 RID: 1190
	internal abstract class Com2ExtendedBrowsingHandler
	{
		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x0600506B RID: 20587
		public abstract Type Interface { get; }

		// Token: 0x0600506C RID: 20588 RVA: 0x0014D1FD File Offset: 0x0014B3FD
		public virtual void SetupPropertyHandlers(Com2PropertyDescriptor propDesc)
		{
			this.SetupPropertyHandlers(new Com2PropertyDescriptor[]
			{
				propDesc
			});
		}

		// Token: 0x0600506D RID: 20589
		public abstract void SetupPropertyHandlers(Com2PropertyDescriptor[] propDesc);
	}
}
