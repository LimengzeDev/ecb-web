using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x020000C5 RID: 197
	internal class XmlAsyncCheckReaderWithNS : XmlAsyncCheckReader, IXmlNamespaceResolver
	{
		// Token: 0x0600074D RID: 1869 RVA: 0x0001884F File Offset: 0x00016A4F
		public XmlAsyncCheckReaderWithNS(XmlReader reader) : base(reader)
		{
			this.readerAsIXmlNamespaceResolver = (IXmlNamespaceResolver)reader;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00018864 File Offset: 0x00016A64
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.readerAsIXmlNamespaceResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00018872 File Offset: 0x00016A72
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.readerAsIXmlNamespaceResolver.LookupNamespace(prefix);
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00018880 File Offset: 0x00016A80
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.readerAsIXmlNamespaceResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x040002DC RID: 732
		private readonly IXmlNamespaceResolver readerAsIXmlNamespaceResolver;
	}
}
