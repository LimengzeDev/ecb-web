using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.Routing
{
	// Token: 0x0200007D RID: 125
	internal sealed class PathContentSegment : PathSegment
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x0000B893 File Offset: 0x00009A93
		public PathContentSegment(IList<PathSubsegment> subsegments)
		{
			this.Subsegments = subsegments;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000B8B9 File Offset: 0x00009AB9
		public bool IsCatchAll
		{
			get
			{
				return this.Subsegments.Any((PathSubsegment seg) => seg is PathParameterSubsegment && ((PathParameterSubsegment)seg).IsCatchAll);
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000B8E3 File Offset: 0x00009AE3
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000B8EB File Offset: 0x00009AEB
		public IList<PathSubsegment> Subsegments { get; private set; }
	}
}
