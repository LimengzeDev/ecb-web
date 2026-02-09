using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000491 RID: 1169
	[SwitchLevel(typeof(bool))]
	public class BooleanSwitch : Switch
	{
		// Token: 0x06002B4A RID: 11082 RVA: 0x000C496B File Offset: 0x000C2B6B
		public BooleanSwitch(string displayName, string description) : base(displayName, description)
		{
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x000C4975 File Offset: 0x000C2B75
		public BooleanSwitch(string displayName, string description, string defaultSwitchValue) : base(displayName, description, defaultSwitchValue)
		{
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06002B4C RID: 11084 RVA: 0x000C4980 File Offset: 0x000C2B80
		// (set) Token: 0x06002B4D RID: 11085 RVA: 0x000C498D File Offset: 0x000C2B8D
		public bool Enabled
		{
			get
			{
				return base.SwitchSetting != 0;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				base.SwitchSetting = (value ? 1 : 0);
			}
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x000C499C File Offset: 0x000C2B9C
		protected override void OnValueChanged()
		{
			bool flag;
			if (bool.TryParse(base.Value, out flag))
			{
				base.SwitchSetting = (flag ? 1 : 0);
				return;
			}
			base.OnValueChanged();
		}
	}
}
