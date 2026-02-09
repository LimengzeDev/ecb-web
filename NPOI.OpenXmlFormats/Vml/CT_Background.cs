using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005CC RID: 1484
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public class CT_Background
	{
		// Token: 0x17001658 RID: 5720
		// (get) Token: 0x06003BBD RID: 15293 RVA: 0x0008E9E4 File Offset: 0x0008CBE4
		// (set) Token: 0x06003BBE RID: 15294 RVA: 0x0008E9EC File Offset: 0x0008CBEC
		public CT_Fill fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x17001659 RID: 5721
		// (get) Token: 0x06003BBF RID: 15295 RVA: 0x0008E9F5 File Offset: 0x0008CBF5
		// (set) Token: 0x06003BC0 RID: 15296 RVA: 0x0008E9FD File Offset: 0x0008CBFD
		[XmlAttribute]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700165A RID: 5722
		// (get) Token: 0x06003BC1 RID: 15297 RVA: 0x0008EA06 File Offset: 0x0008CC06
		// (set) Token: 0x06003BC2 RID: 15298 RVA: 0x0008EA0E File Offset: 0x0008CC0E
		[XmlAttribute]
		public ST_TrueFalse filled
		{
			get
			{
				return this.filledField;
			}
			set
			{
				this.filledField = value;
			}
		}

		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x06003BC3 RID: 15299 RVA: 0x0008EA17 File Offset: 0x0008CC17
		// (set) Token: 0x06003BC4 RID: 15300 RVA: 0x0008EA1F File Offset: 0x0008CC1F
		[XmlIgnore]
		public bool filledSpecified
		{
			get
			{
				return this.filledFieldSpecified;
			}
			set
			{
				this.filledFieldSpecified = value;
			}
		}

		// Token: 0x1700165C RID: 5724
		// (get) Token: 0x06003BC5 RID: 15301 RVA: 0x0008EA28 File Offset: 0x0008CC28
		// (set) Token: 0x06003BC6 RID: 15302 RVA: 0x0008EA30 File Offset: 0x0008CC30
		[XmlAttribute]
		public string fillcolor
		{
			get
			{
				return this.fillcolorField;
			}
			set
			{
				this.fillcolorField = value;
			}
		}

		// Token: 0x040025D4 RID: 9684
		private CT_Fill fillField;

		// Token: 0x040025D5 RID: 9685
		private string idField;

		// Token: 0x040025D6 RID: 9686
		private ST_TrueFalse filledField;

		// Token: 0x040025D7 RID: 9687
		private bool filledFieldSpecified;

		// Token: 0x040025D8 RID: 9688
		private string fillcolorField;
	}
}
