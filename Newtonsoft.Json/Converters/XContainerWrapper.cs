using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000061 RID: 97
	internal class XContainerWrapper : XObjectWrapper
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000D374 File Offset: 0x0000B574
		private XContainer Container
		{
			get
			{
				return (XContainer)base.WrappedNode;
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000D381 File Offset: 0x0000B581
		public XContainerWrapper(XContainer container) : base(container)
		{
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0000D392 File Offset: 0x0000B592
		public override IList<IXmlNode> ChildNodes
		{
			get
			{
				return (from n in this.Container.Nodes()
				select XContainerWrapper.WrapNode(n)).ToList<IXmlNode>();
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0000D3C6 File Offset: 0x0000B5C6
		public override IXmlNode ParentNode
		{
			get
			{
				if (this.Container.Parent == null)
				{
					return null;
				}
				return XContainerWrapper.WrapNode(this.Container.Parent);
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000D3E8 File Offset: 0x0000B5E8
		internal static IXmlNode WrapNode(XObject node)
		{
			if (node is XDocument)
			{
				return new XDocumentWrapper((XDocument)node);
			}
			if (node is XElement)
			{
				return new XElementWrapper((XElement)node);
			}
			if (node is XContainer)
			{
				return new XContainerWrapper((XContainer)node);
			}
			if (node is XProcessingInstruction)
			{
				return new XProcessingInstructionWrapper((XProcessingInstruction)node);
			}
			if (node is XText)
			{
				return new XTextWrapper((XText)node);
			}
			if (node is XComment)
			{
				return new XCommentWrapper((XComment)node);
			}
			if (node is XAttribute)
			{
				return new XAttributeWrapper((XAttribute)node);
			}
			return new XObjectWrapper(node);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000D487 File Offset: 0x0000B687
		public override IXmlNode AppendChild(IXmlNode newChild)
		{
			this.Container.Add(newChild.WrappedNode);
			return newChild;
		}
	}
}
