using System;
using System.Collections.Generic;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000057 RID: 87
	internal interface IXmlNode
	{
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000364 RID: 868
		XmlNodeType NodeType { get; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000365 RID: 869
		string LocalName { get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000366 RID: 870
		IList<IXmlNode> ChildNodes { get; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000367 RID: 871
		IList<IXmlNode> Attributes { get; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000368 RID: 872
		IXmlNode ParentNode { get; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000369 RID: 873
		// (set) Token: 0x0600036A RID: 874
		string Value { get; set; }

		// Token: 0x0600036B RID: 875
		IXmlNode AppendChild(IXmlNode newChild);

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600036C RID: 876
		string NamespaceUri { get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600036D RID: 877
		object WrappedNode { get; }
	}
}
