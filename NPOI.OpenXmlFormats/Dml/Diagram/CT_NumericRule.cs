using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000062 RID: 98
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_NumericRule
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x0000A7B4 File Offset: 0x000089B4
		public CT_NumericRule()
		{
			this.ptTypeField = new List<ST_ElementType>();
			this.forField = ST_ConstraintRelationship.self;
			this.forNameField = "";
			ST_ElementType[] collection = new ST_ElementType[1];
			this.ptTypeField = new List<ST_ElementType>(collection);
			this.valField = double.NaN;
			this.factField = double.NaN;
			this.maxField = double.NaN;
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000A824 File Offset: 0x00008A24
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x0000A82C File Offset: 0x00008A2C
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

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000A835 File Offset: 0x00008A35
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x0000A83D File Offset: 0x00008A3D
		[XmlAttribute]
		public ST_ConstraintType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000A846 File Offset: 0x00008A46
		// (set) Token: 0x060003CA RID: 970 RVA: 0x0000A84E File Offset: 0x00008A4E
		[DefaultValue(ST_ConstraintRelationship.self)]
		[XmlAttribute]
		public ST_ConstraintRelationship @for
		{
			get
			{
				return this.forField;
			}
			set
			{
				this.forField = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0000A857 File Offset: 0x00008A57
		// (set) Token: 0x060003CC RID: 972 RVA: 0x0000A85F File Offset: 0x00008A5F
		[XmlAttribute]
		[DefaultValue("")]
		public string forName
		{
			get
			{
				return this.forNameField;
			}
			set
			{
				this.forNameField = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0000A868 File Offset: 0x00008A68
		// (set) Token: 0x060003CE RID: 974 RVA: 0x0000A870 File Offset: 0x00008A70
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

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0000A879 File Offset: 0x00008A79
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x0000A881 File Offset: 0x00008A81
		[DefaultValue(double.NaN)]
		[XmlAttribute]
		public double val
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

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x0000A88A File Offset: 0x00008A8A
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x0000A892 File Offset: 0x00008A92
		[XmlAttribute]
		[DefaultValue(double.NaN)]
		public double fact
		{
			get
			{
				return this.factField;
			}
			set
			{
				this.factField = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000A89B File Offset: 0x00008A9B
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x0000A8A3 File Offset: 0x00008AA3
		[DefaultValue(double.NaN)]
		[XmlAttribute]
		public double max
		{
			get
			{
				return this.maxField;
			}
			set
			{
				this.maxField = value;
			}
		}

		// Token: 0x0400025F RID: 607
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000260 RID: 608
		private ST_ConstraintType typeField;

		// Token: 0x04000261 RID: 609
		private ST_ConstraintRelationship forField;

		// Token: 0x04000262 RID: 610
		private string forNameField;

		// Token: 0x04000263 RID: 611
		private List<ST_ElementType> ptTypeField;

		// Token: 0x04000264 RID: 612
		private double valField;

		// Token: 0x04000265 RID: 613
		private double factField;

		// Token: 0x04000266 RID: 614
		private double maxField;
	}
}
