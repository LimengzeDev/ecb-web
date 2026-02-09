using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000211 RID: 529
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class IMsoEnvelopeVBEvents_SinkHelper : IMsoEnvelopeVBEvents
	{
		// Token: 0x060011C2 RID: 4546 RVA: 0x00003064 File Offset: 0x00002064
		public void EnvelopeShow()
		{
			if (this.m_EnvelopeShowDelegate != null)
			{
				this.m_EnvelopeShowDelegate();
				return;
			}
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x00003090 File Offset: 0x00002090
		public void EnvelopeHide()
		{
			if (this.m_EnvelopeHideDelegate != null)
			{
				this.m_EnvelopeHideDelegate();
				return;
			}
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x000030BC File Offset: 0x000020BC
		internal IMsoEnvelopeVBEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_EnvelopeShowDelegate = null;
			this.m_EnvelopeHideDelegate = null;
		}

		// Token: 0x04000B70 RID: 2928
		public IMsoEnvelopeVBEvents_EnvelopeShowEventHandler m_EnvelopeShowDelegate;

		// Token: 0x04000B71 RID: 2929
		public IMsoEnvelopeVBEvents_EnvelopeHideEventHandler m_EnvelopeHideDelegate;

		// Token: 0x04000B72 RID: 2930
		public int m_dwCookie;
	}
}
