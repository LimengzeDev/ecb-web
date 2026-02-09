using System;

namespace System.Windows.Forms
{
	// Token: 0x020002FE RID: 766
	public class NumericUpDownAcceleration
	{
		// Token: 0x06002E97 RID: 11927 RVA: 0x000D8BC8 File Offset: 0x000D6DC8
		public NumericUpDownAcceleration(int seconds, decimal increment)
		{
			if (seconds < 0)
			{
				throw new ArgumentOutOfRangeException("seconds", seconds, SR.GetString("NumericUpDownLessThanZeroError"));
			}
			if (increment < 0m)
			{
				throw new ArgumentOutOfRangeException("increment", increment, SR.GetString("NumericUpDownLessThanZeroError"));
			}
			this.seconds = seconds;
			this.increment = increment;
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002E98 RID: 11928 RVA: 0x000D8C30 File Offset: 0x000D6E30
		// (set) Token: 0x06002E99 RID: 11929 RVA: 0x000D8C38 File Offset: 0x000D6E38
		public int Seconds
		{
			get
			{
				return this.seconds;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("seconds", value, SR.GetString("NumericUpDownLessThanZeroError"));
				}
				this.seconds = value;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002E9A RID: 11930 RVA: 0x000D8C60 File Offset: 0x000D6E60
		// (set) Token: 0x06002E9B RID: 11931 RVA: 0x000D8C68 File Offset: 0x000D6E68
		public decimal Increment
		{
			get
			{
				return this.increment;
			}
			set
			{
				if (value < 0m)
				{
					throw new ArgumentOutOfRangeException("increment", value, SR.GetString("NumericUpDownLessThanZeroError"));
				}
				this.increment = value;
			}
		}

		// Token: 0x04001D3E RID: 7486
		private int seconds;

		// Token: 0x04001D3F RID: 7487
		private decimal increment;
	}
}
