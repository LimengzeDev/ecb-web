using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Core
{
	// Token: 0x02000218 RID: 536
	internal sealed class _CustomXMLPartEvents_EventProvider : _CustomXMLPartEvents_Event, IDisposable
	{
		// Token: 0x060011E4 RID: 4580 RVA: 0x00004158 File Offset: 0x00003158
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				7,
				219,
				12,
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
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0000426C File Offset: 0x0000326C
		public void add_NodeAfterInsert(_CustomXMLPartEvents_NodeAfterInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CustomXMLPartEvents_SinkHelper customXMLPartEvents_SinkHelper = new _CustomXMLPartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)customXMLPartEvents_SinkHelper, out dwCookie);
				customXMLPartEvents_SinkHelper.m_dwCookie = dwCookie;
				customXMLPartEvents_SinkHelper.m_NodeAfterInsertDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)customXMLPartEvents_SinkHelper);
			}
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x000042FC File Offset: 0x000032FC
		public void remove_NodeAfterInsert(_CustomXMLPartEvents_NodeAfterInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CustomXMLPartEvents_SinkHelper customXMLPartEvents_SinkHelper;
						for (;;)
						{
							customXMLPartEvents_SinkHelper = (_CustomXMLPartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (customXMLPartEvents_SinkHelper.m_NodeAfterInsertDelegate != null && ((customXMLPartEvents_SinkHelper.m_NodeAfterInsertDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
							{
								break;
							}
							num++;
							if (num >= count)
							{
								goto IL_E1;
							}
						}
						this.m_aEventSinkHelpers.RemoveAt(num);
						this.m_ConnectionPoint.Unadvise(customXMLPartEvents_SinkHelper.m_dwCookie);
						if (count <= 1)
						{
							Marshal.ReleaseComObject(this.m_ConnectionPoint);
							this.m_ConnectionPoint = null;
							this.m_aEventSinkHelpers = null;
						}
					}
				}
				IL_E1:;
			}
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x0000440C File Offset: 0x0000340C
		public void add_NodeAfterDelete(_CustomXMLPartEvents_NodeAfterDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CustomXMLPartEvents_SinkHelper customXMLPartEvents_SinkHelper = new _CustomXMLPartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)customXMLPartEvents_SinkHelper, out dwCookie);
				customXMLPartEvents_SinkHelper.m_dwCookie = dwCookie;
				customXMLPartEvents_SinkHelper.m_NodeAfterDeleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)customXMLPartEvents_SinkHelper);
			}
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x0000449C File Offset: 0x0000349C
		public void remove_NodeAfterDelete(_CustomXMLPartEvents_NodeAfterDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CustomXMLPartEvents_SinkHelper customXMLPartEvents_SinkHelper;
						for (;;)
						{
							customXMLPartEvents_SinkHelper = (_CustomXMLPartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (customXMLPartEvents_SinkHelper.m_NodeAfterDeleteDelegate != null && ((customXMLPartEvents_SinkHelper.m_NodeAfterDeleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
							{
								break;
							}
							num++;
							if (num >= count)
							{
								goto IL_E1;
							}
						}
						this.m_aEventSinkHelpers.RemoveAt(num);
						this.m_ConnectionPoint.Unadvise(customXMLPartEvents_SinkHelper.m_dwCookie);
						if (count <= 1)
						{
							Marshal.ReleaseComObject(this.m_ConnectionPoint);
							this.m_ConnectionPoint = null;
							this.m_aEventSinkHelpers = null;
						}
					}
				}
				IL_E1:;
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x000045AC File Offset: 0x000035AC
		public void add_NodeAfterReplace(_CustomXMLPartEvents_NodeAfterReplaceEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CustomXMLPartEvents_SinkHelper customXMLPartEvents_SinkHelper = new _CustomXMLPartEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)customXMLPartEvents_SinkHelper, out dwCookie);
				customXMLPartEvents_SinkHelper.m_dwCookie = dwCookie;
				customXMLPartEvents_SinkHelper.m_NodeAfterReplaceDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)customXMLPartEvents_SinkHelper);
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x0000463C File Offset: 0x0000363C
		public void remove_NodeAfterReplace(_CustomXMLPartEvents_NodeAfterReplaceEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CustomXMLPartEvents_SinkHelper customXMLPartEvents_SinkHelper;
						for (;;)
						{
							customXMLPartEvents_SinkHelper = (_CustomXMLPartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (customXMLPartEvents_SinkHelper.m_NodeAfterReplaceDelegate != null && ((customXMLPartEvents_SinkHelper.m_NodeAfterReplaceDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
							{
								break;
							}
							num++;
							if (num >= count)
							{
								goto IL_E1;
							}
						}
						this.m_aEventSinkHelpers.RemoveAt(num);
						this.m_ConnectionPoint.Unadvise(customXMLPartEvents_SinkHelper.m_dwCookie);
						if (count <= 1)
						{
							Marshal.ReleaseComObject(this.m_ConnectionPoint);
							this.m_ConnectionPoint = null;
							this.m_aEventSinkHelpers = null;
						}
					}
				}
				IL_E1:;
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x0000474C File Offset: 0x0000374C
		public _CustomXMLPartEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00004774 File Offset: 0x00003774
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
								_CustomXMLPartEvents_SinkHelper customXMLPartEvents_SinkHelper = (_CustomXMLPartEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(customXMLPartEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011ED RID: 4589 RVA: 0x00004838 File Offset: 0x00003838
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000B85 RID: 2949
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000B86 RID: 2950
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000B87 RID: 2951
		private IConnectionPoint m_ConnectionPoint;
	}
}
