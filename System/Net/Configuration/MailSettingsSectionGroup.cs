using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000337 RID: 823
	public sealed class MailSettingsSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x0008B957 File Offset: 0x00089B57
		public SmtpSection Smtp
		{
			get
			{
				return (SmtpSection)base.Sections["smtp"];
			}
		}
	}
}
