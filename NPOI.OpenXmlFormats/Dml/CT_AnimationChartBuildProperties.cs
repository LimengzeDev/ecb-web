using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003ED RID: 1005
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_AnimationChartBuildProperties
	{
		// Token: 0x0600271E RID: 10014 RVA: 0x0006A350 File Offset: 0x00068550
		public CT_AnimationChartBuildProperties()
		{
			this.bldField = "allAtOnce";
			this.animBgField = true;
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x0600271F RID: 10015 RVA: 0x0006A36A File Offset: 0x0006856A
		// (set) Token: 0x06002720 RID: 10016 RVA: 0x0006A372 File Offset: 0x00068572
		[DefaultValue("allAtOnce")]
		[XmlAttribute]
		public string bld
		{
			get
			{
				return this.bldField;
			}
			set
			{
				this.bldField = value;
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06002721 RID: 10017 RVA: 0x0006A37B File Offset: 0x0006857B
		// (set) Token: 0x06002722 RID: 10018 RVA: 0x0006A383 File Offset: 0x00068583
		[DefaultValue(true)]
		[XmlAttribute]
		public bool animBg
		{
			get
			{
				return this.animBgField;
			}
			set
			{
				this.animBgField = value;
			}
		}

		// Token: 0x04001918 RID: 6424
		private string bldField;

		// Token: 0x04001919 RID: 6425
		private bool animBgField;
	}
}
