using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200005F RID: 95
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_PresentationOf
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x0000A63C File Offset: 0x0000883C
		public CT_PresentationOf()
		{
			this.stepField = new List<int>();
			this.cntField = new List<uint>();
			this.stField = new List<int>();
			this.hideLastTransField = new List<bool>();
			this.ptTypeField = new List<ST_ElementType>();
			this.axisField = new List<ST_AxisType>();
			this.axisField = new List<ST_AxisType>(new ST_AxisType[]
			{
				ST_AxisType.none
			});
			ST_ElementType[] collection = new ST_ElementType[1];
			this.ptTypeField = new List<ST_ElementType>(collection);
			this.hideLastTransField = new List<bool>(new bool[]
			{
				true
			});
			this.stField = new List<int>(new int[]
			{
				1
			});
			uint[] collection2 = new uint[1];
			this.cntField = new List<uint>(collection2);
			this.stepField = new List<int>(new int[]
			{
				1
			});
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000A719 File Offset: 0x00008919
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x0000A721 File Offset: 0x00008921
		[XmlElement(Order = 0)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000A72A File Offset: 0x0000892A
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x0000A732 File Offset: 0x00008932
		[XmlAttribute]
		public List<ST_AxisType> axis
		{
			get
			{
				return this.axisField;
			}
			set
			{
				this.axisField = value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000A73B File Offset: 0x0000893B
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x0000A743 File Offset: 0x00008943
		[XmlAttribute]
		public List<ST_ElementType> ptType
		{
			get
			{
				return this.ptTypeField;
			}
			set
			{
				this.ptTypeField = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000A74C File Offset: 0x0000894C
		// (set) Token: 0x060003BA RID: 954 RVA: 0x0000A754 File Offset: 0x00008954
		[XmlAttribute]
		public List<bool> hideLastTrans
		{
			get
			{
				return this.hideLastTransField;
			}
			set
			{
				this.hideLastTransField = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0000A75D File Offset: 0x0000895D
		// (set) Token: 0x060003BC RID: 956 RVA: 0x0000A765 File Offset: 0x00008965
		[XmlAttribute]
		public List<int> st
		{
			get
			{
				return this.stField;
			}
			set
			{
				this.stField = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0000A76E File Offset: 0x0000896E
		// (set) Token: 0x060003BE RID: 958 RVA: 0x0000A776 File Offset: 0x00008976
		[XmlAttribute]
		public List<uint> cnt
		{
			get
			{
				return this.cntField;
			}
			set
			{
				this.cntField = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0000A77F File Offset: 0x0000897F
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x0000A787 File Offset: 0x00008987
		[XmlAttribute]
		public List<int> step
		{
			get
			{
				return this.stepField;
			}
			set
			{
				this.stepField = value;
			}
		}

		// Token: 0x04000249 RID: 585
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x0400024A RID: 586
		private List<ST_AxisType> axisField;

		// Token: 0x0400024B RID: 587
		private List<ST_ElementType> ptTypeField;

		// Token: 0x0400024C RID: 588
		private List<bool> hideLastTransField;

		// Token: 0x0400024D RID: 589
		private List<int> stField;

		// Token: 0x0400024E RID: 590
		private List<uint> cntField;

		// Token: 0x0400024F RID: 591
		private List<int> stepField;
	}
}
