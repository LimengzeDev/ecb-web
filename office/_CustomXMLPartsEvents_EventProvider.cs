using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Core
{
	// Token: 0x0200020E RID: 526
	internal sealed class _CustomXMLPartsEvents_EventProvider : _CustomXMLPartsEvents_Event, IDisposable
	{
		// Token: 0x060011B0 RID: 4528 RVA: 0x00002548 File Offset: 0x00001548
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				11,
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

		// Token: 0x060011B1 RID: 4529 RVA: 0x0000265C File Offset: 0x0000165C
		public void add_PartAfterAdd(_CustomXMLPartsEvents_PartAfterAddEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CustomXMLPartsEvents_SinkHelper customXMLPartsEvents_SinkHelper = new _CustomXMLPartsEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)customXMLPartsEvents_SinkHelper, out dwCookie);
				customXMLPartsEvents_SinkHelper.m_dwCookie = dwCookie;
				customXMLPartsEvents_SinkHelper.m_PartAfterAddDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)customXMLPartsEvents_SinkHelper);
			}
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x000026EC File Offset: 0x000016EC
		public void remove_PartAfterAdd(_CustomXMLPartsEvents_PartAfterAddEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CustomXMLPartsEvents_SinkHelper customXMLPartsEvents_SinkHelper;
						for (;;)
						{
							customXMLPartsEvents_SinkHelper = (_CustomXMLPartsEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (customXMLPartsEvents_SinkHelper.m_PartAfterAddDelegate != null && ((customXMLPartsEvents_SinkHelper.m_PartAfterAddDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(customXMLPartsEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011B3 RID: 4531 RVA: 0x000027FC File Offset: 0x000017FC
		public void add_PartBeforeDelete(_CustomXMLPartsEvents_PartBeforeDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CustomXMLPartsEvents_SinkHelper customXMLPartsEvents_SinkHelper = new _CustomXMLPartsEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)customXMLPartsEvents_SinkHelper, out dwCookie);
				customXMLPartsEvents_SinkHelper.m_dwCookie = dwCookie;
				customXMLPartsEvents_SinkHelper.m_PartBeforeDeleteDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)customXMLPartsEvents_SinkHelper);
			}
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x0000288C File Offset: 0x0000188C
		public void remove_PartBeforeDelete(_CustomXMLPartsEvents_PartBeforeDeleteEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CustomXMLPartsEvents_SinkHelper customXMLPartsEvents_SinkHelper;
						for (;;)
						{
							customXMLPartsEvents_SinkHelper = (_CustomXMLPartsEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (customXMLPartsEvents_SinkHelper.m_PartBeforeDeleteDelegate != null && ((customXMLPartsEvents_SinkHelper.m_PartBeforeDeleteDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(customXMLPartsEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011B5 RID: 4533 RVA: 0x0000299C File Offset: 0x0000199C
		public void add_PartAfterLoad(_CustomXMLPartsEvents_PartAfterLoadEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CustomXMLPartsEvents_SinkHelper customXMLPartsEvents_SinkHelper = new _CustomXMLPartsEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)customXMLPartsEvents_SinkHelper, out dwCookie);
				customXMLPartsEvents_SinkHelper.m_dwCookie = dwCookie;
				customXMLPartsEvents_SinkHelper.m_PartAfterLoadDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)customXMLPartsEvents_SinkHelper);
			}
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x00002A2C File Offset: 0x00001A2C
		public void remove_PartAfterLoad(_CustomXMLPartsEvents_PartAfterLoadEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CustomXMLPartsEvents_SinkHelper customXMLPartsEvents_SinkHelper;
						for (;;)
						{
							customXMLPartsEvents_SinkHelper = (_CustomXMLPartsEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (customXMLPartsEvents_SinkHelper.m_PartAfterLoadDelegate != null && ((customXMLPartsEvents_SinkHelper.m_PartAfterLoadDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(customXMLPartsEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011B7 RID: 4535 RVA: 0x00002B3C File Offset: 0x00001B3C
		public _CustomXMLPartsEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00002B64 File Offset: 0x00001B64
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
								_CustomXMLPartsEvents_SinkHelper customXMLPartsEvents_SinkHelper = (_CustomXMLPartsEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(customXMLPartsEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011B9 RID: 4537 RVA: 0x00002C28 File Offset: 0x00001C28
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000B68 RID: 2920
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000B69 RID: 2921
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000B6A RID: 2922
		private IConnectionPoint m_ConnectionPoint;
	}
}
