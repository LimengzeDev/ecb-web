using System;
using System.ComponentModel;

namespace System.Configuration.Install
{
	// Token: 0x0200000B RID: 11
	public abstract class ComponentInstaller : Installer
	{
		// Token: 0x06000040 RID: 64
		public abstract void CopyFromComponent(IComponent component);

		// Token: 0x06000041 RID: 65 RVA: 0x000036AE File Offset: 0x000018AE
		public virtual bool IsEquivalentInstaller(ComponentInstaller otherInstaller)
		{
			return false;
		}
	}
}
