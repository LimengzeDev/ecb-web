using System;
using System.Threading;

namespace System.Net.Sockets
{
	// Token: 0x0200038D RID: 909
	internal class OverlappedCache
	{
		// Token: 0x0600221F RID: 8735 RVA: 0x000A331E File Offset: 0x000A151E
		internal OverlappedCache(Overlapped overlapped, object[] pinnedObjectsArray, IOCompletionCallback callback)
		{
			this.m_Overlapped = overlapped;
			this.m_PinnedObjects = pinnedObjectsArray;
			this.m_PinnedObjectsArray = pinnedObjectsArray;
			this.m_NativeOverlapped = new SafeNativeOverlapped(overlapped.UnsafePack(callback, pinnedObjectsArray));
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x000A334E File Offset: 0x000A154E
		internal OverlappedCache(Overlapped overlapped, object pinnedObjects, IOCompletionCallback callback, bool alreadyTriedCast)
		{
			this.m_Overlapped = overlapped;
			this.m_PinnedObjects = pinnedObjects;
			this.m_PinnedObjectsArray = (alreadyTriedCast ? null : NclConstants.EmptyObjectArray);
			this.m_NativeOverlapped = new SafeNativeOverlapped(overlapped.UnsafePack(callback, pinnedObjects));
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x000A3389 File Offset: 0x000A1589
		internal Overlapped Overlapped
		{
			get
			{
				return this.m_Overlapped;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x000A3391 File Offset: 0x000A1591
		internal SafeNativeOverlapped NativeOverlapped
		{
			get
			{
				return this.m_NativeOverlapped;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x000A3399 File Offset: 0x000A1599
		internal object PinnedObjects
		{
			get
			{
				return this.m_PinnedObjects;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x000A33A4 File Offset: 0x000A15A4
		internal object[] PinnedObjectsArray
		{
			get
			{
				object[] array = this.m_PinnedObjectsArray;
				if (array != null && array.Length == 0)
				{
					array = (this.m_PinnedObjects as object[]);
					if (array != null && array.Length == 0)
					{
						this.m_PinnedObjectsArray = null;
					}
					else
					{
						this.m_PinnedObjectsArray = array;
					}
				}
				return this.m_PinnedObjectsArray;
			}
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x000A33E8 File Offset: 0x000A15E8
		internal void Free()
		{
			this.InternalFree();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x000A33F6 File Offset: 0x000A15F6
		private void InternalFree()
		{
			this.m_Overlapped = null;
			this.m_PinnedObjects = null;
			if (this.m_NativeOverlapped != null)
			{
				if (!this.m_NativeOverlapped.IsInvalid)
				{
					this.m_NativeOverlapped.Dispose();
				}
				this.m_NativeOverlapped = null;
			}
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x000A3430 File Offset: 0x000A1630
		internal static void InterlockedFree(ref OverlappedCache overlappedCache)
		{
			OverlappedCache overlappedCache2 = (overlappedCache == null) ? null : Interlocked.Exchange<OverlappedCache>(ref overlappedCache, null);
			if (overlappedCache2 != null)
			{
				overlappedCache2.Free();
			}
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x000A3458 File Offset: 0x000A1658
		~OverlappedCache()
		{
			if (!NclUtilities.HasShutdownStarted)
			{
				this.InternalFree();
			}
		}

		// Token: 0x04001F49 RID: 8009
		internal Overlapped m_Overlapped;

		// Token: 0x04001F4A RID: 8010
		internal SafeNativeOverlapped m_NativeOverlapped;

		// Token: 0x04001F4B RID: 8011
		internal object m_PinnedObjects;

		// Token: 0x04001F4C RID: 8012
		internal object[] m_PinnedObjectsArray;
	}
}
