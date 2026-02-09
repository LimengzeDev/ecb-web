using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000484 RID: 1156
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Cf
	{
		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06002DAD RID: 11693 RVA: 0x00076E39 File Offset: 0x00075039
		// (set) Token: 0x06002DAE RID: 11694 RVA: 0x00076E41 File Offset: 0x00075041
		[XmlAttribute]
		public string format
		{
			get
			{
				return this.formatField;
			}
			set
			{
				this.formatField = value;
			}
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06002DAF RID: 11695 RVA: 0x00076E4A File Offset: 0x0007504A
		// (set) Token: 0x06002DB0 RID: 11696 RVA: 0x00076E52 File Offset: 0x00075052
		[XmlText(DataType = "base64Binary")]
		public byte[] Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x04001D0B RID: 7435
		private string formatField;

		// Token: 0x04001D0C RID: 7436
		private byte[] valueField;
	}
}
