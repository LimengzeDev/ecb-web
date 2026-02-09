using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000360 RID: 864
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TrackChangeRange : CT_TrackChange
	{
		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06002340 RID: 9024 RVA: 0x0005AAEF File Offset: 0x00058CEF
		// (set) Token: 0x06002341 RID: 9025 RVA: 0x0005AAF7 File Offset: 0x00058CF7
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DisplacedByCustomXml displacedByCustomXml
		{
			get
			{
				return this.displacedByCustomXmlField;
			}
			set
			{
				this.displacedByCustomXmlField = value;
			}
		}

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06002342 RID: 9026 RVA: 0x0005AB00 File Offset: 0x00058D00
		// (set) Token: 0x06002343 RID: 9027 RVA: 0x0005AB08 File Offset: 0x00058D08
		[XmlIgnore]
		public bool displacedByCustomXmlSpecified
		{
			get
			{
				return this.displacedByCustomXmlFieldSpecified;
			}
			set
			{
				this.displacedByCustomXmlFieldSpecified = value;
			}
		}

		// Token: 0x0400142E RID: 5166
		private ST_DisplacedByCustomXml displacedByCustomXmlField;

		// Token: 0x0400142F RID: 5167
		private bool displacedByCustomXmlFieldSpecified;
	}
}
