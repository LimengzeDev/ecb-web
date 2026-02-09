using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000445 RID: 1093
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_HSLEffect
	{
		// Token: 0x06002B70 RID: 11120 RVA: 0x00073886 File Offset: 0x00071A86
		public CT_HSLEffect()
		{
			this.hueField = 0;
			this.satField = 0;
			this.lumField = 0;
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x000738A3 File Offset: 0x00071AA3
		// (set) Token: 0x06002B72 RID: 11122 RVA: 0x000738AB File Offset: 0x00071AAB
		[DefaultValue(0)]
		[XmlAttribute]
		public int hue
		{
			get
			{
				return this.hueField;
			}
			set
			{
				this.hueField = value;
			}
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x000738B4 File Offset: 0x00071AB4
		// (set) Token: 0x06002B74 RID: 11124 RVA: 0x000738BC File Offset: 0x00071ABC
		[XmlAttribute]
		[DefaultValue(0)]
		public int sat
		{
			get
			{
				return this.satField;
			}
			set
			{
				this.satField = value;
			}
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06002B75 RID: 11125 RVA: 0x000738C5 File Offset: 0x00071AC5
		// (set) Token: 0x06002B76 RID: 11126 RVA: 0x000738CD File Offset: 0x00071ACD
		[XmlAttribute]
		[DefaultValue(0)]
		public int lum
		{
			get
			{
				return this.lumField;
			}
			set
			{
				this.lumField = value;
			}
		}

		// Token: 0x04001BCE RID: 7118
		private int hueField;

		// Token: 0x04001BCF RID: 7119
		private int satField;

		// Token: 0x04001BD0 RID: 7120
		private int lumField;
	}
}
