using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003E7 RID: 999
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_AnimationChartElement
	{
		// Token: 0x0600270F RID: 9999 RVA: 0x0006A2B2 File Offset: 0x000684B2
		public CT_AnimationChartElement()
		{
			this.seriesIdxField = -1;
			this.categoryIdxField = -1;
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06002710 RID: 10000 RVA: 0x0006A2C8 File Offset: 0x000684C8
		// (set) Token: 0x06002711 RID: 10001 RVA: 0x0006A2D0 File Offset: 0x000684D0
		[DefaultValue(-1)]
		[XmlAttribute]
		public int seriesIdx
		{
			get
			{
				return this.seriesIdxField;
			}
			set
			{
				this.seriesIdxField = value;
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06002712 RID: 10002 RVA: 0x0006A2D9 File Offset: 0x000684D9
		// (set) Token: 0x06002713 RID: 10003 RVA: 0x0006A2E1 File Offset: 0x000684E1
		[XmlAttribute]
		[DefaultValue(-1)]
		public int categoryIdx
		{
			get
			{
				return this.categoryIdxField;
			}
			set
			{
				this.categoryIdxField = value;
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06002714 RID: 10004 RVA: 0x0006A2EA File Offset: 0x000684EA
		// (set) Token: 0x06002715 RID: 10005 RVA: 0x0006A2F2 File Offset: 0x000684F2
		[XmlAttribute]
		public ST_ChartBuildStep bldStep
		{
			get
			{
				return this.bldStepField;
			}
			set
			{
				this.bldStepField = value;
			}
		}

		// Token: 0x04001907 RID: 6407
		private int seriesIdxField;

		// Token: 0x04001908 RID: 6408
		private int categoryIdxField;

		// Token: 0x04001909 RID: 6409
		private ST_ChartBuildStep bldStepField;
	}
}
