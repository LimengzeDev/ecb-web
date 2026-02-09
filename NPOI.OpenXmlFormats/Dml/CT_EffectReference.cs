using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000467 RID: 1127
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_EffectReference
	{
		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x06002C88 RID: 11400 RVA: 0x000755C2 File Offset: 0x000737C2
		// (set) Token: 0x06002C89 RID: 11401 RVA: 0x000755CA File Offset: 0x000737CA
		[XmlAttribute(DataType = "token")]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x04001C7C RID: 7292
		private string refField;
	}
}
