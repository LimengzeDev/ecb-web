using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000564 RID: 1380
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Parameters
	{
		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x060036AD RID: 13997 RVA: 0x00086532 File Offset: 0x00084732
		// (set) Token: 0x060036AE RID: 13998 RVA: 0x0008653A File Offset: 0x0008473A
		[XmlElement("parameter")]
		public CT_Parameter[] parameter
		{
			get
			{
				return this.parameterField;
			}
			set
			{
				this.parameterField = value;
			}
		}

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060036AF RID: 13999 RVA: 0x00086543 File Offset: 0x00084743
		// (set) Token: 0x060036B0 RID: 14000 RVA: 0x0008654B File Offset: 0x0008474B
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060036B1 RID: 14001 RVA: 0x00086554 File Offset: 0x00084754
		// (set) Token: 0x060036B2 RID: 14002 RVA: 0x0008655C File Offset: 0x0008475C
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x040022C8 RID: 8904
		private CT_Parameter[] parameterField;

		// Token: 0x040022C9 RID: 8905
		private uint countField;

		// Token: 0x040022CA RID: 8906
		private bool countFieldSpecified;
	}
}
