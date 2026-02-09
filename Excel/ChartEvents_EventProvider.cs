using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000318 RID: 792
	internal sealed class ChartEvents_EventProvider : ChartEvents_Event, IDisposable
	{
		// Token: 0x06003F55 RID: 16213 RVA: 0x00007268 File Offset: 0x00006268
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				15,
				68,
				2,
				0,
				0,
				0,
				0,
				0,
				192,
				0,
				0,
				0,
				0,
				0,
				0,
				70
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out ucomiconnectionPoint);
			this.m_ConnectionPoint = (UCOMIConnectionPoint)ucomiconnectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x06003F56 RID: 16214 RVA: 0x0000737C File Offset: 0x0000637C
		public void add_Calculate(ChartEvents_CalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_CalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F57 RID: 16215 RVA: 0x0000740C File Offset: 0x0000640C
		public void remove_Calculate(ChartEvents_CalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_CalculateDelegate != null && ((chartEvents_SinkHelper.m_CalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F58 RID: 16216 RVA: 0x0000750C File Offset: 0x0000650C
		public void add_SeriesChange(ChartEvents_SeriesChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_SeriesChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F59 RID: 16217 RVA: 0x0000759C File Offset: 0x0000659C
		public void remove_SeriesChange(ChartEvents_SeriesChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_SeriesChangeDelegate != null && ((chartEvents_SinkHelper.m_SeriesChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F5A RID: 16218 RVA: 0x0000769C File Offset: 0x0000669C
		public void add_Select(ChartEvents_SelectEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_SelectDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F5B RID: 16219 RVA: 0x0000772C File Offset: 0x0000672C
		public void remove_Select(ChartEvents_SelectEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_SelectDelegate != null && ((chartEvents_SinkHelper.m_SelectDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F5C RID: 16220 RVA: 0x0000782C File Offset: 0x0000682C
		public void add_BeforeDoubleClick(ChartEvents_BeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_BeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F5D RID: 16221 RVA: 0x000078BC File Offset: 0x000068BC
		public void remove_BeforeDoubleClick(ChartEvents_BeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_BeforeDoubleClickDelegate != null && ((chartEvents_SinkHelper.m_BeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F5E RID: 16222 RVA: 0x000079BC File Offset: 0x000069BC
		public void add_DragOver(ChartEvents_DragOverEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_DragOverDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F5F RID: 16223 RVA: 0x00007A4C File Offset: 0x00006A4C
		public void remove_DragOver(ChartEvents_DragOverEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_DragOverDelegate != null && ((chartEvents_SinkHelper.m_DragOverDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F60 RID: 16224 RVA: 0x00007B4C File Offset: 0x00006B4C
		public void add_DragPlot(ChartEvents_DragPlotEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_DragPlotDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F61 RID: 16225 RVA: 0x00007BDC File Offset: 0x00006BDC
		public void remove_DragPlot(ChartEvents_DragPlotEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_DragPlotDelegate != null && ((chartEvents_SinkHelper.m_DragPlotDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F62 RID: 16226 RVA: 0x00007CDC File Offset: 0x00006CDC
		public void add_BeforeRightClick(ChartEvents_BeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_BeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F63 RID: 16227 RVA: 0x00007D6C File Offset: 0x00006D6C
		public void remove_BeforeRightClick(ChartEvents_BeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_BeforeRightClickDelegate != null && ((chartEvents_SinkHelper.m_BeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F64 RID: 16228 RVA: 0x00007E6C File Offset: 0x00006E6C
		public void add_MouseMove(ChartEvents_MouseMoveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_MouseMoveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F65 RID: 16229 RVA: 0x00007EFC File Offset: 0x00006EFC
		public void remove_MouseMove(ChartEvents_MouseMoveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_MouseMoveDelegate != null && ((chartEvents_SinkHelper.m_MouseMoveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F66 RID: 16230 RVA: 0x00007FFC File Offset: 0x00006FFC
		public void add_MouseUp(ChartEvents_MouseUpEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_MouseUpDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F67 RID: 16231 RVA: 0x0000808C File Offset: 0x0000708C
		public void remove_MouseUp(ChartEvents_MouseUpEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_MouseUpDelegate != null && ((chartEvents_SinkHelper.m_MouseUpDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F68 RID: 16232 RVA: 0x0000818C File Offset: 0x0000718C
		public void add_MouseDown(ChartEvents_MouseDownEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_MouseDownDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F69 RID: 16233 RVA: 0x0000821C File Offset: 0x0000721C
		public void remove_MouseDown(ChartEvents_MouseDownEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_MouseDownDelegate != null && ((chartEvents_SinkHelper.m_MouseDownDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F6A RID: 16234 RVA: 0x0000831C File Offset: 0x0000731C
		public void add_Resize(ChartEvents_ResizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_ResizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F6B RID: 16235 RVA: 0x000083AC File Offset: 0x000073AC
		public void remove_Resize(ChartEvents_ResizeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_ResizeDelegate != null && ((chartEvents_SinkHelper.m_ResizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F6C RID: 16236 RVA: 0x000084AC File Offset: 0x000074AC
		public void add_Deactivate(ChartEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_DeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F6D RID: 16237 RVA: 0x0000853C File Offset: 0x0000753C
		public void remove_Deactivate(ChartEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_DeactivateDelegate != null && ((chartEvents_SinkHelper.m_DeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F6E RID: 16238 RVA: 0x0000863C File Offset: 0x0000763C
		public void add_Activate(ChartEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ChartEvents_SinkHelper chartEvents_SinkHelper = new ChartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)chartEvents_SinkHelper, out dwCookie);
				chartEvents_SinkHelper.m_dwCookie = dwCookie;
				chartEvents_SinkHelper.m_ActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)chartEvents_SinkHelper);
			}
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x000086CC File Offset: 0x000076CC
		public void remove_Activate(ChartEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ChartEvents_SinkHelper chartEvents_SinkHelper;
					for (;;)
					{
						chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (chartEvents_SinkHelper.m_ActivateDelegate != null && ((chartEvents_SinkHelper.m_ActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x000087CC File Offset: 0x000077CC
		public ChartEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06003F71 RID: 16241 RVA: 0x000087F4 File Offset: 0x000077F4
		public override void Finalize()
		{
			lock (this)
			{
				try
				{
					if (this.m_ConnectionPoint != null)
					{
						int count = this.m_aEventSinkHelpers.Count;
						int num = 0;
						if (0 < count)
						{
							do
							{
								ChartEvents_SinkHelper chartEvents_SinkHelper = (ChartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(chartEvents_SinkHelper.m_dwCookie);
								num++;
							}
							while (num < count);
						}
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x000088B8 File Offset: 0x000078B8
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400070E RID: 1806
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400070F RID: 1807
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000710 RID: 1808
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
