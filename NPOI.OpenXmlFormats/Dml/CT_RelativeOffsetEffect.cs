using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200043E RID: 1086
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_RelativeOffsetEffect
	{
		// Token: 0x06002AFC RID: 11004 RVA: 0x00072865 File Offset: 0x00070A65
		public CT_RelativeOffsetEffect()
		{
			this.txField = 0;
			this.tyField = 0;
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06002AFD RID: 11005 RVA: 0x0007287B File Offset: 0x00070A7B
		// (set) Token: 0x06002AFE RID: 11006 RVA: 0x00072883 File Offset: 0x00070A83
		[DefaultValue(0)]
		[XmlAttribute]
		public int tx
		{
			get
			{
				return this.txField;
			}
			set
			{
				this.txField = value;
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06002AFF RID: 11007 RVA: 0x0007288C File Offset: 0x00070A8C
		// (set) Token: 0x06002B00 RID: 11008 RVA: 0x00072894 File Offset: 0x00070A94
		[XmlAttribute]
		[DefaultValue(0)]
		public int ty
		{
			get
			{
				return this.tyField;
			}
			set
			{
				this.tyField = value;
			}
		}

		// Token: 0x04001B86 RID: 7046
		private int txField;

		// Token: 0x04001B87 RID: 7047
		private int tyField;
	}
}
