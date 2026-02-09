using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000052 RID: 82
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Algorithm
	{
		// Token: 0x06000355 RID: 853 RVA: 0x0000A062 File Offset: 0x00008262
		public CT_Algorithm()
		{
			this.paramField = new List<CT_Parameter>();
			this.revField = 0U;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000A07C File Offset: 0x0000827C
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0000A084 File Offset: 0x00008284
		[XmlElement("param", Order = 0)]
		public List<CT_Parameter> param
		{
			get
			{
				return this.paramField;
			}
			set
			{
				this.paramField = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000A08D File Offset: 0x0000828D
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0000A095 File Offset: 0x00008295
		[XmlElement(Order = 1)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000A09E File Offset: 0x0000829E
		// (set) Token: 0x0600035B RID: 859 RVA: 0x0000A0A6 File Offset: 0x000082A6
		[XmlAttribute]
		public ST_AlgorithmType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000A0AF File Offset: 0x000082AF
		// (set) Token: 0x0600035D RID: 861 RVA: 0x0000A0B7 File Offset: 0x000082B7
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint rev
		{
			get
			{
				return this.revField;
			}
			set
			{
				this.revField = value;
			}
		}

		// Token: 0x04000186 RID: 390
		private List<CT_Parameter> paramField;

		// Token: 0x04000187 RID: 391
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000188 RID: 392
		private ST_AlgorithmType typeField;

		// Token: 0x04000189 RID: 393
		private uint revField;
	}
}
