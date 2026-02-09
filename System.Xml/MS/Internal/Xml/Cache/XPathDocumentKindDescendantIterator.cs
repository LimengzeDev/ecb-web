using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000053 RID: 83
	internal class XPathDocumentKindDescendantIterator : XPathDocumentBaseIterator
	{
		// Token: 0x060002AF RID: 687 RVA: 0x0000AF7D File Offset: 0x0000917D
		public XPathDocumentKindDescendantIterator(XPathDocumentNavigator root, XPathNodeType typ, bool matchSelf) : base(root)
		{
			this.typ = typ;
			this.matchSelf = matchSelf;
			if (root.NodeType != XPathNodeType.Root)
			{
				this.end = new XPathDocumentNavigator(root);
				this.end.MoveToNonDescendant();
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000AFB4 File Offset: 0x000091B4
		public XPathDocumentKindDescendantIterator(XPathDocumentKindDescendantIterator iter) : base(iter)
		{
			this.end = iter.end;
			this.typ = iter.typ;
			this.matchSelf = iter.matchSelf;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000AFE1 File Offset: 0x000091E1
		public override XPathNodeIterator Clone()
		{
			return new XPathDocumentKindDescendantIterator(this);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000AFEC File Offset: 0x000091EC
		public override bool MoveNext()
		{
			if (this.matchSelf)
			{
				this.matchSelf = false;
				if (this.ctxt.IsKindMatch(this.typ))
				{
					this.pos++;
					return true;
				}
			}
			if (!this.ctxt.MoveToFollowing(this.typ, this.end))
			{
				return false;
			}
			this.pos++;
			return true;
		}

		// Token: 0x04000123 RID: 291
		private XPathDocumentNavigator end;

		// Token: 0x04000124 RID: 292
		private XPathNodeType typ;

		// Token: 0x04000125 RID: 293
		private bool matchSelf;
	}
}
