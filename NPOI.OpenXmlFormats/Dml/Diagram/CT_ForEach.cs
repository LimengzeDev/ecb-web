using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200005E RID: 94
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_ForEach
	{
		// Token: 0x0600039F RID: 927 RVA: 0x0000A4A4 File Offset: 0x000086A4
		public CT_ForEach()
		{
			this.stepField = new List<int>();
			this.cntField = new List<uint>();
			this.stField = new List<int>();
			this.hideLastTransField = new List<bool>();
			this.ptTypeField = new List<ST_ElementType>();
			this.axisField = new List<ST_AxisType>();
			this.itemsField = new List<object>();
			this.nameField = "";
			this.refField = "";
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

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000A5A2 File Offset: 0x000087A2
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x0000A5AA File Offset: 0x000087AA
		[XmlElement("choose", typeof(CT_Choose), Order = 0)]
		[XmlElement("shape", typeof(CT_Shape), Order = 0)]
		[XmlElement("constrLst", typeof(CT_Constraints), Order = 0)]
		[XmlElement("presOf", typeof(CT_PresentationOf), Order = 0)]
		[XmlElement("forEach", typeof(CT_ForEach), Order = 0)]
		[XmlElement("layoutNode", typeof(CT_LayoutNode), Order = 0)]
		[XmlElement("ruleLst", typeof(CT_Rules), Order = 0)]
		[XmlElement("alg", typeof(CT_Algorithm), Order = 0)]
		[XmlElement("extLst", typeof(CT_OfficeArtExtensionList), Order = 0)]
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000A5B3 File Offset: 0x000087B3
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x0000A5BB File Offset: 0x000087BB
		[DefaultValue("")]
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000A5C4 File Offset: 0x000087C4
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x0000A5CC File Offset: 0x000087CC
		[DefaultValue("")]
		[XmlAttribute]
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

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000A5D5 File Offset: 0x000087D5
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0000A5DD File Offset: 0x000087DD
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

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000A5E6 File Offset: 0x000087E6
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x0000A5EE File Offset: 0x000087EE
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

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000A5F7 File Offset: 0x000087F7
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0000A5FF File Offset: 0x000087FF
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

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0000A608 File Offset: 0x00008808
		// (set) Token: 0x060003AD RID: 941 RVA: 0x0000A610 File Offset: 0x00008810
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

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000A619 File Offset: 0x00008819
		// (set) Token: 0x060003AF RID: 943 RVA: 0x0000A621 File Offset: 0x00008821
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

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0000A62A File Offset: 0x0000882A
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x0000A632 File Offset: 0x00008832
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

		// Token: 0x04000240 RID: 576
		private List<object> itemsField;

		// Token: 0x04000241 RID: 577
		private string nameField;

		// Token: 0x04000242 RID: 578
		private string refField;

		// Token: 0x04000243 RID: 579
		private List<ST_AxisType> axisField;

		// Token: 0x04000244 RID: 580
		private List<ST_ElementType> ptTypeField;

		// Token: 0x04000245 RID: 581
		private List<bool> hideLastTransField;

		// Token: 0x04000246 RID: 582
		private List<int> stField;

		// Token: 0x04000247 RID: 583
		private List<uint> cntField;

		// Token: 0x04000248 RID: 584
		private List<int> stepField;
	}
}
