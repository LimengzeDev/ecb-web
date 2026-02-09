using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Routing
{
	// Token: 0x0200013E RID: 318
	internal sealed class ContentPathSegment : PathSegment
	{
		// Token: 0x060012FB RID: 4859 RVA: 0x00036947 File Offset: 0x00034B47
		public ContentPathSegment(IList<PathSubsegment> subsegments)
		{
			this.Subsegments = subsegments;
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x00036956 File Offset: 0x00034B56
		public bool IsCatchAll
		{
			get
			{
				return this.Subsegments.Any((PathSubsegment seg) => seg is ParameterSubsegment && ((ParameterSubsegment)seg).IsCatchAll);
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x00036982 File Offset: 0x00034B82
		// (set) Token: 0x060012FE RID: 4862 RVA: 0x0003698A File Offset: 0x00034B8A
		public IList<PathSubsegment> Subsegments { get; private set; }
	}
}
