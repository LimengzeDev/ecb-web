using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000045 RID: 69
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public abstract class KeyInfoClause
	{
		// Token: 0x0600022D RID: 557
		public abstract XmlElement GetXml();

		// Token: 0x0600022E RID: 558 RVA: 0x00009EC4 File Offset: 0x000080C4
		internal virtual XmlElement GetXml(XmlDocument xmlDocument)
		{
			XmlElement xml = this.GetXml();
			return (XmlElement)xmlDocument.ImportNode(xml, true);
		}

		// Token: 0x0600022F RID: 559
		public abstract void LoadXml(XmlElement element);
	}
}
