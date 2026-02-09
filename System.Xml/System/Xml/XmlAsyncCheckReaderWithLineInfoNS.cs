using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x020000C7 RID: 199
	internal class XmlAsyncCheckReaderWithLineInfoNS : XmlAsyncCheckReaderWithLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000755 RID: 1877 RVA: 0x000188CA File Offset: 0x00016ACA
		public XmlAsyncCheckReaderWithLineInfoNS(XmlReader reader) : base(reader)
		{
			this.readerAsIXmlNamespaceResolver = (IXmlNamespaceResolver)reader;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x000188DF File Offset: 0x00016ADF
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.readerAsIXmlNamespaceResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x000188ED File Offset: 0x00016AED
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.readerAsIXmlNamespaceResolver.LookupNamespace(prefix);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x000188FB File Offset: 0x00016AFB
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.readerAsIXmlNamespaceResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x040002DE RID: 734
		private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver;
	}
}
