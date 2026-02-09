using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000606 RID: 1542
	public interface IDesignerLoaderHost : IDesignerHost, IServiceContainer, IServiceProvider
	{
		// Token: 0x0600389F RID: 14495
		void EndLoad(string baseClassName, bool successful, ICollection errorCollection);

		// Token: 0x060038A0 RID: 14496
		void Reload();
	}
}
