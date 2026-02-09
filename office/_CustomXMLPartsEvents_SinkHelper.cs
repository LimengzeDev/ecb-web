using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200020D RID: 525
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _CustomXMLPartsEvents_SinkHelper : _CustomXMLPartsEvents
	{
		// Token: 0x060011AC RID: 4524 RVA: 0x00002474 File Offset: 0x00001474
		public void PartAfterAdd(CustomXMLPart A_1)
		{
			if (this.m_PartAfterAddDelegate != null)
			{
				this.m_PartAfterAddDelegate(A_1);
				return;
			}
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x000024A4 File Offset: 0x000014A4
		public void PartBeforeDelete(CustomXMLPart A_1)
		{
			if (this.m_PartBeforeDeleteDelegate != null)
			{
				this.m_PartBeforeDeleteDelegate(A_1);
				return;
			}
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x000024D4 File Offset: 0x000014D4
		public void PartAfterLoad(CustomXMLPart A_1)
		{
			if (this.m_PartAfterLoadDelegate != null)
			{
				this.m_PartAfterLoadDelegate(A_1);
				return;
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00002504 File Offset: 0x00001504
		internal _CustomXMLPartsEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_PartAfterAddDelegate = null;
			this.m_PartBeforeDeleteDelegate = null;
			this.m_PartAfterLoadDelegate = null;
		}

		// Token: 0x04000B64 RID: 2916
		public _CustomXMLPartsEvents_PartAfterAddEventHandler m_PartAfterAddDelegate;

		// Token: 0x04000B65 RID: 2917
		public _CustomXMLPartsEvents_PartBeforeDeleteEventHandler m_PartBeforeDeleteDelegate;

		// Token: 0x04000B66 RID: 2918
		public _CustomXMLPartsEvents_PartAfterLoadEventHandler m_PartAfterLoadDelegate;

		// Token: 0x04000B67 RID: 2919
		public int m_dwCookie;
	}
}
