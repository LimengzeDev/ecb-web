using System;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000064 RID: 100
	internal class MyXmlDocument : XmlDocument
	{
		// Token: 0x060003A2 RID: 930 RVA: 0x00011A76 File Offset: 0x0000FC76
		protected override XmlAttribute CreateDefaultAttribute(string prefix, string localName, string namespaceURI)
		{
			return this.CreateAttribute(prefix, localName, namespaceURI);
		}
	}
}
