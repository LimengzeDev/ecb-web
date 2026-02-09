using System;

namespace System.IO.Compression
{
	// Token: 0x02000434 RID: 1076
	internal class Match
	{
		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x000B9512 File Offset: 0x000B7712
		// (set) Token: 0x0600284D RID: 10317 RVA: 0x000B951A File Offset: 0x000B771A
		internal MatchState State
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = value;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x000B9523 File Offset: 0x000B7723
		// (set) Token: 0x0600284F RID: 10319 RVA: 0x000B952B File Offset: 0x000B772B
		internal int Position
		{
			get
			{
				return this.pos;
			}
			set
			{
				this.pos = value;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x000B9534 File Offset: 0x000B7734
		// (set) Token: 0x06002851 RID: 10321 RVA: 0x000B953C File Offset: 0x000B773C
		internal int Length
		{
			get
			{
				return this.len;
			}
			set
			{
				this.len = value;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002852 RID: 10322 RVA: 0x000B9545 File Offset: 0x000B7745
		// (set) Token: 0x06002853 RID: 10323 RVA: 0x000B954D File Offset: 0x000B774D
		internal byte Symbol
		{
			get
			{
				return this.symbol;
			}
			set
			{
				this.symbol = value;
			}
		}

		// Token: 0x04002210 RID: 8720
		private MatchState state;

		// Token: 0x04002211 RID: 8721
		private int pos;

		// Token: 0x04002212 RID: 8722
		private int len;

		// Token: 0x04002213 RID: 8723
		private byte symbol;
	}
}
