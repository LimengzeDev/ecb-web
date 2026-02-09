using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000311 RID: 785
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class DocEvents_SinkHelper : DocEvents
	{
		// Token: 0x06003EC0 RID: 16064 RVA: 0x00002050 File Offset: 0x00001050
		public void PivotTableUpdate(PivotTable A_1)
		{
			if (this.m_PivotTableUpdateDelegate != null)
			{
				this.m_PivotTableUpdateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x00002080 File Offset: 0x00001080
		public void FollowHyperlink(Hyperlink A_1)
		{
			if (this.m_FollowHyperlinkDelegate != null)
			{
				this.m_FollowHyperlinkDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x000020B0 File Offset: 0x000010B0
		public void Change(Range A_1)
		{
			if (this.m_ChangeDelegate != null)
			{
				this.m_ChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x000020E0 File Offset: 0x000010E0
		public void Calculate()
		{
			if (this.m_CalculateDelegate != null)
			{
				this.m_CalculateDelegate();
				return;
			}
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x0000210C File Offset: 0x0000110C
		public void Deactivate()
		{
			if (this.m_DeactivateDelegate != null)
			{
				this.m_DeactivateDelegate();
				return;
			}
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x00002138 File Offset: 0x00001138
		public void Activate()
		{
			if (this.m_ActivateDelegate != null)
			{
				this.m_ActivateDelegate();
				return;
			}
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x00002164 File Offset: 0x00001164
		public void BeforeRightClick(Range A_1, ref bool A_2)
		{
			if (this.m_BeforeRightClickDelegate != null)
			{
				this.m_BeforeRightClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x00002198 File Offset: 0x00001198
		public void BeforeDoubleClick(Range A_1, ref bool A_2)
		{
			if (this.m_BeforeDoubleClickDelegate != null)
			{
				this.m_BeforeDoubleClickDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x000021CC File Offset: 0x000011CC
		public void SelectionChange(Range A_1)
		{
			if (this.m_SelectionChangeDelegate != null)
			{
				this.m_SelectionChangeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x000021FC File Offset: 0x000011FC
		internal DocEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_PivotTableUpdateDelegate = null;
			this.m_FollowHyperlinkDelegate = null;
			this.m_ChangeDelegate = null;
			this.m_CalculateDelegate = null;
			this.m_DeactivateDelegate = null;
			this.m_ActivateDelegate = null;
			this.m_BeforeRightClickDelegate = null;
			this.m_BeforeDoubleClickDelegate = null;
			this.m_SelectionChangeDelegate = null;
		}

		// Token: 0x040006CC RID: 1740
		public DocEvents_PivotTableUpdateEventHandler m_PivotTableUpdateDelegate;

		// Token: 0x040006CD RID: 1741
		public DocEvents_FollowHyperlinkEventHandler m_FollowHyperlinkDelegate;

		// Token: 0x040006CE RID: 1742
		public DocEvents_ChangeEventHandler m_ChangeDelegate;

		// Token: 0x040006CF RID: 1743
		public DocEvents_CalculateEventHandler m_CalculateDelegate;

		// Token: 0x040006D0 RID: 1744
		public DocEvents_DeactivateEventHandler m_DeactivateDelegate;

		// Token: 0x040006D1 RID: 1745
		public DocEvents_ActivateEventHandler m_ActivateDelegate;

		// Token: 0x040006D2 RID: 1746
		public DocEvents_BeforeRightClickEventHandler m_BeforeRightClickDelegate;

		// Token: 0x040006D3 RID: 1747
		public DocEvents_BeforeDoubleClickEventHandler m_BeforeDoubleClickDelegate;

		// Token: 0x040006D4 RID: 1748
		public DocEvents_SelectionChangeEventHandler m_SelectionChangeDelegate;

		// Token: 0x040006D5 RID: 1749
		public int m_dwCookie;
	}
}
