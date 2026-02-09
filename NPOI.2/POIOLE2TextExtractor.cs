using System;
using NPOI.HPSF;
using NPOI.HPSF.Extractor;

namespace NPOI
{
	// Token: 0x020002D6 RID: 726
	public abstract class POIOLE2TextExtractor : POITextExtractor
	{
		// Token: 0x06001A88 RID: 6792 RVA: 0x0004A5E9 File Offset: 0x000487E9
		public POIOLE2TextExtractor(POIDocument document) : base(document)
		{
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x0004A5F2 File Offset: 0x000487F2
		public virtual DocumentSummaryInformation DocSummaryInformation
		{
			get
			{
				return this.document.DocumentSummaryInformation;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001A8A RID: 6794 RVA: 0x0004A5FF File Offset: 0x000487FF
		public virtual SummaryInformation SummaryInformation
		{
			get
			{
				return this.document.SummaryInformation;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x0004A60C File Offset: 0x0004880C
		public override POITextExtractor MetadataTextExtractor
		{
			get
			{
				return new HPSFPropertiesExtractor(this);
			}
		}
	}
}
