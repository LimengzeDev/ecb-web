using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000117 RID: 279
	internal struct InterlockedGate
	{
		// Token: 0x06000B11 RID: 2833 RVA: 0x0003D0C4 File Offset: 0x0003B2C4
		internal void Reset()
		{
			this.m_State = 0;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0003D0D0 File Offset: 0x0003B2D0
		internal bool Trigger(bool exclusive)
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 2, 0);
			if (exclusive && (num == 1 || num == 2))
			{
				throw new InternalException();
			}
			return num == 0;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0003D100 File Offset: 0x0003B300
		internal bool StartTriggering(bool exclusive)
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 1, 0);
			if (exclusive && (num == 1 || num == 2))
			{
				throw new InternalException();
			}
			return num == 0;
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0003D130 File Offset: 0x0003B330
		internal void FinishTriggering()
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 2, 1);
			if (num != 1)
			{
				throw new InternalException();
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0003D158 File Offset: 0x0003B358
		internal bool StartSignaling(bool exclusive)
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 3, 2);
			if (exclusive && (num == 3 || num == 4))
			{
				throw new InternalException();
			}
			return num == 2;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0003D188 File Offset: 0x0003B388
		internal void FinishSignaling()
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 4, 3);
			if (num != 3)
			{
				throw new InternalException();
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0003D1B0 File Offset: 0x0003B3B0
		internal bool Complete()
		{
			int num = Interlocked.CompareExchange(ref this.m_State, 5, 4);
			return num == 4;
		}

		// Token: 0x04000F5A RID: 3930
		private int m_State;

		// Token: 0x04000F5B RID: 3931
		internal const int Open = 0;

		// Token: 0x04000F5C RID: 3932
		internal const int Triggering = 1;

		// Token: 0x04000F5D RID: 3933
		internal const int Triggered = 2;

		// Token: 0x04000F5E RID: 3934
		internal const int Signaling = 3;

		// Token: 0x04000F5F RID: 3935
		internal const int Signaled = 4;

		// Token: 0x04000F60 RID: 3936
		internal const int Completed = 5;
	}
}
