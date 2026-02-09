using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Core
{
	// Token: 0x02000212 RID: 530
	internal sealed class IMsoEnvelopeVBEvents_EventProvider : IMsoEnvelopeVBEvents_Event, IDisposable
	{
		// Token: 0x060011C5 RID: 4549 RVA: 0x000030F4 File Offset: 0x000020F4
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				173,
				114,
				6,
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

		// Token: 0x060011C6 RID: 4550 RVA: 0x00003208 File Offset: 0x00002208
		public void add_EnvelopeShow(IMsoEnvelopeVBEvents_EnvelopeShowEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper = new IMsoEnvelopeVBEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)msoEnvelopeVBEvents_SinkHelper, out dwCookie);
				msoEnvelopeVBEvents_SinkHelper.m_dwCookie = dwCookie;
				msoEnvelopeVBEvents_SinkHelper.m_EnvelopeShowDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)msoEnvelopeVBEvents_SinkHelper);
			}
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00003298 File Offset: 0x00002298
		public void remove_EnvelopeShow(IMsoEnvelopeVBEvents_EnvelopeShowEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper;
						for (;;)
						{
							msoEnvelopeVBEvents_SinkHelper = (IMsoEnvelopeVBEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (msoEnvelopeVBEvents_SinkHelper.m_EnvelopeShowDelegate != null && ((msoEnvelopeVBEvents_SinkHelper.m_EnvelopeShowDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(msoEnvelopeVBEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011C8 RID: 4552 RVA: 0x000033A8 File Offset: 0x000023A8
		public void add_EnvelopeHide(IMsoEnvelopeVBEvents_EnvelopeHideEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper = new IMsoEnvelopeVBEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)msoEnvelopeVBEvents_SinkHelper, out dwCookie);
				msoEnvelopeVBEvents_SinkHelper.m_dwCookie = dwCookie;
				msoEnvelopeVBEvents_SinkHelper.m_EnvelopeHideDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)msoEnvelopeVBEvents_SinkHelper);
			}
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x00003438 File Offset: 0x00002438
		public void remove_EnvelopeHide(IMsoEnvelopeVBEvents_EnvelopeHideEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper;
						for (;;)
						{
							msoEnvelopeVBEvents_SinkHelper = (IMsoEnvelopeVBEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (msoEnvelopeVBEvents_SinkHelper.m_EnvelopeHideDelegate != null && ((msoEnvelopeVBEvents_SinkHelper.m_EnvelopeHideDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(msoEnvelopeVBEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011CA RID: 4554 RVA: 0x00003548 File Offset: 0x00002548
		public IMsoEnvelopeVBEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x00003570 File Offset: 0x00002570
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
								IMsoEnvelopeVBEvents_SinkHelper msoEnvelopeVBEvents_SinkHelper = (IMsoEnvelopeVBEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(msoEnvelopeVBEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011CC RID: 4556 RVA: 0x00003634 File Offset: 0x00002634
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000B73 RID: 2931
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000B74 RID: 2932
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000B75 RID: 2933
		private IConnectionPoint m_ConnectionPoint;
	}
}
