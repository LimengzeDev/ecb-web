using System;
using System.Configuration;
using System.Xml;

namespace log4net.Config
{
	// Token: 0x02000050 RID: 80
	public class Log4NetConfigurationSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x0600029D RID: 669 RVA: 0x0000B6D0 File Offset: 0x0000A6D0
		public object Create(object parent, object configContext, XmlNode section)
		{
			return section;
		}
	}
}
