using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000F7 RID: 247
	internal class DocumentXPathNodeIterator_ElemChildren : DocumentXPathNodeIterator_ElemDescendants
	{
		// Token: 0x06001120 RID: 4384 RVA: 0x00048C92 File Offset: 0x00046E92
		internal DocumentXPathNodeIterator_ElemChildren(DocumentXPathNavigator nav, string localNameAtom, string nsAtom) : base(nav)
		{
			this.localNameAtom = localNameAtom;
			this.nsAtom = nsAtom;
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x00048CA9 File Offset: 0x00046EA9
		internal DocumentXPathNodeIterator_ElemChildren(DocumentXPathNodeIterator_ElemChildren other) : base(other)
		{
			this.localNameAtom = other.localNameAtom;
			this.nsAtom = other.nsAtom;
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00048CCA File Offset: 0x00046ECA
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_ElemChildren(this);
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00048CD2 File Offset: 0x00046ED2
		protected override bool Match(XmlNode node)
		{
			return Ref.Equal(node.LocalName, this.localNameAtom) && Ref.Equal(node.NamespaceURI, this.nsAtom);
		}

		// Token: 0x040004C7 RID: 1223
		protected string localNameAtom;

		// Token: 0x040004C8 RID: 1224
		protected string nsAtom;
	}
}
