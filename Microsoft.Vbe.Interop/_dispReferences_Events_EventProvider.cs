using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200005C RID: 92
	internal sealed class _dispReferences_Events_EventProvider : _dispReferences_Events_Event, IDisposable
	{
		// Token: 0x060001DD RID: 477 RVA: 0x000020E8 File Offset: 0x000010E8
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				4,
				56,
				222,
				205,
				100,
				32,
				207,
				17,
				134,
				127,
				0,
				170,
				0,
				95,
				243,
				74
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000021FC File Offset: 0x000011FC
		public void add_ItemAdded(_dispReferences_Events_ItemAddedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper = new _dispReferences_Events_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dispReferences_Events_SinkHelper, out dwCookie);
				dispReferences_Events_SinkHelper.m_dwCookie = dwCookie;
				dispReferences_Events_SinkHelper.m_ItemAddedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dispReferences_Events_SinkHelper);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000228C File Offset: 0x0000128C
		public void remove_ItemAdded(_dispReferences_Events_ItemAddedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper;
						for (;;)
						{
							dispReferences_Events_SinkHelper = (_dispReferences_Events_SinkHelper)this.m_aEventSinkHelpers[num];
							if (dispReferences_Events_SinkHelper.m_ItemAddedDelegate != null && ((dispReferences_Events_SinkHelper.m_ItemAddedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(dispReferences_Events_SinkHelper.m_dwCookie);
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

		// Token: 0x060001E0 RID: 480 RVA: 0x0000239C File Offset: 0x0000139C
		public void add_ItemRemoved(_dispReferences_Events_ItemRemovedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper = new _dispReferences_Events_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dispReferences_Events_SinkHelper, out dwCookie);
				dispReferences_Events_SinkHelper.m_dwCookie = dwCookie;
				dispReferences_Events_SinkHelper.m_ItemRemovedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dispReferences_Events_SinkHelper);
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000242C File Offset: 0x0000142C
		public void remove_ItemRemoved(_dispReferences_Events_ItemRemovedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper;
						for (;;)
						{
							dispReferences_Events_SinkHelper = (_dispReferences_Events_SinkHelper)this.m_aEventSinkHelpers[num];
							if (dispReferences_Events_SinkHelper.m_ItemRemovedDelegate != null && ((dispReferences_Events_SinkHelper.m_ItemRemovedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(dispReferences_Events_SinkHelper.m_dwCookie);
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

		// Token: 0x060001E2 RID: 482 RVA: 0x0000253C File Offset: 0x0000153C
		public _dispReferences_Events_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00002564 File Offset: 0x00001564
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
								_dispReferences_Events_SinkHelper dispReferences_Events_SinkHelper = (_dispReferences_Events_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(dispReferences_Events_SinkHelper.m_dwCookie);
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

		// Token: 0x060001E4 RID: 484 RVA: 0x00002628 File Offset: 0x00001628
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000040 RID: 64
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000041 RID: 65
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000042 RID: 66
		private IConnectionPoint m_ConnectionPoint;
	}
}
