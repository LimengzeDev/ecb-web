using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200027C RID: 636
	internal sealed class ApplicationEvents4_EventProvider : ApplicationEvents4_Event, IDisposable
	{
		// Token: 0x06001CB6 RID: 7350 RVA: 0x00007660 File Offset: 0x00006660
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				1,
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

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00007774 File Offset: 0x00006774
		public void add_EPostageInsertEx(ApplicationEvents4_EPostageInsertExEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_EPostageInsertExDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00007804 File Offset: 0x00006804
		public void remove_EPostageInsertEx(ApplicationEvents4_EPostageInsertExEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_EPostageInsertExDelegate != null && ((applicationEvents4_SinkHelper.m_EPostageInsertExDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00007904 File Offset: 0x00006904
		public void add_DocumentSync(ApplicationEvents4_DocumentSyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentSyncDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00007994 File Offset: 0x00006994
		public void remove_DocumentSync(ApplicationEvents4_DocumentSyncEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_DocumentSyncDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentSyncDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CBB RID: 7355 RVA: 0x00007A94 File Offset: 0x00006A94
		public void add_XMLValidationError(ApplicationEvents4_XMLValidationErrorEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_XMLValidationErrorDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00007B24 File Offset: 0x00006B24
		public void remove_XMLValidationError(ApplicationEvents4_XMLValidationErrorEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_XMLValidationErrorDelegate != null && ((applicationEvents4_SinkHelper.m_XMLValidationErrorDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CBD RID: 7357 RVA: 0x00007C24 File Offset: 0x00006C24
		public void add_XMLSelectionChange(ApplicationEvents4_XMLSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_XMLSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x00007CB4 File Offset: 0x00006CB4
		public void remove_XMLSelectionChange(ApplicationEvents4_XMLSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_XMLSelectionChangeDelegate != null && ((applicationEvents4_SinkHelper.m_XMLSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CBF RID: 7359 RVA: 0x00007DB4 File Offset: 0x00006DB4
		public void add_WindowSize(ApplicationEvents4_WindowSizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowSizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x00007E44 File Offset: 0x00006E44
		public void remove_WindowSize(ApplicationEvents4_WindowSizeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_WindowSizeDelegate != null && ((applicationEvents4_SinkHelper.m_WindowSizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CC1 RID: 7361 RVA: 0x00007F44 File Offset: 0x00006F44
		public void add_MailMergeWizardStateChange(ApplicationEvents4_MailMergeWizardStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeWizardStateChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x00007FD4 File Offset: 0x00006FD4
		public void remove_MailMergeWizardStateChange(ApplicationEvents4_MailMergeWizardStateChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_MailMergeWizardStateChangeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeWizardStateChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CC3 RID: 7363 RVA: 0x000080D4 File Offset: 0x000070D4
		public void add_MailMergeWizardSendToCustom(ApplicationEvents4_MailMergeWizardSendToCustomEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeWizardSendToCustomDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x00008164 File Offset: 0x00007164
		public void remove_MailMergeWizardSendToCustom(ApplicationEvents4_MailMergeWizardSendToCustomEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_MailMergeWizardSendToCustomDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeWizardSendToCustomDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00008264 File Offset: 0x00007264
		public void add_MailMergeDataSourceValidate(ApplicationEvents4_MailMergeDataSourceValidateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeDataSourceValidateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x000082F4 File Offset: 0x000072F4
		public void remove_MailMergeDataSourceValidate(ApplicationEvents4_MailMergeDataSourceValidateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_MailMergeDataSourceValidateDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeDataSourceValidateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CC7 RID: 7367 RVA: 0x000083F4 File Offset: 0x000073F4
		public void add_MailMergeDataSourceLoad(ApplicationEvents4_MailMergeDataSourceLoadEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeDataSourceLoadDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x00008484 File Offset: 0x00007484
		public void remove_MailMergeDataSourceLoad(ApplicationEvents4_MailMergeDataSourceLoadEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_MailMergeDataSourceLoadDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeDataSourceLoadDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CC9 RID: 7369 RVA: 0x00008584 File Offset: 0x00007584
		public void add_MailMergeBeforeRecordMerge(ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeBeforeRecordMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x00008614 File Offset: 0x00007614
		public void remove_MailMergeBeforeRecordMerge(ApplicationEvents4_MailMergeBeforeRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_MailMergeBeforeRecordMergeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeBeforeRecordMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CCB RID: 7371 RVA: 0x00008714 File Offset: 0x00007714
		public void add_MailMergeBeforeMerge(ApplicationEvents4_MailMergeBeforeMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeBeforeMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x000087A4 File Offset: 0x000077A4
		public void remove_MailMergeBeforeMerge(ApplicationEvents4_MailMergeBeforeMergeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_MailMergeBeforeMergeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeBeforeMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CCD RID: 7373 RVA: 0x000088A4 File Offset: 0x000078A4
		public void add_MailMergeAfterRecordMerge(ApplicationEvents4_MailMergeAfterRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeAfterRecordMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x00008934 File Offset: 0x00007934
		public void remove_MailMergeAfterRecordMerge(ApplicationEvents4_MailMergeAfterRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_MailMergeAfterRecordMergeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeAfterRecordMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CCF RID: 7375 RVA: 0x00008A34 File Offset: 0x00007A34
		public void add_MailMergeAfterMerge(ApplicationEvents4_MailMergeAfterMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_MailMergeAfterMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x00008AC4 File Offset: 0x00007AC4
		public void remove_MailMergeAfterMerge(ApplicationEvents4_MailMergeAfterMergeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_MailMergeAfterMergeDelegate != null && ((applicationEvents4_SinkHelper.m_MailMergeAfterMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CD1 RID: 7377 RVA: 0x00008BC4 File Offset: 0x00007BC4
		public void add_EPostageInsert(ApplicationEvents4_EPostageInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_EPostageInsertDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x00008C54 File Offset: 0x00007C54
		public void remove_EPostageInsert(ApplicationEvents4_EPostageInsertEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_EPostageInsertDelegate != null && ((applicationEvents4_SinkHelper.m_EPostageInsertDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CD3 RID: 7379 RVA: 0x00008D54 File Offset: 0x00007D54
		public void add_EPostagePropertyDialog(ApplicationEvents4_EPostagePropertyDialogEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_EPostagePropertyDialogDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x00008DE4 File Offset: 0x00007DE4
		public void remove_EPostagePropertyDialog(ApplicationEvents4_EPostagePropertyDialogEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_EPostagePropertyDialogDelegate != null && ((applicationEvents4_SinkHelper.m_EPostagePropertyDialogDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CD5 RID: 7381 RVA: 0x00008EE4 File Offset: 0x00007EE4
		public void add_WindowBeforeDoubleClick(ApplicationEvents4_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CD6 RID: 7382 RVA: 0x00008F74 File Offset: 0x00007F74
		public void remove_WindowBeforeDoubleClick(ApplicationEvents4_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_WindowBeforeDoubleClickDelegate != null && ((applicationEvents4_SinkHelper.m_WindowBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CD7 RID: 7383 RVA: 0x00009074 File Offset: 0x00008074
		public void add_WindowBeforeRightClick(ApplicationEvents4_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CD8 RID: 7384 RVA: 0x00009104 File Offset: 0x00008104
		public void remove_WindowBeforeRightClick(ApplicationEvents4_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_WindowBeforeRightClickDelegate != null && ((applicationEvents4_SinkHelper.m_WindowBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CD9 RID: 7385 RVA: 0x00009204 File Offset: 0x00008204
		public void add_WindowSelectionChange(ApplicationEvents4_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00009294 File Offset: 0x00008294
		public void remove_WindowSelectionChange(ApplicationEvents4_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_WindowSelectionChangeDelegate != null && ((applicationEvents4_SinkHelper.m_WindowSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CDB RID: 7387 RVA: 0x00009394 File Offset: 0x00008394
		public void add_WindowDeactivate(ApplicationEvents4_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x00009424 File Offset: 0x00008424
		public void remove_WindowDeactivate(ApplicationEvents4_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_WindowDeactivateDelegate != null && ((applicationEvents4_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CDD RID: 7389 RVA: 0x00009524 File Offset: 0x00008524
		public void add_WindowActivate(ApplicationEvents4_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x000095B4 File Offset: 0x000085B4
		public void remove_WindowActivate(ApplicationEvents4_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_WindowActivateDelegate != null && ((applicationEvents4_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CDF RID: 7391 RVA: 0x000096B4 File Offset: 0x000086B4
		public void add_NewDocument(ApplicationEvents4_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_NewDocumentDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x00009744 File Offset: 0x00008744
		public void remove_NewDocument(ApplicationEvents4_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_NewDocumentDelegate != null && ((applicationEvents4_SinkHelper.m_NewDocumentDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00009844 File Offset: 0x00008844
		public void add_DocumentBeforeSave(ApplicationEvents4_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentBeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x000098D4 File Offset: 0x000088D4
		public void remove_DocumentBeforeSave(ApplicationEvents4_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_DocumentBeforeSaveDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentBeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CE3 RID: 7395 RVA: 0x000099D4 File Offset: 0x000089D4
		public void add_DocumentBeforePrint(ApplicationEvents4_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentBeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CE4 RID: 7396 RVA: 0x00009A64 File Offset: 0x00008A64
		public void remove_DocumentBeforePrint(ApplicationEvents4_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_DocumentBeforePrintDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentBeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CE5 RID: 7397 RVA: 0x00009B64 File Offset: 0x00008B64
		public void add_DocumentBeforeClose(ApplicationEvents4_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x00009BF4 File Offset: 0x00008BF4
		public void remove_DocumentBeforeClose(ApplicationEvents4_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_DocumentBeforeCloseDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00009CF4 File Offset: 0x00008CF4
		public void add_DocumentOpen(ApplicationEvents4_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x00009D84 File Offset: 0x00008D84
		public void remove_DocumentOpen(ApplicationEvents4_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_DocumentOpenDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CE9 RID: 7401 RVA: 0x00009E84 File Offset: 0x00008E84
		public void add_DocumentChange(ApplicationEvents4_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_DocumentChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00009F14 File Offset: 0x00008F14
		public void remove_DocumentChange(ApplicationEvents4_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_DocumentChangeDelegate != null && ((applicationEvents4_SinkHelper.m_DocumentChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CEB RID: 7403 RVA: 0x0000A014 File Offset: 0x00009014
		public void add_Quit(ApplicationEvents4_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_QuitDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x0000A0A4 File Offset: 0x000090A4
		public void remove_Quit(ApplicationEvents4_QuitEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_QuitDelegate != null && ((applicationEvents4_SinkHelper.m_QuitDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CED RID: 7405 RVA: 0x0000A1A4 File Offset: 0x000091A4
		public void add_Startup(ApplicationEvents4_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = new ApplicationEvents4_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents4_SinkHelper, out dwCookie);
				applicationEvents4_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents4_SinkHelper.m_StartupDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents4_SinkHelper);
			}
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x0000A234 File Offset: 0x00009234
		public void remove_Startup(ApplicationEvents4_StartupEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper;
					for (;;)
					{
						applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents4_SinkHelper.m_StartupDelegate != null && ((applicationEvents4_SinkHelper.m_StartupDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CEF RID: 7407 RVA: 0x0000A334 File Offset: 0x00009334
		public ApplicationEvents4_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x0000A35C File Offset: 0x0000935C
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
								ApplicationEvents4_SinkHelper applicationEvents4_SinkHelper = (ApplicationEvents4_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(applicationEvents4_SinkHelper.m_dwCookie);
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

		// Token: 0x06001CF1 RID: 7409 RVA: 0x0000A420 File Offset: 0x00009420
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000C36 RID: 3126
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000C37 RID: 3127
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000C38 RID: 3128
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
