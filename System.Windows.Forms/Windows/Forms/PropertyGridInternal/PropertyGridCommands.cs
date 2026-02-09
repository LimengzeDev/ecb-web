using System;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000493 RID: 1171
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class PropertyGridCommands
	{
		// Token: 0x04003373 RID: 13171
		protected static readonly Guid wfcMenuGroup = new Guid("{a72bd644-1979-4cbc-a620-ea4112198a66}");

		// Token: 0x04003374 RID: 13172
		protected static readonly Guid wfcMenuCommand = new Guid("{5a51cf82-7619-4a5d-b054-47f438425aa7}");

		// Token: 0x04003375 RID: 13173
		public static readonly CommandID Reset = new CommandID(PropertyGridCommands.wfcMenuCommand, 12288);

		// Token: 0x04003376 RID: 13174
		public static readonly CommandID Description = new CommandID(PropertyGridCommands.wfcMenuCommand, 12289);

		// Token: 0x04003377 RID: 13175
		public static readonly CommandID Hide = new CommandID(PropertyGridCommands.wfcMenuCommand, 12290);

		// Token: 0x04003378 RID: 13176
		public static readonly CommandID Commands = new CommandID(PropertyGridCommands.wfcMenuCommand, 12304);
	}
}
