using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000031 RID: 49
	internal sealed class ParentQuery : CacheAxisQuery
	{
		// Token: 0x06000174 RID: 372 RVA: 0x00005D43 File Offset: 0x00003F43
		public ParentQuery(Query qyInput, string Name, string Prefix, XPathNodeType Type) : base(qyInput, Name, Prefix, Type)
		{
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00005D50 File Offset: 0x00003F50
		private ParentQuery(ParentQuery other) : base(other)
		{
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00005D5C File Offset: 0x00003F5C
		public override object Evaluate(XPathNodeIterator context)
		{
			base.Evaluate(context);
			XPathNavigator xpathNavigator;
			while ((xpathNavigator = this.qyInput.Advance()) != null)
			{
				xpathNavigator = xpathNavigator.Clone();
				if (xpathNavigator.MoveToParent() && this.matches(xpathNavigator))
				{
					base.Insert(this.outputBuffer, xpathNavigator);
				}
			}
			return this;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00005DA9 File Offset: 0x00003FA9
		public override XPathNodeIterator Clone()
		{
			return new ParentQuery(this);
		}
	}
}
