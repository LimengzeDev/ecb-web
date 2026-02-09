using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000103 RID: 259
	public class XmlDocumentFragment : XmlNode
	{
		// Token: 0x06001237 RID: 4663 RVA: 0x0004C29E File Offset: 0x0004A49E
		protected internal XmlDocumentFragment(XmlDocument ownerDocument)
		{
			if (ownerDocument == null)
			{
				throw new ArgumentException(Res.GetString("Xdom_Node_Null_Doc"));
			}
			this.parentNode = ownerDocument;
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x0004C2C0 File Offset: 0x0004A4C0
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strDocumentFragmentName;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0004C2CD File Offset: 0x0004A4CD
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strDocumentFragmentName;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x0004C2DA File Offset: 0x0004A4DA
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.DocumentFragment;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0004C2DE File Offset: 0x0004A4DE
		public override XmlNode ParentNode
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x0004C2E1 File Offset: 0x0004A4E1
		public override XmlDocument OwnerDocument
		{
			get
			{
				return (XmlDocument)this.parentNode;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x0004C2EE File Offset: 0x0004A4EE
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x0004C2F8 File Offset: 0x0004A4F8
		public override string InnerXml
		{
			get
			{
				return base.InnerXml;
			}
			set
			{
				this.RemoveAll();
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.ParsePartialContent(this, value, XmlNodeType.Element);
			}
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x0004C31C File Offset: 0x0004A51C
		public override XmlNode CloneNode(bool deep)
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			XmlDocumentFragment xmlDocumentFragment = ownerDocument.CreateDocumentFragment();
			if (deep)
			{
				xmlDocumentFragment.CopyChildren(ownerDocument, this, deep);
			}
			return xmlDocumentFragment;
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x0004C344 File Offset: 0x0004A544
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x0004C347 File Offset: 0x0004A547
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x0004C34F File Offset: 0x0004A54F
		internal override XmlLinkedNode LastNode
		{
			get
			{
				return this.lastChild;
			}
			set
			{
				this.lastChild = value;
			}
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0004C358 File Offset: 0x0004A558
		internal override bool IsValidChildType(XmlNodeType type)
		{
			switch (type)
			{
			case XmlNodeType.Element:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.EntityReference:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				return true;
			case XmlNodeType.XmlDeclaration:
			{
				XmlNode firstChild = this.FirstChild;
				return firstChild == null || firstChild.NodeType != XmlNodeType.XmlDeclaration;
			}
			}
			return false;
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x0004C3CE File Offset: 0x0004A5CE
		internal override bool CanInsertAfter(XmlNode newChild, XmlNode refChild)
		{
			return newChild.NodeType != XmlNodeType.XmlDeclaration || (refChild == null && this.LastNode == null);
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x0004C3EA File Offset: 0x0004A5EA
		internal override bool CanInsertBefore(XmlNode newChild, XmlNode refChild)
		{
			return newChild.NodeType != XmlNodeType.XmlDeclaration || refChild == null || refChild == this.FirstChild;
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x0004C406 File Offset: 0x0004A606
		public override void WriteTo(XmlWriter w)
		{
			this.WriteContentTo(w);
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0004C410 File Offset: 0x0004A610
		public override void WriteContentTo(XmlWriter w)
		{
			foreach (object obj in this)
			{
				XmlNode xmlNode = (XmlNode)obj;
				xmlNode.WriteTo(w);
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x0004C464 File Offset: 0x0004A664
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Root;
			}
		}

		// Token: 0x04000508 RID: 1288
		private XmlLinkedNode lastChild;
	}
}
