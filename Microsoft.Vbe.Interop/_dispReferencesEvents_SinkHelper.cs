using System;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200005D RID: 93
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _dispReferencesEvents_SinkHelper : _dispReferencesEvents
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x00002648 File Offset: 0x00001648
		public void ItemAdded(Reference A_1)
		{
			if (this.m_ItemAddedDelegate != null)
			{
				this.m_ItemAddedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002678 File Offset: 0x00001678
		public void ItemRemoved(Reference A_1)
		{
			if (this.m_ItemRemovedDelegate != null)
			{
				this.m_ItemRemovedDelegate(A_1);
				return;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000026A8 File Offset: 0x000016A8
		internal _dispReferencesEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ItemAddedDelegate = null;
			this.m_ItemRemovedDelegate = null;
		}

		// Token: 0x04000043 RID: 67
		public _dispReferencesEvents_ItemAddedEventHandler m_ItemAddedDelegate;

		// Token: 0x04000044 RID: 68
		public _dispReferencesEvents_ItemRemovedEventHandler m_ItemRemovedDelegate;

		// Token: 0x04000045 RID: 69
		public int m_dwCookie;
	}
}
