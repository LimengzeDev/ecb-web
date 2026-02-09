using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000115 RID: 277
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_AudioCDTime
	{
		// Token: 0x06000A4A RID: 2634 RVA: 0x0001860E File Offset: 0x0001680E
		public CT_AudioCDTime()
		{
			this.timeField = 0U;
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x0001861D File Offset: 0x0001681D
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x00018625 File Offset: 0x00016825
		[XmlAttribute]
		public byte track
		{
			get
			{
				return this.trackField;
			}
			set
			{
				this.trackField = value;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x0001862E File Offset: 0x0001682E
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x00018636 File Offset: 0x00016836
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint time
		{
			get
			{
				return this.timeField;
			}
			set
			{
				this.timeField = value;
			}
		}

		// Token: 0x04000569 RID: 1385
		private byte trackField;

		// Token: 0x0400056A RID: 1386
		private uint timeField;
	}
}
