using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000215 RID: 533
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class _CommandBarComboBoxEvents_SinkHelper : _CommandBarComboBoxEvents
	{
		// Token: 0x060011D8 RID: 4568 RVA: 0x00003C4C File Offset: 0x00002C4C
		public void Change(CommandBarComboBox A_1)
		{
			if (this.m_ChangeDelegate != null)
			{
				this.m_ChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00003C7C File Offset: 0x00002C7C
		internal _CommandBarComboBoxEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_ChangeDelegate = null;
		}

		// Token: 0x04000B7C RID: 2940
		public _CommandBarComboBoxEvents_ChangeEventHandler m_ChangeDelegate;

		// Token: 0x04000B7D RID: 2941
		public int m_dwCookie;
	}
}
