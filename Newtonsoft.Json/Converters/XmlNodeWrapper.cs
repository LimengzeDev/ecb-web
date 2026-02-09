using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000058 RID: 88
	internal class XmlNodeWrapper : IXmlNode
	{
		// Token: 0x0600036E RID: 878 RVA: 0x0000CF64 File Offset: 0x0000B164
		public XmlNodeWrapper(XmlNode node)
		{
			this._node = node;
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000CF73 File Offset: 0x0000B173
		public object WrappedNode
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000CF7B File Offset: 0x0000B17B
		public XmlNodeType NodeType
		{
			get
			{
				return this._node.NodeType;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000CF88 File Offset: 0x0000B188
		public string Name
		{
			get
			{
				return this._node.Name;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000CF95 File Offset: 0x0000B195
		public string LocalName
		{
			get
			{
				return this._node.LocalName;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000CFAB File Offset: 0x0000B1AB
		public IList<IXmlNode> ChildNodes
		{
			get
			{
				return (from XmlNode n in this._node.ChildNodes
				select this.WrapNode(n)).ToList<IXmlNode>();
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000CFD4 File Offset: 0x0000B1D4
		private IXmlNode WrapNode(XmlNode node)
		{
			XmlNodeType nodeType = node.NodeType;
			if (nodeType == XmlNodeType.Element)
			{
				return new XmlElementWrapper((XmlElement)node);
			}
			if (nodeType != XmlNodeType.XmlDeclaration)
			{
				return new XmlNodeWrapper(node);
			}
			return new XmlDeclarationWrapper((XmlDeclaration)node);
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0000D01A File Offset: 0x0000B21A
		public IList<IXmlNode> Attributes
		{
			get
			{
				if (this._node.Attributes == null)
				{
					return null;
				}
				return (from XmlAttribute a in this._node.Attributes
				select this.WrapNode(a)).ToList<IXmlNode>();
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000D054 File Offset: 0x0000B254
		public IXmlNode ParentNode
		{
			get
			{
				XmlNode xmlNode = (this._node is XmlAttribute) ? ((XmlAttribute)this._node).OwnerElement : this._node.ParentNode;
				if (xmlNode == null)
				{
					return null;
				}
				return this.WrapNode(xmlNode);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0000D098 File Offset: 0x0000B298
		// (set) Token: 0x06000378 RID: 888 RVA: 0x0000D0A5 File Offset: 0x0000B2A5
		public string Value
		{
			get
			{
				return this._node.Value;
			}
			set
			{
				this._node.Value = value;
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000D0B4 File Offset: 0x0000B2B4
		public IXmlNode AppendChild(IXmlNode newChild)
		{
			XmlNodeWrapper xmlNodeWrapper = (XmlNodeWrapper)newChild;
			this._node.AppendChild(xmlNodeWrapper._node);
			return newChild;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0000D0DB File Offset: 0x0000B2DB
		public string Prefix
		{
			get
			{
				return this._node.Prefix;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0000D0E8 File Offset: 0x0000B2E8
		public string NamespaceUri
		{
			get
			{
				return this._node.NamespaceURI;
			}
		}

		// Token: 0x0400013F RID: 319
		private readonly XmlNode _node;
	}
}
