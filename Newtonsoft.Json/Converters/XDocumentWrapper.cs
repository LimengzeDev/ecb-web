using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000062 RID: 98
	internal class XDocumentWrapper : XContainerWrapper, IXmlDocument, IXmlNode
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x0000D49B File Offset: 0x0000B69B
		private XDocument Document
		{
			get
			{
				return (XDocument)base.WrappedNode;
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000D4A8 File Offset: 0x0000B6A8
		public XDocumentWrapper(XDocument document) : base(document)
		{
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000D4B4 File Offset: 0x0000B6B4
		public override IList<IXmlNode> ChildNodes
		{
			get
			{
				IList<IXmlNode> childNodes = base.ChildNodes;
				if (this.Document.Declaration != null)
				{
					childNodes.Insert(0, new XDeclarationWrapper(this.Document.Declaration));
				}
				return childNodes;
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000D4ED File Offset: 0x0000B6ED
		public IXmlNode CreateComment(string text)
		{
			return new XObjectWrapper(new XComment(text));
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000D4FA File Offset: 0x0000B6FA
		public IXmlNode CreateTextNode(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000D507 File Offset: 0x0000B707
		public IXmlNode CreateCDataSection(string data)
		{
			return new XObjectWrapper(new XCData(data));
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000D514 File Offset: 0x0000B714
		public IXmlNode CreateWhitespace(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000D521 File Offset: 0x0000B721
		public IXmlNode CreateSignificantWhitespace(string text)
		{
			return new XObjectWrapper(new XText(text));
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000D52E File Offset: 0x0000B72E
		public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone)
		{
			return new XDeclarationWrapper(new XDeclaration(version, encoding, standalone));
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000D53D File Offset: 0x0000B73D
		public IXmlNode CreateProcessingInstruction(string target, string data)
		{
			return new XProcessingInstructionWrapper(new XProcessingInstruction(target, data));
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000D54B File Offset: 0x0000B74B
		public IXmlElement CreateElement(string elementName)
		{
			return new XElementWrapper(new XElement(elementName));
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000D560 File Offset: 0x0000B760
		public IXmlElement CreateElement(string qualifiedName, string namespaceUri)
		{
			string localName = MiscellaneousUtils.GetLocalName(qualifiedName);
			return new XElementWrapper(new XElement(XName.Get(localName, namespaceUri)));
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000D585 File Offset: 0x0000B785
		public IXmlNode CreateAttribute(string name, string value)
		{
			return new XAttributeWrapper(new XAttribute(name, value));
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000D598 File Offset: 0x0000B798
		public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value)
		{
			string localName = MiscellaneousUtils.GetLocalName(qualifiedName);
			return new XAttributeWrapper(new XAttribute(XName.Get(localName, namespaceUri), value));
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000D5BE File Offset: 0x0000B7BE
		public IXmlElement DocumentElement
		{
			get
			{
				if (this.Document.Root == null)
				{
					return null;
				}
				return new XElementWrapper(this.Document.Root);
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000D5E0 File Offset: 0x0000B7E0
		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			XDeclarationWrapper xdeclarationWrapper = newChild as XDeclarationWrapper;
			if (xdeclarationWrapper != null)
			{
				this.Document.Declaration = xdeclarationWrapper.Declaration;
				return xdeclarationWrapper;
			}
			return base.AppendChild(newChild);
		}
	}
}
