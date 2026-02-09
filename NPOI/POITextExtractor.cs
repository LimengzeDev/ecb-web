using System;

namespace NPOI
{
	// Token: 0x02000147 RID: 327
	public abstract class POITextExtractor
	{
		// Token: 0x0600097C RID: 2428 RVA: 0x00025CEC File Offset: 0x00023EEC
		public POITextExtractor(POIDocument document)
		{
			this.document = document;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00025CFB File Offset: 0x00023EFB
		protected POITextExtractor(POITextExtractor otherExtractor)
		{
			this.document = otherExtractor.document;
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600097E RID: 2430
		public abstract string Text { get; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600097F RID: 2431
		public abstract POITextExtractor MetadataTextExtractor { get; }

		// Token: 0x06000980 RID: 2432 RVA: 0x00025D0F File Offset: 0x00023F0F
		public virtual void Close()
		{
		}

		// Token: 0x040006EF RID: 1775
		protected POIDocument document;
	}
}
