using System;
using System.Data.Common;

namespace System.Data.ProviderBase
{
	// Token: 0x020002CF RID: 719
	internal class TimeoutTimer
	{
		// Token: 0x06002B5D RID: 11101 RVA: 0x0011EB38 File Offset: 0x0011DF38
		internal static TimeoutTimer StartSecondsTimeout(int seconds)
		{
			TimeoutTimer timeoutTimer = new TimeoutTimer();
			timeoutTimer.SetTimeoutSeconds(seconds);
			return timeoutTimer;
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x0011EB54 File Offset: 0x0011DF54
		internal static TimeoutTimer StartMillisecondsTimeout(long milliseconds)
		{
			TimeoutTimer timeoutTimer = new TimeoutTimer();
			timeoutTimer._originalTimerTicks = milliseconds * 10000L;
			timeoutTimer._timerExpire = checked(ADP.TimerCurrent() + timeoutTimer._originalTimerTicks);
			timeoutTimer._isInfiniteTimeout = false;
			return timeoutTimer;
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x0011EB90 File Offset: 0x0011DF90
		internal void SetTimeoutSeconds(int seconds)
		{
			if (TimeoutTimer.InfiniteTimeout == (long)seconds)
			{
				this._isInfiniteTimeout = true;
				return;
			}
			this._originalTimerTicks = ADP.TimerFromSeconds(seconds);
			this._timerExpire = checked(ADP.TimerCurrent() + this._originalTimerTicks);
			this._isInfiniteTimeout = false;
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x0011EBD4 File Offset: 0x0011DFD4
		internal void Reset()
		{
			if (TimeoutTimer.InfiniteTimeout == this._originalTimerTicks)
			{
				this._isInfiniteTimeout = true;
				return;
			}
			this._timerExpire = checked(ADP.TimerCurrent() + this._originalTimerTicks);
			this._isInfiniteTimeout = false;
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06002B61 RID: 11105 RVA: 0x0011EC10 File Offset: 0x0011E010
		internal bool IsExpired
		{
			get
			{
				return !this.IsInfinite && ADP.TimerHasExpired(this._timerExpire);
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06002B62 RID: 11106 RVA: 0x0011EC34 File Offset: 0x0011E034
		internal bool IsInfinite
		{
			get
			{
				return this._isInfiniteTimeout;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06002B63 RID: 11107 RVA: 0x0011EC48 File Offset: 0x0011E048
		internal long LegacyTimerExpire
		{
			get
			{
				if (!this._isInfiniteTimeout)
				{
					return this._timerExpire;
				}
				return long.MaxValue;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x0011EC70 File Offset: 0x0011E070
		internal long MillisecondsRemaining
		{
			get
			{
				long num;
				if (this._isInfiniteTimeout)
				{
					num = long.MaxValue;
				}
				else
				{
					num = ADP.TimerRemainingMilliseconds(this._timerExpire);
					if (0L > num)
					{
						num = 0L;
					}
				}
				return num;
			}
		}

		// Token: 0x04001BBE RID: 7102
		private long _timerExpire;

		// Token: 0x04001BBF RID: 7103
		private bool _isInfiniteTimeout;

		// Token: 0x04001BC0 RID: 7104
		private long _originalTimerTicks;

		// Token: 0x04001BC1 RID: 7105
		internal static readonly long InfiniteTimeout;
	}
}
