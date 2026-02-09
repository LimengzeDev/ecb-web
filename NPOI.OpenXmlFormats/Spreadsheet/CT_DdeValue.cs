using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200057B RID: 1403
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DdeValue
	{
		// Token: 0x060037BC RID: 14268 RVA: 0x000873C6 File Offset: 0x000855C6
		public CT_DdeValue()
		{
			this.tField = ST_DdeValueType.n;
		}

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x060037BD RID: 14269 RVA: 0x000873D5 File Offset: 0x000855D5
		// (set) Token: 0x060037BE RID: 14270 RVA: 0x000873DD File Offset: 0x000855DD
		public string val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x060037BF RID: 14271 RVA: 0x000873E6 File Offset: 0x000855E6
		// (set) Token: 0x060037C0 RID: 14272 RVA: 0x000873EE File Offset: 0x000855EE
		[XmlAttribute]
		[DefaultValue(ST_DdeValueType.n)]
		public ST_DdeValueType t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x04002350 RID: 9040
		private string valField;

		// Token: 0x04002351 RID: 9041
		private ST_DdeValueType tField;
	}
}
