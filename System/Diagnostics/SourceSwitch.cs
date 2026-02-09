using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004A3 RID: 1187
	public class SourceSwitch : Switch
	{
		// Token: 0x06002BF5 RID: 11253 RVA: 0x000C677F File Offset: 0x000C497F
		public SourceSwitch(string name) : base(name, string.Empty)
		{
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000C678D File Offset: 0x000C498D
		public SourceSwitch(string displayName, string defaultSwitchValue) : base(displayName, string.Empty, defaultSwitchValue)
		{
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x000C679C File Offset: 0x000C499C
		// (set) Token: 0x06002BF8 RID: 11256 RVA: 0x000C67A4 File Offset: 0x000C49A4
		public SourceLevels Level
		{
			get
			{
				return (SourceLevels)base.SwitchSetting;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				base.SwitchSetting = (int)value;
			}
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x000C67AD File Offset: 0x000C49AD
		public bool ShouldTrace(TraceEventType eventType)
		{
			return (base.SwitchSetting & (int)eventType) != 0;
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x000C67BA File Offset: 0x000C49BA
		protected override void OnValueChanged()
		{
			base.SwitchSetting = (int)Enum.Parse(typeof(SourceLevels), base.Value, true);
		}
	}
}
