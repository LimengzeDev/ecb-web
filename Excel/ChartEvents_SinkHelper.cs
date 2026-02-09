using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000317 RID: 791
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class ChartEvents_SinkHelper : ChartEvents
	{
		// Token: 0x06003F47 RID: 16199 RVA: 0x00006F2C File Offset: 0x00005F2C
		public void Calculate()
		{
			if (this.m_CalculateDelegate != null)
			{
				this.m_CalculateDelegate();
				return;
			}
		}

		// Token: 0x06003F48 RID: 16200 RVA: 0x00006F58 File Offset: 0x00005F58
		public void SeriesChange(int A_1, int A_2)
		{
			if (this.m_SeriesChangeDelegate != null)
			{
				this.m_SeriesChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003F49 RID: 16201 RVA: 0x00006F8C File Offset: 0x00005F8C
		public void Select(int A_1, int A_2, int A_3)
		{
			if (this.m_SelectDelegate != null)
			{
				this.m_SelectDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x06003F4A RID: 16202 RVA: 0x00006FC4 File Offset: 0x00005FC4
		public void BeforeDoubleClick(int A_1, int A_2, int A_3, ref bool A_4)
		{
			if (this.m_BeforeDoubleClickDelegate != null)
			{
				this.m_BeforeDoubleClickDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06003F4B RID: 16203 RVA: 0x00007000 File Offset: 0x00006000
		public void DragOver()
		{
			if (this.m_DragOverDelegate != null)
			{
				this.m_DragOverDelegate();
				return;
			}
		}

		// Token: 0x06003F4C RID: 16204 RVA: 0x0000702C File Offset: 0x0000602C
		public void DragPlot()
		{
			if (this.m_DragPlotDelegate != null)
			{
				this.m_DragPlotDelegate();
				return;
			}
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x00007058 File Offset: 0x00006058
		public void BeforeRightClick(ref bool A_1)
		{
			if (this.m_BeforeRightClickDelegate != null)
			{
				this.m_BeforeRightClickDelegate(ref A_1);
				return;
			}
		}

		// Token: 0x06003F4E RID: 16206 RVA: 0x00007088 File Offset: 0x00006088
		public void MouseMove(int A_1, int A_2, int A_3, int A_4)
		{
			if (this.m_MouseMoveDelegate != null)
			{
				this.m_MouseMoveDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06003F4F RID: 16207 RVA: 0x000070C4 File Offset: 0x000060C4
		public void MouseUp(int A_1, int A_2, int A_3, int A_4)
		{
			if (this.m_MouseUpDelegate != null)
			{
				this.m_MouseUpDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06003F50 RID: 16208 RVA: 0x00007100 File Offset: 0x00006100
		public void MouseDown(int A_1, int A_2, int A_3, int A_4)
		{
			if (this.m_MouseDownDelegate != null)
			{
				this.m_MouseDownDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06003F51 RID: 16209 RVA: 0x0000713C File Offset: 0x0000613C
		public void Resize()
		{
			if (this.m_ResizeDelegate != null)
			{
				this.m_ResizeDelegate();
				return;
			}
		}

		// Token: 0x06003F52 RID: 16210 RVA: 0x00007168 File Offset: 0x00006168
		public void Deactivate()
		{
			if (this.m_DeactivateDelegate != null)
			{
				this.m_DeactivateDelegate();
				return;
			}
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x00007194 File Offset: 0x00006194
		public void Activate()
		{
			if (this.m_ActivateDelegate != null)
			{
				this.m_ActivateDelegate();
				return;
			}
		}

		// Token: 0x06003F54 RID: 16212 RVA: 0x000071C0 File Offset: 0x000061C0
		internal ChartEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_CalculateDelegate = null;
			this.m_SeriesChangeDelegate = null;
			this.m_SelectDelegate = null;
			this.m_BeforeDoubleClickDelegate = null;
			this.m_DragOverDelegate = null;
			this.m_DragPlotDelegate = null;
			this.m_BeforeRightClickDelegate = null;
			this.m_MouseMoveDelegate = null;
			this.m_MouseUpDelegate = null;
			this.m_MouseDownDelegate = null;
			this.m_ResizeDelegate = null;
			this.m_DeactivateDelegate = null;
			this.m_ActivateDelegate = null;
		}

		// Token: 0x04000700 RID: 1792
		public ChartEvents_CalculateEventHandler m_CalculateDelegate;

		// Token: 0x04000701 RID: 1793
		public ChartEvents_SeriesChangeEventHandler m_SeriesChangeDelegate;

		// Token: 0x04000702 RID: 1794
		public ChartEvents_SelectEventHandler m_SelectDelegate;

		// Token: 0x04000703 RID: 1795
		public ChartEvents_BeforeDoubleClickEventHandler m_BeforeDoubleClickDelegate;

		// Token: 0x04000704 RID: 1796
		public ChartEvents_DragOverEventHandler m_DragOverDelegate;

		// Token: 0x04000705 RID: 1797
		public ChartEvents_DragPlotEventHandler m_DragPlotDelegate;

		// Token: 0x04000706 RID: 1798
		public ChartEvents_BeforeRightClickEventHandler m_BeforeRightClickDelegate;

		// Token: 0x04000707 RID: 1799
		public ChartEvents_MouseMoveEventHandler m_MouseMoveDelegate;

		// Token: 0x04000708 RID: 1800
		public ChartEvents_MouseUpEventHandler m_MouseUpDelegate;

		// Token: 0x04000709 RID: 1801
		public ChartEvents_MouseDownEventHandler m_MouseDownDelegate;

		// Token: 0x0400070A RID: 1802
		public ChartEvents_ResizeEventHandler m_ResizeDelegate;

		// Token: 0x0400070B RID: 1803
		public ChartEvents_DeactivateEventHandler m_DeactivateDelegate;

		// Token: 0x0400070C RID: 1804
		public ChartEvents_ActivateEventHandler m_ActivateDelegate;

		// Token: 0x0400070D RID: 1805
		public int m_dwCookie;
	}
}
