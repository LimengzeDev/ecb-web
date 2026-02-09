using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004B6 RID: 1206
	[SwitchLevel(typeof(TraceLevel))]
	public class TraceSwitch : Switch
	{
		// Token: 0x06002D12 RID: 11538 RVA: 0x000CACB9 File Offset: 0x000C8EB9
		public TraceSwitch(string displayName, string description) : base(displayName, description)
		{
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x000CACC3 File Offset: 0x000C8EC3
		public TraceSwitch(string displayName, string description, string defaultSwitchValue) : base(displayName, description, defaultSwitchValue)
		{
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06002D14 RID: 11540 RVA: 0x000CACCE File Offset: 0x000C8ECE
		// (set) Token: 0x06002D15 RID: 11541 RVA: 0x000CACD6 File Offset: 0x000C8ED6
		public TraceLevel Level
		{
			get
			{
				return (TraceLevel)base.SwitchSetting;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				if (value < TraceLevel.Off || value > TraceLevel.Verbose)
				{
					throw new ArgumentException(SR.GetString("TraceSwitchInvalidLevel"));
				}
				base.SwitchSetting = (int)value;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06002D16 RID: 11542 RVA: 0x000CACF7 File Offset: 0x000C8EF7
		public bool TraceError
		{
			get
			{
				return this.Level >= TraceLevel.Error;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06002D17 RID: 11543 RVA: 0x000CAD05 File Offset: 0x000C8F05
		public bool TraceWarning
		{
			get
			{
				return this.Level >= TraceLevel.Warning;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002D18 RID: 11544 RVA: 0x000CAD13 File Offset: 0x000C8F13
		public bool TraceInfo
		{
			get
			{
				return this.Level >= TraceLevel.Info;
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x000CAD21 File Offset: 0x000C8F21
		public bool TraceVerbose
		{
			get
			{
				return this.Level == TraceLevel.Verbose;
			}
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x000CAD2C File Offset: 0x000C8F2C
		protected override void OnSwitchSettingChanged()
		{
			int switchSetting = base.SwitchSetting;
			if (switchSetting < 0)
			{
				Trace.WriteLine(SR.GetString("TraceSwitchLevelTooLow", new object[]
				{
					base.DisplayName
				}));
				base.SwitchSetting = 0;
				return;
			}
			if (switchSetting > 4)
			{
				Trace.WriteLine(SR.GetString("TraceSwitchLevelTooHigh", new object[]
				{
					base.DisplayName
				}));
				base.SwitchSetting = 4;
			}
		}

		// Token: 0x06002D1B RID: 11547 RVA: 0x000CAD93 File Offset: 0x000C8F93
		protected override void OnValueChanged()
		{
			base.SwitchSetting = (int)Enum.Parse(typeof(TraceLevel), base.Value, true);
		}
	}
}
