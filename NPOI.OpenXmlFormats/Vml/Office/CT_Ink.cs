using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005DB RID: 1499
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[Serializable]
	public class CT_Ink
	{
		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06003CCE RID: 15566 RVA: 0x0008F676 File Offset: 0x0008D876
		// (set) Token: 0x06003CCF RID: 15567 RVA: 0x0008F67E File Offset: 0x0008D87E
		[XmlAttribute(DataType = "base64Binary")]
		public byte[] i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06003CD0 RID: 15568 RVA: 0x0008F687 File Offset: 0x0008D887
		// (set) Token: 0x06003CD1 RID: 15569 RVA: 0x0008F68F File Offset: 0x0008D88F
		[XmlAttribute]
		public ST_TrueFalse annotation
		{
			get
			{
				return this.annotationField;
			}
			set
			{
				this.annotationField = value;
			}
		}

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06003CD2 RID: 15570 RVA: 0x0008F698 File Offset: 0x0008D898
		// (set) Token: 0x06003CD3 RID: 15571 RVA: 0x0008F6A0 File Offset: 0x0008D8A0
		[XmlIgnore]
		public bool annotationSpecified
		{
			get
			{
				return this.annotationFieldSpecified;
			}
			set
			{
				this.annotationFieldSpecified = value;
			}
		}

		// Token: 0x04002673 RID: 9843
		private byte[] iField;

		// Token: 0x04002674 RID: 9844
		private ST_TrueFalse annotationField;

		// Token: 0x04002675 RID: 9845
		private bool annotationFieldSpecified;
	}
}
