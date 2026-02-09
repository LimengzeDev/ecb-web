using System;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200005B RID: 91
	internal interface IXmlElement : IXmlNode
	{
		// Token: 0x06000397 RID: 919
		void SetAttributeNode(IXmlNode attribute);

		// Token: 0x06000398 RID: 920
		string GetPrefixOfNamespace(string namespaceUri);
	}
}
