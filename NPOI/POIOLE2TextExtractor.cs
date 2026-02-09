using System;
using NPOI.HPSF;
using NPOI.HPSF.Extractor;

namespace NPOI
{
	// Token: 0x02000179 RID: 377
	public abstract class POIOLE2TextExtractor : POITextExtractor
	{
		// Token: 0x06000B56 RID: 2902 RVA: 0x0002B71E File Offset: 0x0002991E
		public POIOLE2TextExtractor(POIDocument document) : base(document)
		{
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0002B727 File Offset: 0x00029927
		public virtual DocumentSummaryInformation DocSummaryInformation
		{
			get
			{
				return this.document.DocumentSummaryInformation;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0002B734 File Offset: 0x00029934
		public virtual SummaryInformation SummaryInformation
		{
			get
			{
				return this.document.SummaryInformation;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x0002B741 File Offset: 0x00029941
		public override POITextExtractor MetadataTextExtractor
		{
			get
			{
				return new HPSFPropertiesExtractor(this);
			}
		}
	}
}
