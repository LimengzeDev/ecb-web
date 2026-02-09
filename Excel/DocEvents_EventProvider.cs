using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000312 RID: 786
	internal sealed class DocEvents_EventProvider : DocEvents_Event, IDisposable
	{
		// Token: 0x06003ECA RID: 16074 RVA: 0x0000227C File Offset: 0x0000127C
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				17,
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

		// Token: 0x06003ECB RID: 16075 RVA: 0x00002390 File Offset: 0x00001390
		public void add_PivotTableUpdate(DocEvents_PivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_PivotTableUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x00002420 File Offset: 0x00001420
		public void remove_PivotTableUpdate(DocEvents_PivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_PivotTableUpdateDelegate != null && ((docEvents_SinkHelper.m_PivotTableUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003ECD RID: 16077 RVA: 0x00002520 File Offset: 0x00001520
		public void add_FollowHyperlink(DocEvents_FollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_FollowHyperlinkDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003ECE RID: 16078 RVA: 0x000025B0 File Offset: 0x000015B0
		public void remove_FollowHyperlink(DocEvents_FollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_FollowHyperlinkDelegate != null && ((docEvents_SinkHelper.m_FollowHyperlinkDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003ECF RID: 16079 RVA: 0x000026B0 File Offset: 0x000016B0
		public void add_Change(DocEvents_ChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_ChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003ED0 RID: 16080 RVA: 0x00002740 File Offset: 0x00001740
		public void remove_Change(DocEvents_ChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_ChangeDelegate != null && ((docEvents_SinkHelper.m_ChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003ED1 RID: 16081 RVA: 0x00002840 File Offset: 0x00001840
		public void add_Calculate(DocEvents_CalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_CalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003ED2 RID: 16082 RVA: 0x000028D0 File Offset: 0x000018D0
		public void remove_Calculate(DocEvents_CalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_CalculateDelegate != null && ((docEvents_SinkHelper.m_CalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003ED3 RID: 16083 RVA: 0x000029D0 File Offset: 0x000019D0
		public void add_Deactivate(DocEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_DeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x00002A60 File Offset: 0x00001A60
		public void remove_Deactivate(DocEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_DeactivateDelegate != null && ((docEvents_SinkHelper.m_DeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003ED5 RID: 16085 RVA: 0x00002B60 File Offset: 0x00001B60
		public void add_Activate(DocEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_ActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x00002BF0 File Offset: 0x00001BF0
		public void remove_Activate(DocEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_ActivateDelegate != null && ((docEvents_SinkHelper.m_ActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003ED7 RID: 16087 RVA: 0x00002CF0 File Offset: 0x00001CF0
		public void add_BeforeRightClick(DocEvents_BeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_BeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x00002D80 File Offset: 0x00001D80
		public void remove_BeforeRightClick(DocEvents_BeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_BeforeRightClickDelegate != null && ((docEvents_SinkHelper.m_BeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003ED9 RID: 16089 RVA: 0x00002E80 File Offset: 0x00001E80
		public void add_BeforeDoubleClick(DocEvents_BeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_BeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x00002F10 File Offset: 0x00001F10
		public void remove_BeforeDoubleClick(DocEvents_BeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_BeforeDoubleClickDelegate != null && ((docEvents_SinkHelper.m_BeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003EDB RID: 16091 RVA: 0x00003010 File Offset: 0x00002010
		public void add_SelectionChange(DocEvents_SelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_SelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x000030A0 File Offset: 0x000020A0
		public void remove_SelectionChange(DocEvents_SelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_SelectionChangeDelegate != null && ((docEvents_SinkHelper.m_SelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003EDD RID: 16093 RVA: 0x000031A0 File Offset: 0x000021A0
		public DocEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06003EDE RID: 16094 RVA: 0x000031C8 File Offset: 0x000021C8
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
								DocEvents_SinkHelper docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003EDF RID: 16095 RVA: 0x0000328C File Offset: 0x0000228C
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x040006D6 RID: 1750
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x040006D7 RID: 1751
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x040006D8 RID: 1752
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
