using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200005B RID: 91
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _dispReferences_Events_SinkHelper : _dispReferences_Events
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00002050 File Offset: 0x00001050
		public void ItemAdded(Reference A_1)
		{
			if (this.m_ItemAddedDelegate != null)
			{
				this.m_ItemAddedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00002080 File Offset: 0x00001080
		public void ItemRemoved(Reference A_1)
		{
			if (this.m_ItemRemovedDelegate != null)
			{
				this.m_ItemRemovedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000020B0 File Offset: 0x000010B0
		internal _dispReferences_Events_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ItemAddedDelegate = null;
			this.m_ItemRemovedDelegate = null;
		}

		// Token: 0x0400003D RID: 61
		public _dispReferences_Events_ItemAddedEventHandler m_ItemAddedDelegate;

		// Token: 0x0400003E RID: 62
		public _dispReferences_Events_ItemRemovedEventHandler m_ItemRemovedDelegate;

		// Token: 0x0400003F RID: 63
		public int m_dwCookie;
	}
}
