using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000217 RID: 535
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class _CustomXMLPartEvents_SinkHelper : _CustomXMLPartEvents
	{
		// Token: 0x060011E0 RID: 4576 RVA: 0x0000406C File Offset: 0x0000306C
		public void NodeAfterInsert(CustomXMLNode A_1, bool A_2)
		{
			if (this.m_NodeAfterInsertDelegate != null)
			{
				this.m_NodeAfterInsertDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x000040A0 File Offset: 0x000030A0
		public void NodeAfterDelete(CustomXMLNode A_1, CustomXMLNode A_2, CustomXMLNode A_3, bool A_4)
		{
			if (this.m_NodeAfterDeleteDelegate != null)
			{
				this.m_NodeAfterDeleteDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x000040DC File Offset: 0x000030DC
		public void NodeAfterReplace(CustomXMLNode A_1, CustomXMLNode A_2, bool A_3)
		{
			if (this.m_NodeAfterReplaceDelegate != null)
			{
				this.m_NodeAfterReplaceDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00004114 File Offset: 0x00003114
		internal _CustomXMLPartEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_NodeAfterInsertDelegate = null;
			this.m_NodeAfterDeleteDelegate = null;
			this.m_NodeAfterReplaceDelegate = null;
		}

		// Token: 0x04000B81 RID: 2945
		public _CustomXMLPartEvents_NodeAfterInsertEventHandler m_NodeAfterInsertDelegate;

		// Token: 0x04000B82 RID: 2946
		public _CustomXMLPartEvents_NodeAfterDeleteEventHandler m_NodeAfterDeleteDelegate;

		// Token: 0x04000B83 RID: 2947
		public _CustomXMLPartEvents_NodeAfterReplaceEventHandler m_NodeAfterReplaceDelegate;

		// Token: 0x04000B84 RID: 2948
		public int m_dwCookie;
	}
}
