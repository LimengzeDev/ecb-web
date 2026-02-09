using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200035D RID: 861
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FontRel : CT_Rel
	{
		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x0005AAB4 File Offset: 0x00058CB4
		// (set) Token: 0x0600233A RID: 9018 RVA: 0x0005AABC File Offset: 0x00058CBC
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "token")]
		public string fontKey
		{
			get
			{
				return this.fontKeyField;
			}
			set
			{
				this.fontKeyField = value;
			}
		}

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x0600233B RID: 9019 RVA: 0x0005AAC5 File Offset: 0x00058CC5
		// (set) Token: 0x0600233C RID: 9020 RVA: 0x0005AACD File Offset: 0x00058CCD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff subsetted
		{
			get
			{
				return this.subsettedField;
			}
			set
			{
				this.subsettedField = value;
			}
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x0600233D RID: 9021 RVA: 0x0005AAD6 File Offset: 0x00058CD6
		// (set) Token: 0x0600233E RID: 9022 RVA: 0x0005AADE File Offset: 0x00058CDE
		[XmlIgnore]
		public bool subsettedSpecified
		{
			get
			{
				return this.subsettedFieldSpecified;
			}
			set
			{
				this.subsettedFieldSpecified = value;
			}
		}

		// Token: 0x04001422 RID: 5154
		private string fontKeyField;

		// Token: 0x04001423 RID: 5155
		private ST_OnOff subsettedField;

		// Token: 0x04001424 RID: 5156
		private bool subsettedFieldSpecified;
	}
}
