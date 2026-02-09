using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003EE RID: 1006
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_AnimationGraphicalObjectBuildProperties
	{
		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06002723 RID: 10019 RVA: 0x0006A38C File Offset: 0x0006858C
		// (set) Token: 0x06002724 RID: 10020 RVA: 0x0006A394 File Offset: 0x00068594
		[XmlElement("bldChart", typeof(CT_AnimationChartBuildProperties))]
		[XmlElement("bldDgm", typeof(CT_AnimationDgmBuildProperties))]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x0400191A RID: 6426
		private object itemField;
	}
}
