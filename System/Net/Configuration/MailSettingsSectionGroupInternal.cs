using System;

namespace System.Net.Configuration
{
	// Token: 0x02000338 RID: 824
	internal sealed class MailSettingsSectionGroupInternal
	{
		// Token: 0x06001D68 RID: 7528 RVA: 0x0008B96E File Offset: 0x00089B6E
		internal MailSettingsSectionGroupInternal()
		{
			this.smtp = SmtpSectionInternal.GetSection();
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x0008B981 File Offset: 0x00089B81
		internal SmtpSectionInternal Smtp
		{
			get
			{
				return this.smtp;
			}
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0008B989 File Offset: 0x00089B89
		internal static MailSettingsSectionGroupInternal GetSection()
		{
			return new MailSettingsSectionGroupInternal();
		}

		// Token: 0x04001C30 RID: 7216
		private SmtpSectionInternal smtp;
	}
}
