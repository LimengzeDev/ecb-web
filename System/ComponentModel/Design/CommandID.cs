using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005C9 RID: 1481
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class CommandID
	{
		// Token: 0x0600374D RID: 14157 RVA: 0x000EF830 File Offset: 0x000EDA30
		public CommandID(Guid menuGroup, int commandID)
		{
			this.menuGroup = menuGroup;
			this.commandID = commandID;
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x0600374E RID: 14158 RVA: 0x000EF846 File Offset: 0x000EDA46
		public virtual int ID
		{
			get
			{
				return this.commandID;
			}
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x000EF850 File Offset: 0x000EDA50
		public override bool Equals(object obj)
		{
			if (!(obj is CommandID))
			{
				return false;
			}
			CommandID commandID = (CommandID)obj;
			return commandID.menuGroup.Equals(this.menuGroup) && commandID.commandID == this.commandID;
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x000EF894 File Offset: 0x000EDA94
		public override int GetHashCode()
		{
			return this.menuGroup.GetHashCode() << 2 | this.commandID;
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06003751 RID: 14161 RVA: 0x000EF8BE File Offset: 0x000EDABE
		public virtual Guid Guid
		{
			get
			{
				return this.menuGroup;
			}
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x000EF8C8 File Offset: 0x000EDAC8
		public override string ToString()
		{
			return this.menuGroup.ToString() + " : " + this.commandID.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x04002AC9 RID: 10953
		private readonly Guid menuGroup;

		// Token: 0x04002ACA RID: 10954
		private readonly int commandID;
	}
}
