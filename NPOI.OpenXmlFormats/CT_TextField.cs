using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000560 RID: 1376
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextField
	{
		// Token: 0x060036A8 RID: 13992 RVA: 0x000864FA File Offset: 0x000846FA
		public CT_TextField()
		{
			this.typeField = ST_ExternalConnectionType.general;
			this.positionField = 0U;
		}

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x060036A9 RID: 13993 RVA: 0x00086510 File Offset: 0x00084710
		// (set) Token: 0x060036AA RID: 13994 RVA: 0x00086518 File Offset: 0x00084718
		[DefaultValue(ST_ExternalConnectionType.general)]
		[XmlAttribute]
		public ST_ExternalConnectionType type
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

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x060036AB RID: 13995 RVA: 0x00086521 File Offset: 0x00084721
		// (set) Token: 0x060036AC RID: 13996 RVA: 0x00086529 File Offset: 0x00084729
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint position
		{
			get
			{
				return this.positionField;
			}
			set
			{
				this.positionField = value;
			}
		}

		// Token: 0x040022B3 RID: 8883
		private ST_ExternalConnectionType typeField;

		// Token: 0x040022B4 RID: 8884
		private uint positionField;
	}
}
