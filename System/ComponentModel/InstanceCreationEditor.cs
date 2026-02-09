using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200056B RID: 1387
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class InstanceCreationEditor
	{
		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060033AF RID: 13231 RVA: 0x000E35BC File Offset: 0x000E17BC
		public virtual string Text
		{
			get
			{
				return SR.GetString("InstanceCreationEditorDefaultText");
			}
		}

		// Token: 0x060033B0 RID: 13232
		public abstract object CreateInstance(ITypeDescriptorContext context, Type instanceType);
	}
}
