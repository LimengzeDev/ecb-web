using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200005F RID: 95
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _dispCommandBarControlEvents_SinkHelper : _dispCommandBarControlEvents
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x00002C40 File Offset: 0x00001C40
		public void Click(object A_1, ref bool A_2, ref bool A_3)
		{
			if (this.m_ClickDelegate != null)
			{
				this.m_ClickDelegate(A_1, ref A_2, ref A_3);
				return;
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00002C78 File Offset: 0x00001C78
		internal _dispCommandBarControlEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ClickDelegate = null;
		}

		// Token: 0x04000049 RID: 73
		public _dispCommandBarControlEvents_ClickEventHandler m_ClickDelegate;

		// Token: 0x0400004A RID: 74
		public int m_dwCookie;
	}
}
