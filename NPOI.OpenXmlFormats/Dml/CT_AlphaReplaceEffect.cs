using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000465 RID: 1125
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_AlphaReplaceEffect
	{
		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06002C82 RID: 11394 RVA: 0x00075590 File Offset: 0x00073790
		// (set) Token: 0x06002C83 RID: 11395 RVA: 0x00075598 File Offset: 0x00073798
		[XmlAttribute]
		public int a
		{
			get
			{
				return this.aField;
			}
			set
			{
				this.aField = value;
			}
		}

		// Token: 0x04001C7A RID: 7290
		private int aField;
	}
}
