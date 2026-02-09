using System;
using System.Configuration;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x0200073A RID: 1850
	public sealed class ProtocolsConfigurationHandler : IConfigurationSectionHandler
	{
		// Token: 0x06005940 RID: 22848 RVA: 0x00137448 File Offset: 0x00135648
		public object Create(object parent, object configContextObj, XmlNode section)
		{
			return new ProtocolsConfiguration(section);
		}
	}
}
