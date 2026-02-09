using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000397 RID: 919
	public class CommandEventArgs : EventArgs
	{
		// Token: 0x06002BF1 RID: 11249 RVA: 0x0008F4C8 File Offset: 0x0008D6C8
		public CommandEventArgs(CommandEventArgs e) : this(e.CommandName, e.CommandArgument)
		{
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x0008F4DC File Offset: 0x0008D6DC
		public CommandEventArgs(string commandName, object argument)
		{
			this.commandName = commandName;
			this.argument = argument;
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x0008F4F2 File Offset: 0x0008D6F2
		public string CommandName
		{
			get
			{
				return this.commandName;
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002BF4 RID: 11252 RVA: 0x0008F4FA File Offset: 0x0008D6FA
		public object CommandArgument
		{
			get
			{
				return this.argument;
			}
		}

		// Token: 0x04001F26 RID: 7974
		private string commandName;

		// Token: 0x04001F27 RID: 7975
		private object argument;
	}
}
