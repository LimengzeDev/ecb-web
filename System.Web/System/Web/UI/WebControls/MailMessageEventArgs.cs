using System;
using System.Net.Mail;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000468 RID: 1128
	public class MailMessageEventArgs : LoginCancelEventArgs
	{
		// Token: 0x060036E3 RID: 14051 RVA: 0x000B1868 File Offset: 0x000AFA68
		public MailMessageEventArgs(MailMessage message)
		{
			this._message = message;
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x060036E4 RID: 14052 RVA: 0x000B1877 File Offset: 0x000AFA77
		public MailMessage Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x04002226 RID: 8742
		private MailMessage _message;
	}
}
