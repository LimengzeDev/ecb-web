using System;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000091 RID: 145
	public class IgnoreSectionHandler : IConfigurationSectionHandler
	{
		// Token: 0x0600056A RID: 1386 RVA: 0x00021D21 File Offset: 0x0001FF21
		public virtual object Create(object parent, object configContext, XmlNode section)
		{
			return null;
		}
	}
}
