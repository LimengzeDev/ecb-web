using System;

namespace System.Windows.Forms
{
	// Token: 0x02000311 RID: 785
	public class PowerStatus
	{
		// Token: 0x06002F9F RID: 12191 RVA: 0x000027DB File Offset: 0x000009DB
		internal PowerStatus()
		{
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06002FA0 RID: 12192 RVA: 0x000DB478 File Offset: 0x000D9678
		public PowerLineStatus PowerLineStatus
		{
			get
			{
				this.UpdateSystemPowerStatus();
				return (PowerLineStatus)this.systemPowerStatus.ACLineStatus;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x000DB48B File Offset: 0x000D968B
		public BatteryChargeStatus BatteryChargeStatus
		{
			get
			{
				this.UpdateSystemPowerStatus();
				return (BatteryChargeStatus)this.systemPowerStatus.BatteryFlag;
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06002FA2 RID: 12194 RVA: 0x000DB49E File Offset: 0x000D969E
		public int BatteryFullLifetime
		{
			get
			{
				this.UpdateSystemPowerStatus();
				return this.systemPowerStatus.BatteryFullLifeTime;
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x000DB4B4 File Offset: 0x000D96B4
		public float BatteryLifePercent
		{
			get
			{
				this.UpdateSystemPowerStatus();
				float num = (float)this.systemPowerStatus.BatteryLifePercent / 100f;
				if (num <= 1f)
				{
					return num;
				}
				return 1f;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002FA4 RID: 12196 RVA: 0x000DB4E9 File Offset: 0x000D96E9
		public int BatteryLifeRemaining
		{
			get
			{
				this.UpdateSystemPowerStatus();
				return this.systemPowerStatus.BatteryLifeTime;
			}
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x000DB4FC File Offset: 0x000D96FC
		private void UpdateSystemPowerStatus()
		{
			UnsafeNativeMethods.GetSystemPowerStatus(ref this.systemPowerStatus);
		}

		// Token: 0x04001D98 RID: 7576
		private NativeMethods.SYSTEM_POWER_STATUS systemPowerStatus;
	}
}
