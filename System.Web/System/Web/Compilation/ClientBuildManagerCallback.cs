using System;
using System.CodeDom.Compiler;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	// Token: 0x0200082D RID: 2093
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class ClientBuildManagerCallback : MarshalByRefObject
	{
		// Token: 0x060063F6 RID: 25590 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ReportCompilerError(CompilerError error)
		{
		}

		// Token: 0x060063F7 RID: 25591 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ReportParseError(ParserError error)
		{
		}

		// Token: 0x060063F8 RID: 25592 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ReportProgress(string message)
		{
		}

		// Token: 0x060063F9 RID: 25593 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object InitializeLifetimeService()
		{
			return null;
		}
	}
}
