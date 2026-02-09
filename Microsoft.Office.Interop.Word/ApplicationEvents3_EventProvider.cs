using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000278 RID: 632
	internal sealed class ApplicationEvents3_EventProvider : ApplicationEvents3_Event, IDisposable
	{
		// Token: 0x06001C39 RID: 7225 RVA: 0x00002E34 File Offset: 0x00001E34
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				0,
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

		// Token: 0x06001C3A RID: 7226 RVA: 0x00002F48 File Offset: 0x00001F48
		public void add_WindowSize(ApplicationEvents3_WindowSizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowSizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x00002FD8 File Offset: 0x00001FD8
		public void remove_WindowSize(ApplicationEvents3_WindowSizeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_WindowSizeDelegate != null && ((applicationEvents3_SinkHelper.m_WindowSizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C3C RID: 7228 RVA: 0x000030D8 File Offset: 0x000020D8
		public void add_MailMergeWizardStateChange(ApplicationEvents3_MailMergeWizardStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeWizardStateChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x00003168 File Offset: 0x00002168
		public void remove_MailMergeWizardStateChange(ApplicationEvents3_MailMergeWizardStateChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_MailMergeWizardStateChangeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeWizardStateChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C3E RID: 7230 RVA: 0x00003268 File Offset: 0x00002268
		public void add_MailMergeWizardSendToCustom(ApplicationEvents3_MailMergeWizardSendToCustomEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeWizardSendToCustomDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x000032F8 File Offset: 0x000022F8
		public void remove_MailMergeWizardSendToCustom(ApplicationEvents3_MailMergeWizardSendToCustomEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_MailMergeWizardSendToCustomDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeWizardSendToCustomDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C40 RID: 7232 RVA: 0x000033F8 File Offset: 0x000023F8
		public void add_MailMergeDataSourceValidate(ApplicationEvents3_MailMergeDataSourceValidateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeDataSourceValidateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x00003488 File Offset: 0x00002488
		public void remove_MailMergeDataSourceValidate(ApplicationEvents3_MailMergeDataSourceValidateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_MailMergeDataSourceValidateDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeDataSourceValidateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C42 RID: 7234 RVA: 0x00003588 File Offset: 0x00002588
		public void add_MailMergeDataSourceLoad(ApplicationEvents3_MailMergeDataSourceLoadEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeDataSourceLoadDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x00003618 File Offset: 0x00002618
		public void remove_MailMergeDataSourceLoad(ApplicationEvents3_MailMergeDataSourceLoadEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_MailMergeDataSourceLoadDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeDataSourceLoadDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C44 RID: 7236 RVA: 0x00003718 File Offset: 0x00002718
		public void add_MailMergeBeforeRecordMerge(ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeBeforeRecordMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x000037A8 File Offset: 0x000027A8
		public void remove_MailMergeBeforeRecordMerge(ApplicationEvents3_MailMergeBeforeRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_MailMergeBeforeRecordMergeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeBeforeRecordMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C46 RID: 7238 RVA: 0x000038A8 File Offset: 0x000028A8
		public void add_MailMergeBeforeMerge(ApplicationEvents3_MailMergeBeforeMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeBeforeMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x00003938 File Offset: 0x00002938
		public void remove_MailMergeBeforeMerge(ApplicationEvents3_MailMergeBeforeMergeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_MailMergeBeforeMergeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeBeforeMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C48 RID: 7240 RVA: 0x00003A38 File Offset: 0x00002A38
		public void add_MailMergeAfterRecordMerge(ApplicationEvents3_MailMergeAfterRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeAfterRecordMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x00003AC8 File Offset: 0x00002AC8
		public void remove_MailMergeAfterRecordMerge(ApplicationEvents3_MailMergeAfterRecordMergeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_MailMergeAfterRecordMergeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeAfterRecordMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C4A RID: 7242 RVA: 0x00003BC8 File Offset: 0x00002BC8
		public void add_MailMergeAfterMerge(ApplicationEvents3_MailMergeAfterMergeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_MailMergeAfterMergeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00003C58 File Offset: 0x00002C58
		public void remove_MailMergeAfterMerge(ApplicationEvents3_MailMergeAfterMergeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_MailMergeAfterMergeDelegate != null && ((applicationEvents3_SinkHelper.m_MailMergeAfterMergeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C4C RID: 7244 RVA: 0x00003D58 File Offset: 0x00002D58
		public void add_EPostageInsert(ApplicationEvents3_EPostageInsertEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_EPostageInsertDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x00003DE8 File Offset: 0x00002DE8
		public void remove_EPostageInsert(ApplicationEvents3_EPostageInsertEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_EPostageInsertDelegate != null && ((applicationEvents3_SinkHelper.m_EPostageInsertDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C4E RID: 7246 RVA: 0x00003EE8 File Offset: 0x00002EE8
		public void add_EPostagePropertyDialog(ApplicationEvents3_EPostagePropertyDialogEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_EPostagePropertyDialogDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x00003F78 File Offset: 0x00002F78
		public void remove_EPostagePropertyDialog(ApplicationEvents3_EPostagePropertyDialogEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_EPostagePropertyDialogDelegate != null && ((applicationEvents3_SinkHelper.m_EPostagePropertyDialogDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C50 RID: 7248 RVA: 0x00004078 File Offset: 0x00003078
		public void add_WindowBeforeDoubleClick(ApplicationEvents3_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x00004108 File Offset: 0x00003108
		public void remove_WindowBeforeDoubleClick(ApplicationEvents3_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_WindowBeforeDoubleClickDelegate != null && ((applicationEvents3_SinkHelper.m_WindowBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C52 RID: 7250 RVA: 0x00004208 File Offset: 0x00003208
		public void add_WindowBeforeRightClick(ApplicationEvents3_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00004298 File Offset: 0x00003298
		public void remove_WindowBeforeRightClick(ApplicationEvents3_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_WindowBeforeRightClickDelegate != null && ((applicationEvents3_SinkHelper.m_WindowBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C54 RID: 7252 RVA: 0x00004398 File Offset: 0x00003398
		public void add_WindowSelectionChange(ApplicationEvents3_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x00004428 File Offset: 0x00003428
		public void remove_WindowSelectionChange(ApplicationEvents3_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_WindowSelectionChangeDelegate != null && ((applicationEvents3_SinkHelper.m_WindowSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C56 RID: 7254 RVA: 0x00004528 File Offset: 0x00003528
		public void add_WindowDeactivate(ApplicationEvents3_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x000045B8 File Offset: 0x000035B8
		public void remove_WindowDeactivate(ApplicationEvents3_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_WindowDeactivateDelegate != null && ((applicationEvents3_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C58 RID: 7256 RVA: 0x000046B8 File Offset: 0x000036B8
		public void add_WindowActivate(ApplicationEvents3_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00004748 File Offset: 0x00003748
		public void remove_WindowActivate(ApplicationEvents3_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_WindowActivateDelegate != null && ((applicationEvents3_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C5A RID: 7258 RVA: 0x00004848 File Offset: 0x00003848
		public void add_NewDocument(ApplicationEvents3_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_NewDocumentDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000048D8 File Offset: 0x000038D8
		public void remove_NewDocument(ApplicationEvents3_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_NewDocumentDelegate != null && ((applicationEvents3_SinkHelper.m_NewDocumentDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C5C RID: 7260 RVA: 0x000049D8 File Offset: 0x000039D8
		public void add_DocumentBeforeSave(ApplicationEvents3_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentBeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x00004A68 File Offset: 0x00003A68
		public void remove_DocumentBeforeSave(ApplicationEvents3_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_DocumentBeforeSaveDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentBeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C5E RID: 7262 RVA: 0x00004B68 File Offset: 0x00003B68
		public void add_DocumentBeforePrint(ApplicationEvents3_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentBeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x00004BF8 File Offset: 0x00003BF8
		public void remove_DocumentBeforePrint(ApplicationEvents3_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_DocumentBeforePrintDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentBeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C60 RID: 7264 RVA: 0x00004CF8 File Offset: 0x00003CF8
		public void add_DocumentBeforeClose(ApplicationEvents3_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x00004D88 File Offset: 0x00003D88
		public void remove_DocumentBeforeClose(ApplicationEvents3_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_DocumentBeforeCloseDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C62 RID: 7266 RVA: 0x00004E88 File Offset: 0x00003E88
		public void add_DocumentOpen(ApplicationEvents3_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x00004F18 File Offset: 0x00003F18
		public void remove_DocumentOpen(ApplicationEvents3_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_DocumentOpenDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C64 RID: 7268 RVA: 0x00005018 File Offset: 0x00004018
		public void add_DocumentChange(ApplicationEvents3_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_DocumentChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000050A8 File Offset: 0x000040A8
		public void remove_DocumentChange(ApplicationEvents3_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_DocumentChangeDelegate != null && ((applicationEvents3_SinkHelper.m_DocumentChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C66 RID: 7270 RVA: 0x000051A8 File Offset: 0x000041A8
		public void add_Quit(ApplicationEvents3_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_QuitDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00005238 File Offset: 0x00004238
		public void remove_Quit(ApplicationEvents3_QuitEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_QuitDelegate != null && ((applicationEvents3_SinkHelper.m_QuitDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C68 RID: 7272 RVA: 0x00005338 File Offset: 0x00004338
		public void add_Startup(ApplicationEvents3_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = new ApplicationEvents3_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents3_SinkHelper, out dwCookie);
				applicationEvents3_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents3_SinkHelper.m_StartupDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents3_SinkHelper);
			}
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x000053C8 File Offset: 0x000043C8
		public void remove_Startup(ApplicationEvents3_StartupEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper;
					for (;;)
					{
						applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents3_SinkHelper.m_StartupDelegate != null && ((applicationEvents3_SinkHelper.m_StartupDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C6A RID: 7274 RVA: 0x000054C8 File Offset: 0x000044C8
		public ApplicationEvents3_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x000054F0 File Offset: 0x000044F0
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
								ApplicationEvents3_SinkHelper applicationEvents3_SinkHelper = (ApplicationEvents3_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(applicationEvents3_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C6C RID: 7276 RVA: 0x000055B4 File Offset: 0x000045B4
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000C05 RID: 3077
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000C06 RID: 3078
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000C07 RID: 3079
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
