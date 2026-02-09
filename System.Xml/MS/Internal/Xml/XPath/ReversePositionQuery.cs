using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000037 RID: 55
	internal sealed class ReversePositionQuery : ForwardPositionQuery
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x00006E8B File Offset: 0x0000508B
		public ReversePositionQuery(Query input) : base(input)
		{
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00006E94 File Offset: 0x00005094
		private ReversePositionQuery(ReversePositionQuery other) : base(other)
		{
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00006E9D File Offset: 0x0000509D
		public override XPathNodeIterator Clone()
		{
			return new ReversePositionQuery(this);
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00006EA5 File Offset: 0x000050A5
		public override int CurrentPosition
		{
			get
			{
				return this.outputBuffer.Count - this.count + 1;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00006EBB File Offset: 0x000050BB
		public override QueryProps Properties
		{
			get
			{
				return base.Properties | QueryProps.Reverse;
			}
		}
	}
}
