using System;

namespace NPOI
{
	// Token: 0x02000135 RID: 309
	public abstract class POITextExtractor
	{
		// Token: 0x06000B31 RID: 2865 RVA: 0x0001A930 File Offset: 0x00018B30
		public POITextExtractor(POIDocument document)
		{
			this.document = document;
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0001A93F File Offset: 0x00018B3F
		protected POITextExtractor(POITextExtractor otherExtractor)
		{
			this.document = otherExtractor.document;
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000B33 RID: 2867
		public abstract string Text { get; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000B34 RID: 2868
		public abstract POITextExtractor MetadataTextExtractor { get; }

		// Token: 0x04000434 RID: 1076
		protected POIDocument document;
	}
}
