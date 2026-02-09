using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000057 RID: 87
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_When
	{
		// Token: 0x0600036A RID: 874 RVA: 0x0000A148 File Offset: 0x00008348
		public CT_When()
		{
			this.stepField = new List<int>();
			this.cntField = new List<uint>();
			this.stField = new List<int>();
			this.hideLastTransField = new List<bool>();
			this.ptTypeField = new List<ST_ElementType>();
			this.axisField = new List<ST_AxisType>();
			this.itemsField = new List<object>();
			this.nameField = "";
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
			this.argField = "none";
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000A246 File Offset: 0x00008446
		// (set) Token: 0x0600036C RID: 876 RVA: 0x0000A24E File Offset: 0x0000844E
		[XmlElement("layoutNode", typeof(CT_LayoutNode), Order = 0)]
		[XmlElement("extLst", typeof(CT_OfficeArtExtensionList), Order = 0)]
		[XmlElement("presOf", typeof(CT_PresentationOf), Order = 0)]
		[XmlElement("constrLst", typeof(CT_Constraints), Order = 0)]
		[XmlElement("forEach", typeof(CT_ForEach), Order = 0)]
		[XmlElement("choose", typeof(CT_Choose), Order = 0)]
		[XmlElement("alg", typeof(CT_Algorithm), Order = 0)]
		[XmlElement("ruleLst", typeof(CT_Rules), Order = 0)]
		[XmlElement("shape", typeof(CT_Shape), Order = 0)]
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

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0000A257 File Offset: 0x00008457
		// (set) Token: 0x0600036E RID: 878 RVA: 0x0000A25F File Offset: 0x0000845F
		[XmlAttribute]
		[DefaultValue("")]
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

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000A268 File Offset: 0x00008468
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0000A270 File Offset: 0x00008470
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

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000A279 File Offset: 0x00008479
		// (set) Token: 0x06000372 RID: 882 RVA: 0x0000A281 File Offset: 0x00008481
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

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000A28A File Offset: 0x0000848A
		// (set) Token: 0x06000374 RID: 884 RVA: 0x0000A292 File Offset: 0x00008492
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

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0000A29B File Offset: 0x0000849B
		// (set) Token: 0x06000376 RID: 886 RVA: 0x0000A2A3 File Offset: 0x000084A3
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

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0000A2AC File Offset: 0x000084AC
		// (set) Token: 0x06000378 RID: 888 RVA: 0x0000A2B4 File Offset: 0x000084B4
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

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000379 RID: 889 RVA: 0x0000A2BD File Offset: 0x000084BD
		// (set) Token: 0x0600037A RID: 890 RVA: 0x0000A2C5 File Offset: 0x000084C5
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

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0000A2CE File Offset: 0x000084CE
		// (set) Token: 0x0600037C RID: 892 RVA: 0x0000A2D6 File Offset: 0x000084D6
		[XmlAttribute]
		public ST_FunctionType func
		{
			get
			{
				return this.funcField;
			}
			set
			{
				this.funcField = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600037D RID: 893 RVA: 0x0000A2DF File Offset: 0x000084DF
		// (set) Token: 0x0600037E RID: 894 RVA: 0x0000A2E7 File Offset: 0x000084E7
		[XmlAttribute]
		[DefaultValue("none")]
		public string arg
		{
			get
			{
				return this.argField;
			}
			set
			{
				this.argField = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0000A2F0 File Offset: 0x000084F0
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0000A2F8 File Offset: 0x000084F8
		[XmlAttribute]
		public ST_FunctionOperator op
		{
			get
			{
				return this.opField;
			}
			set
			{
				this.opField = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0000A301 File Offset: 0x00008501
		// (set) Token: 0x06000382 RID: 898 RVA: 0x0000A309 File Offset: 0x00008509
		[XmlAttribute]
		public string val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x040001D2 RID: 466
		private List<object> itemsField;

		// Token: 0x040001D3 RID: 467
		private string nameField;

		// Token: 0x040001D4 RID: 468
		private List<ST_AxisType> axisField;

		// Token: 0x040001D5 RID: 469
		private List<ST_ElementType> ptTypeField;

		// Token: 0x040001D6 RID: 470
		private List<bool> hideLastTransField;

		// Token: 0x040001D7 RID: 471
		private List<int> stField;

		// Token: 0x040001D8 RID: 472
		private List<uint> cntField;

		// Token: 0x040001D9 RID: 473
		private List<int> stepField;

		// Token: 0x040001DA RID: 474
		private ST_FunctionType funcField;

		// Token: 0x040001DB RID: 475
		private string argField;

		// Token: 0x040001DC RID: 476
		private ST_FunctionOperator opField;

		// Token: 0x040001DD RID: 477
		private string valField;
	}
}
