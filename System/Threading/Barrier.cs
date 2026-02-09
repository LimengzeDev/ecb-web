using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x020003D5 RID: 981
	[ComVisible(false)]
	[DebuggerDisplay("Participant Count={ParticipantCount},Participants Remaining={ParticipantsRemaining}")]
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public class Barrier : IDisposable
	{
		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x000AF110 File Offset: 0x000AD310
		[__DynamicallyInvokable]
		public int ParticipantsRemaining
		{
			[__DynamicallyInvokable]
			get
			{
				int currentTotalCount = this.m_currentTotalCount;
				int num = currentTotalCount & 32767;
				int num2 = (currentTotalCount & 2147418112) >> 16;
				return num - num2;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x000AF13C File Offset: 0x000AD33C
		[__DynamicallyInvokable]
		public int ParticipantCount
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_currentTotalCount & 32767;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x060025B9 RID: 9657 RVA: 0x000AF14C File Offset: 0x000AD34C
		// (set) Token: 0x060025BA RID: 9658 RVA: 0x000AF159 File Offset: 0x000AD359
		[__DynamicallyInvokable]
		public long CurrentPhaseNumber
		{
			[__DynamicallyInvokable]
			get
			{
				return Volatile.Read(ref this.m_currentPhase);
			}
			internal set
			{
				Volatile.Write(ref this.m_currentPhase, value);
			}
		}

		// Token: 0x060025BB RID: 9659 RVA: 0x000AF167 File Offset: 0x000AD367
		[__DynamicallyInvokable]
		public Barrier(int participantCount) : this(participantCount, null)
		{
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x000AF174 File Offset: 0x000AD374
		[__DynamicallyInvokable]
		public Barrier(int participantCount, Action<Barrier> postPhaseAction)
		{
			if (participantCount < 0 || participantCount > 32767)
			{
				throw new ArgumentOutOfRangeException("participantCount", participantCount, SR.GetString("Barrier_ctor_ArgumentOutOfRange"));
			}
			this.m_currentTotalCount = participantCount;
			this.m_postPhaseAction = postPhaseAction;
			this.m_oddEvent = new ManualResetEventSlim(true);
			this.m_evenEvent = new ManualResetEventSlim(false);
			if (postPhaseAction != null && !ExecutionContext.IsFlowSuppressed())
			{
				this.m_ownerThreadContext = ExecutionContext.Capture();
			}
			this.m_actionCallerID = 0;
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x000AF1F2 File Offset: 0x000AD3F2
		private void GetCurrentTotal(int currentTotal, out int current, out int total, out bool sense)
		{
			total = (currentTotal & 32767);
			current = (currentTotal & 2147418112) >> 16;
			sense = ((currentTotal & int.MinValue) == 0);
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x000AF21C File Offset: 0x000AD41C
		private bool SetCurrentTotal(int currentTotal, int current, int total, bool sense)
		{
			int num = current << 16 | total;
			if (!sense)
			{
				num |= int.MinValue;
			}
			return Interlocked.CompareExchange(ref this.m_currentTotalCount, num, currentTotal) == currentTotal;
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x000AF24C File Offset: 0x000AD44C
		[__DynamicallyInvokable]
		public long AddParticipant()
		{
			long result;
			try
			{
				result = this.AddParticipants(1);
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new InvalidOperationException(SR.GetString("Barrier_AddParticipants_Overflow_ArgumentOutOfRange"));
			}
			return result;
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x000AF288 File Offset: 0x000AD488
		[__DynamicallyInvokable]
		public long AddParticipants(int participantCount)
		{
			this.ThrowIfDisposed();
			if (participantCount < 1)
			{
				throw new ArgumentOutOfRangeException("participantCount", participantCount, SR.GetString("Barrier_AddParticipants_NonPositive_ArgumentOutOfRange"));
			}
			if (participantCount > 32767)
			{
				throw new ArgumentOutOfRangeException("participantCount", SR.GetString("Barrier_AddParticipants_Overflow_ArgumentOutOfRange"));
			}
			if (this.m_actionCallerID != 0 && Thread.CurrentThread.ManagedThreadId == this.m_actionCallerID)
			{
				throw new InvalidOperationException(SR.GetString("Barrier_InvalidOperation_CalledFromPHA"));
			}
			SpinWait spinWait = default(SpinWait);
			bool flag;
			for (;;)
			{
				int currentTotalCount = this.m_currentTotalCount;
				int current;
				int num;
				this.GetCurrentTotal(currentTotalCount, out current, out num, out flag);
				if (participantCount + num > 32767)
				{
					break;
				}
				if (this.SetCurrentTotal(currentTotalCount, current, num + participantCount, flag))
				{
					goto Block_6;
				}
				spinWait.SpinOnce();
			}
			throw new ArgumentOutOfRangeException("participantCount", SR.GetString("Barrier_AddParticipants_Overflow_ArgumentOutOfRange"));
			Block_6:
			long currentPhaseNumber = this.CurrentPhaseNumber;
			long num2 = (flag != (currentPhaseNumber % 2L == 0L)) ? (currentPhaseNumber + 1L) : currentPhaseNumber;
			if (num2 != currentPhaseNumber)
			{
				if (flag)
				{
					this.m_oddEvent.Wait();
				}
				else
				{
					this.m_evenEvent.Wait();
				}
			}
			else if (flag && this.m_evenEvent.IsSet)
			{
				this.m_evenEvent.Reset();
			}
			else if (!flag && this.m_oddEvent.IsSet)
			{
				this.m_oddEvent.Reset();
			}
			return num2;
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x000AF3DC File Offset: 0x000AD5DC
		[__DynamicallyInvokable]
		public void RemoveParticipant()
		{
			this.RemoveParticipants(1);
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x000AF3E8 File Offset: 0x000AD5E8
		[__DynamicallyInvokable]
		public void RemoveParticipants(int participantCount)
		{
			this.ThrowIfDisposed();
			if (participantCount < 1)
			{
				throw new ArgumentOutOfRangeException("participantCount", participantCount, SR.GetString("Barrier_RemoveParticipants_NonPositive_ArgumentOutOfRange"));
			}
			if (this.m_actionCallerID != 0 && Thread.CurrentThread.ManagedThreadId == this.m_actionCallerID)
			{
				throw new InvalidOperationException(SR.GetString("Barrier_InvalidOperation_CalledFromPHA"));
			}
			SpinWait spinWait = default(SpinWait);
			bool flag;
			for (;;)
			{
				int currentTotalCount = this.m_currentTotalCount;
				int num;
				int num2;
				this.GetCurrentTotal(currentTotalCount, out num, out num2, out flag);
				if (num2 < participantCount)
				{
					break;
				}
				if (num2 - participantCount < num)
				{
					goto Block_5;
				}
				int num3 = num2 - participantCount;
				if (num3 > 0 && num == num3)
				{
					if (this.SetCurrentTotal(currentTotalCount, 0, num2 - participantCount, !flag))
					{
						goto Block_8;
					}
				}
				else if (this.SetCurrentTotal(currentTotalCount, num, num2 - participantCount, flag))
				{
					return;
				}
				spinWait.SpinOnce();
			}
			throw new ArgumentOutOfRangeException("participantCount", SR.GetString("Barrier_RemoveParticipants_ArgumentOutOfRange"));
			Block_5:
			throw new InvalidOperationException(SR.GetString("Barrier_RemoveParticipants_InvalidOperation"));
			Block_8:
			this.FinishPhase(flag);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x000AF4D8 File Offset: 0x000AD6D8
		[__DynamicallyInvokable]
		public void SignalAndWait()
		{
			this.SignalAndWait(default(CancellationToken));
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x000AF4F4 File Offset: 0x000AD6F4
		[__DynamicallyInvokable]
		public void SignalAndWait(CancellationToken cancellationToken)
		{
			this.SignalAndWait(-1, cancellationToken);
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000AF500 File Offset: 0x000AD700
		[__DynamicallyInvokable]
		public bool SignalAndWait(TimeSpan timeout)
		{
			return this.SignalAndWait(timeout, default(CancellationToken));
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000AF520 File Offset: 0x000AD720
		[__DynamicallyInvokable]
		public bool SignalAndWait(TimeSpan timeout, CancellationToken cancellationToken)
		{
			long num = (long)timeout.TotalMilliseconds;
			if (num < -1L || num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("timeout", timeout, SR.GetString("Barrier_SignalAndWait_ArgumentOutOfRange"));
			}
			return this.SignalAndWait((int)timeout.TotalMilliseconds, cancellationToken);
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x000AF570 File Offset: 0x000AD770
		[__DynamicallyInvokable]
		public bool SignalAndWait(int millisecondsTimeout)
		{
			return this.SignalAndWait(millisecondsTimeout, default(CancellationToken));
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000AF590 File Offset: 0x000AD790
		[__DynamicallyInvokable]
		public bool SignalAndWait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			this.ThrowIfDisposed();
			cancellationToken.ThrowIfCancellationRequested();
			if (millisecondsTimeout < -1)
			{
				throw new ArgumentOutOfRangeException("millisecondsTimeout", millisecondsTimeout, SR.GetString("Barrier_SignalAndWait_ArgumentOutOfRange"));
			}
			if (this.m_actionCallerID != 0 && Thread.CurrentThread.ManagedThreadId == this.m_actionCallerID)
			{
				throw new InvalidOperationException(SR.GetString("Barrier_InvalidOperation_CalledFromPHA"));
			}
			SpinWait spinWait = default(SpinWait);
			bool flag;
			long currentPhaseNumber;
			for (;;)
			{
				int currentTotalCount = this.m_currentTotalCount;
				int num;
				int num2;
				this.GetCurrentTotal(currentTotalCount, out num, out num2, out flag);
				currentPhaseNumber = this.CurrentPhaseNumber;
				if (num2 == 0)
				{
					break;
				}
				if (num == 0 && flag != (this.CurrentPhaseNumber % 2L == 0L))
				{
					goto Block_6;
				}
				if (num + 1 == num2)
				{
					if (this.SetCurrentTotal(currentTotalCount, 0, num2, !flag))
					{
						goto Block_8;
					}
				}
				else if (this.SetCurrentTotal(currentTotalCount, num + 1, num2, flag))
				{
					goto IL_107;
				}
				spinWait.SpinOnce();
			}
			throw new InvalidOperationException(SR.GetString("Barrier_SignalAndWait_InvalidOperation_ZeroTotal"));
			Block_6:
			throw new InvalidOperationException(SR.GetString("Barrier_SignalAndWait_InvalidOperation_ThreadsExceeded"));
			Block_8:
			if (CdsSyncEtwBCLProvider.Log.IsEnabled())
			{
				CdsSyncEtwBCLProvider.Log.Barrier_PhaseFinished(flag, this.CurrentPhaseNumber);
			}
			this.FinishPhase(flag);
			return true;
			IL_107:
			ManualResetEventSlim currentPhaseEvent = flag ? this.m_evenEvent : this.m_oddEvent;
			bool flag2 = false;
			bool flag3 = false;
			try
			{
				flag3 = this.DiscontinuousWait(currentPhaseEvent, millisecondsTimeout, cancellationToken, currentPhaseNumber);
			}
			catch (OperationCanceledException)
			{
				flag2 = true;
			}
			catch (ObjectDisposedException)
			{
				if (currentPhaseNumber >= this.CurrentPhaseNumber)
				{
					throw;
				}
				flag3 = true;
			}
			if (!flag3)
			{
				spinWait.Reset();
				for (;;)
				{
					int currentTotalCount = this.m_currentTotalCount;
					int num;
					int num2;
					bool flag4;
					this.GetCurrentTotal(currentTotalCount, out num, out num2, out flag4);
					if (currentPhaseNumber < this.CurrentPhaseNumber || flag != flag4)
					{
						break;
					}
					if (this.SetCurrentTotal(currentTotalCount, num - 1, num2, flag))
					{
						goto Block_14;
					}
					spinWait.SpinOnce();
				}
				this.WaitCurrentPhase(currentPhaseEvent, currentPhaseNumber);
				goto IL_1B4;
				Block_14:
				if (flag2)
				{
					throw new OperationCanceledException(SR.GetString("Common_OperationCanceled"), cancellationToken);
				}
				return false;
			}
			IL_1B4:
			if (this.m_exception != null)
			{
				throw new BarrierPostPhaseException(this.m_exception);
			}
			return true;
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x000AF784 File Offset: 0x000AD984
		[SecuritySafeCritical]
		private void FinishPhase(bool observedSense)
		{
			if (this.m_postPhaseAction != null)
			{
				try
				{
					this.m_actionCallerID = Thread.CurrentThread.ManagedThreadId;
					if (this.m_ownerThreadContext != null)
					{
						ExecutionContext ownerThreadContext = this.m_ownerThreadContext;
						this.m_ownerThreadContext = this.m_ownerThreadContext.CreateCopy();
						ContextCallback contextCallback = Barrier.s_invokePostPhaseAction;
						if (contextCallback == null)
						{
							contextCallback = (Barrier.s_invokePostPhaseAction = new ContextCallback(Barrier.InvokePostPhaseAction));
						}
						ExecutionContext.Run(ownerThreadContext, contextCallback, this);
						ownerThreadContext.Dispose();
					}
					else
					{
						this.m_postPhaseAction(this);
					}
					this.m_exception = null;
					return;
				}
				catch (Exception exception)
				{
					this.m_exception = exception;
					return;
				}
				finally
				{
					this.m_actionCallerID = 0;
					this.SetResetEvents(observedSense);
					if (this.m_exception != null)
					{
						throw new BarrierPostPhaseException(this.m_exception);
					}
				}
			}
			this.SetResetEvents(observedSense);
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x000AF860 File Offset: 0x000ADA60
		[SecurityCritical]
		private static void InvokePostPhaseAction(object obj)
		{
			Barrier barrier = (Barrier)obj;
			barrier.m_postPhaseAction(barrier);
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x000AF880 File Offset: 0x000ADA80
		private void SetResetEvents(bool observedSense)
		{
			this.CurrentPhaseNumber += 1L;
			if (observedSense)
			{
				this.m_oddEvent.Reset();
				this.m_evenEvent.Set();
				return;
			}
			this.m_evenEvent.Reset();
			this.m_oddEvent.Set();
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x000AF8CC File Offset: 0x000ADACC
		private void WaitCurrentPhase(ManualResetEventSlim currentPhaseEvent, long observedPhase)
		{
			SpinWait spinWait = default(SpinWait);
			while (!currentPhaseEvent.IsSet && this.CurrentPhaseNumber - observedPhase <= 1L)
			{
				spinWait.SpinOnce();
			}
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x000AF900 File Offset: 0x000ADB00
		private bool DiscontinuousWait(ManualResetEventSlim currentPhaseEvent, int totalTimeout, CancellationToken token, long observedPhase)
		{
			int num = 100;
			int num2 = 10000;
			while (observedPhase == this.CurrentPhaseNumber)
			{
				int num3 = (totalTimeout == -1) ? num : Math.Min(num, totalTimeout);
				if (currentPhaseEvent.Wait(num3, token))
				{
					return true;
				}
				if (totalTimeout != -1)
				{
					totalTimeout -= num3;
					if (totalTimeout <= 0)
					{
						return false;
					}
				}
				num = ((num >= num2) ? num2 : Math.Min(num << 1, num2));
			}
			this.WaitCurrentPhase(currentPhaseEvent, observedPhase);
			return true;
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x000AF967 File Offset: 0x000ADB67
		[__DynamicallyInvokable]
		public void Dispose()
		{
			if (this.m_actionCallerID != 0 && Thread.CurrentThread.ManagedThreadId == this.m_actionCallerID)
			{
				throw new InvalidOperationException(SR.GetString("Barrier_InvalidOperation_CalledFromPHA"));
			}
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x000AF9A0 File Offset: 0x000ADBA0
		[__DynamicallyInvokable]
		protected virtual void Dispose(bool disposing)
		{
			if (!this.m_disposed)
			{
				if (disposing)
				{
					this.m_oddEvent.Dispose();
					this.m_evenEvent.Dispose();
					if (this.m_ownerThreadContext != null)
					{
						this.m_ownerThreadContext.Dispose();
						this.m_ownerThreadContext = null;
					}
				}
				this.m_disposed = true;
			}
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x000AF9EF File Offset: 0x000ADBEF
		private void ThrowIfDisposed()
		{
			if (this.m_disposed)
			{
				throw new ObjectDisposedException("Barrier", SR.GetString("Barrier_Dispose"));
			}
		}

		// Token: 0x04002045 RID: 8261
		private volatile int m_currentTotalCount;

		// Token: 0x04002046 RID: 8262
		private const int CURRENT_MASK = 2147418112;

		// Token: 0x04002047 RID: 8263
		private const int TOTAL_MASK = 32767;

		// Token: 0x04002048 RID: 8264
		private const int SENSE_MASK = -2147483648;

		// Token: 0x04002049 RID: 8265
		private const int MAX_PARTICIPANTS = 32767;

		// Token: 0x0400204A RID: 8266
		private long m_currentPhase;

		// Token: 0x0400204B RID: 8267
		private bool m_disposed;

		// Token: 0x0400204C RID: 8268
		private ManualResetEventSlim m_oddEvent;

		// Token: 0x0400204D RID: 8269
		private ManualResetEventSlim m_evenEvent;

		// Token: 0x0400204E RID: 8270
		private ExecutionContext m_ownerThreadContext;

		// Token: 0x0400204F RID: 8271
		[SecurityCritical]
		private static ContextCallback s_invokePostPhaseAction;

		// Token: 0x04002050 RID: 8272
		private Action<Barrier> m_postPhaseAction;

		// Token: 0x04002051 RID: 8273
		private Exception m_exception;

		// Token: 0x04002052 RID: 8274
		private int m_actionCallerID;
	}
}
