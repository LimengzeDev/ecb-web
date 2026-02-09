using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000481 RID: 1153
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Vstream
	{
		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06002DA6 RID: 11686 RVA: 0x00076DFF File Offset: 0x00074FFF
		// (set) Token: 0x06002DA7 RID: 11687 RVA: 0x00076E07 File Offset: 0x00075007
		[XmlAttribute]
		public string version
		{
			get
			{
				return this.versionField;
			}
			set
			{
				this.versionField = value;
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06002DA8 RID: 11688 RVA: 0x00076E10 File Offset: 0x00075010
		// (set) Token: 0x06002DA9 RID: 11689 RVA: 0x00076E18 File Offset: 0x00075018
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

		// Token: 0x04001D09 RID: 7433
		private string versionField;

		// Token: 0x04001D0A RID: 7434
		private byte[] valueField;
	}
}
