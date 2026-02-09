using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text.RegularExpressions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005D6 RID: 1494
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignerVerb : MenuCommand
	{
		// Token: 0x0600378D RID: 14221 RVA: 0x000EFC2F File Offset: 0x000EDE2F
		public DesignerVerb(string text, EventHandler handler) : base(handler, StandardCommands.VerbFirst)
		{
			this.Properties["Text"] = ((text == null) ? null : Regex.Replace(text, "\\(\\&.\\)", ""));
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x000EFC63 File Offset: 0x000EDE63
		public DesignerVerb(string text, EventHandler handler, CommandID startCommandID) : base(handler, startCommandID)
		{
			this.Properties["Text"] = ((text == null) ? null : Regex.Replace(text, "\\(\\&.\\)", ""));
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x0600378F RID: 14223 RVA: 0x000EFC94 File Offset: 0x000EDE94
		// (set) Token: 0x06003790 RID: 14224 RVA: 0x000EFCC1 File Offset: 0x000EDEC1
		public string Description
		{
			get
			{
				object obj = this.Properties["Description"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.Properties["Description"] = value;
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06003791 RID: 14225 RVA: 0x000EFCD4 File Offset: 0x000EDED4
		public string Text
		{
			get
			{
				object obj = this.Properties["Text"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x000EFD01 File Offset: 0x000EDF01
		public override string ToString()
		{
			return this.Text + " : " + base.ToString();
		}
	}
}
