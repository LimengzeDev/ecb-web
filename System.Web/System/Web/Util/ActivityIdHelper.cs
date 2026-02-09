using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x020001CB RID: 459
	internal sealed class ActivityIdHelper
	{
		// Token: 0x06001763 RID: 5987 RVA: 0x000495ED File Offset: 0x000477ED
		private ActivityIdHelper(ActivityIdHelper.GetCurrentDelegate getCurrentDel, ActivityIdHelper.SetAndDestroyDelegate setAndDestroyDel, ActivityIdHelper.SetAndPreserveDelegate setAndPreserveDel)
		{
			this._getCurrentDel = getCurrentDel;
			this._setAndDestroyDel = setAndDestroyDel;
			this._setAndPreserveDel = setAndPreserveDel;
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x0004960A File Offset: 0x0004780A
		public Guid CurrentThreadActivityId
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._getCurrentDel();
			}
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x00049618 File Offset: 0x00047818
		private static ActivityIdHelper GetSingleton()
		{
			try
			{
				ActivityIdHelper.GetCurrentDelegate getCurrentDelegate = (ActivityIdHelper.GetCurrentDelegate)Delegate.CreateDelegate(typeof(ActivityIdHelper.GetCurrentDelegate), typeof(EventSource), "get_CurrentThreadActivityId", false, false);
				ActivityIdHelper.SetAndDestroyDelegate setAndDestroyDelegate = (ActivityIdHelper.SetAndDestroyDelegate)Delegate.CreateDelegate(typeof(ActivityIdHelper.SetAndDestroyDelegate), typeof(EventSource), "SetCurrentThreadActivityId", false, false);
				ActivityIdHelper.SetAndPreserveDelegate setAndPreserveDelegate = (ActivityIdHelper.SetAndPreserveDelegate)Delegate.CreateDelegate(typeof(ActivityIdHelper.SetAndPreserveDelegate), typeof(EventSource), "SetCurrentThreadActivityId", false, false);
				if (getCurrentDelegate != null && setAndDestroyDelegate != null && setAndPreserveDelegate != null)
				{
					return new ActivityIdHelper(getCurrentDelegate, setAndDestroyDelegate, setAndPreserveDelegate);
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x000496C4 File Offset: 0x000478C4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetCurrentThreadActivityId(Guid activityId)
		{
			this._setAndDestroyDel(activityId);
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x000496D2 File Offset: 0x000478D2
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetCurrentThreadActivityId(Guid activityId, out Guid oldActivityThatWillContinue)
		{
			this._setAndPreserveDel(activityId, out oldActivityThatWillContinue);
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x000496E4 File Offset: 0x000478E4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static Guid UnsafeCreateNewActivityId()
		{
			Guid baseGuid = ActivityIdHelper._baseGuid;
			*(long*)(&baseGuid) ^= Interlocked.Increment(ref ActivityIdHelper._counter);
			return baseGuid;
		}

		// Token: 0x04001707 RID: 5895
		internal static readonly ActivityIdHelper Instance = ActivityIdHelper.GetSingleton();

		// Token: 0x04001708 RID: 5896
		private static readonly Guid _baseGuid = Guid.NewGuid();

		// Token: 0x04001709 RID: 5897
		private static long _counter;

		// Token: 0x0400170A RID: 5898
		private readonly ActivityIdHelper.GetCurrentDelegate _getCurrentDel;

		// Token: 0x0400170B RID: 5899
		private readonly ActivityIdHelper.SetAndDestroyDelegate _setAndDestroyDel;

		// Token: 0x0400170C RID: 5900
		private readonly ActivityIdHelper.SetAndPreserveDelegate _setAndPreserveDel;

		// Token: 0x02000935 RID: 2357
		// (Invoke) Token: 0x06006952 RID: 26962
		private delegate Guid GetCurrentDelegate();

		// Token: 0x02000936 RID: 2358
		// (Invoke) Token: 0x06006956 RID: 26966
		private delegate void SetAndDestroyDelegate(Guid activityId);

		// Token: 0x02000937 RID: 2359
		// (Invoke) Token: 0x0600695A RID: 26970
		private delegate void SetAndPreserveDelegate(Guid activityId, out Guid oldActivityThatWillContinue);
	}
}
