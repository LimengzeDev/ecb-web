using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200027E RID: 638
	internal sealed class DocumentEvents2_EventProvider : DocumentEvents2_Event, IDisposable
	{
		// Token: 0x06001CF9 RID: 7417 RVA: 0x0000A5C0 File Offset: 0x000095C0
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				2,
				10,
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

		// Token: 0x06001CFA RID: 7418 RVA: 0x0000A6D4 File Offset: 0x000096D4
		public void add_XMLBeforeDelete(DocumentEvents2_XMLBeforeDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_XMLBeforeDeleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x0000A764 File Offset: 0x00009764
		public void remove_XMLBeforeDelete(DocumentEvents2_XMLBeforeDeleteEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
					for (;;)
					{
						documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents2_SinkHelper.m_XMLBeforeDeleteDelegate != null && ((documentEvents2_SinkHelper.m_XMLBeforeDeleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CFC RID: 7420 RVA: 0x0000A864 File Offset: 0x00009864
		public void add_XMLAfterInsert(DocumentEvents2_XMLAfterInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_XMLAfterInsertDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x0000A8F4 File Offset: 0x000098F4
		public void remove_XMLAfterInsert(DocumentEvents2_XMLAfterInsertEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
					for (;;)
					{
						documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents2_SinkHelper.m_XMLAfterInsertDelegate != null && ((documentEvents2_SinkHelper.m_XMLAfterInsertDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CFE RID: 7422 RVA: 0x0000A9F4 File Offset: 0x000099F4
		public void add_Sync(DocumentEvents2_SyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_SyncDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x0000AA84 File Offset: 0x00009A84
		public void remove_Sync(DocumentEvents2_SyncEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
					for (;;)
					{
						documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents2_SinkHelper.m_SyncDelegate != null && ((documentEvents2_SinkHelper.m_SyncDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D00 RID: 7424 RVA: 0x0000AB84 File Offset: 0x00009B84
		public void add_Close(DocumentEvents2_CloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_CloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x0000AC14 File Offset: 0x00009C14
		public void remove_Close(DocumentEvents2_CloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
					for (;;)
					{
						documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents2_SinkHelper.m_CloseDelegate != null && ((documentEvents2_SinkHelper.m_CloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D02 RID: 7426 RVA: 0x0000AD14 File Offset: 0x00009D14
		public void add_Open(DocumentEvents2_OpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_OpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x0000ADA4 File Offset: 0x00009DA4
		public void remove_Open(DocumentEvents2_OpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
					for (;;)
					{
						documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents2_SinkHelper.m_OpenDelegate != null && ((documentEvents2_SinkHelper.m_OpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D04 RID: 7428 RVA: 0x0000AEA4 File Offset: 0x00009EA4
		public void add_New(DocumentEvents2_NewEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents2_SinkHelper documentEvents2_SinkHelper = new DocumentEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents2_SinkHelper, out dwCookie);
				documentEvents2_SinkHelper.m_dwCookie = dwCookie;
				documentEvents2_SinkHelper.m_NewDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents2_SinkHelper);
			}
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x0000AF34 File Offset: 0x00009F34
		public void remove_New(DocumentEvents2_NewEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents2_SinkHelper documentEvents2_SinkHelper;
					for (;;)
					{
						documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents2_SinkHelper.m_NewDelegate != null && ((documentEvents2_SinkHelper.m_NewDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D06 RID: 7430 RVA: 0x0000B034 File Offset: 0x0000A034
		public DocumentEvents2_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x0000B05C File Offset: 0x0000A05C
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
								DocumentEvents2_SinkHelper documentEvents2_SinkHelper = (DocumentEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(documentEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D08 RID: 7432 RVA: 0x0000B120 File Offset: 0x0000A120
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000C40 RID: 3136
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000C41 RID: 3137
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000C42 RID: 3138
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
