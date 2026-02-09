using System;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000029 RID: 41
	internal sealed class MergeFilterQuery : CacheOutputQuery
	{
		// Token: 0x06000137 RID: 311 RVA: 0x000053EB File Offset: 0x000035EB
		public MergeFilterQuery(Query input, Query child) : base(input)
		{
			this.child = child;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000053FB File Offset: 0x000035FB
		private MergeFilterQuery(MergeFilterQuery other) : base(other)
		{
			this.child = Query.Clone(other.child);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005415 File Offset: 0x00003615
		public override void SetXsltContext(XsltContext xsltContext)
		{
			base.SetXsltContext(xsltContext);
			this.child.SetXsltContext(xsltContext);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000542C File Offset: 0x0000362C
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			base.Evaluate(nodeIterator);
			while (this.input.Advance() != null)
			{
				this.child.Evaluate(this.input);
				XPathNavigator nav;
				while ((nav = this.child.Advance()) != null)
				{
					base.Insert(this.outputBuffer, nav);
				}
			}
			return this;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005484 File Offset: 0x00003684
		public override XPathNavigator MatchNode(XPathNavigator current)
		{
			XPathNavigator xpathNavigator = this.child.MatchNode(current);
			if (xpathNavigator == null)
			{
				return null;
			}
			xpathNavigator = this.input.MatchNode(xpathNavigator);
			if (xpathNavigator == null)
			{
				return null;
			}
			this.Evaluate(new XPathSingletonIterator(xpathNavigator.Clone(), true));
			for (XPathNavigator xpathNavigator2 = this.Advance(); xpathNavigator2 != null; xpathNavigator2 = this.Advance())
			{
				if (xpathNavigator2.IsSamePosition(current))
				{
					return xpathNavigator;
				}
			}
			return null;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000054E7 File Offset: 0x000036E7
		public override XPathNodeIterator Clone()
		{
			return new MergeFilterQuery(this);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000054EF File Offset: 0x000036EF
		public override void PrintQuery(XmlWriter w)
		{
			w.WriteStartElement(base.GetType().Name);
			this.input.PrintQuery(w);
			this.child.PrintQuery(w);
			w.WriteEndElement();
		}

		// Token: 0x040000A2 RID: 162
		private Query child;
	}
}
