using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200012E RID: 302
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TableBackgroundStyle
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x00019F07 File Offset: 0x00018107
		public CT_TableBackgroundStyle()
		{
			this.effectRefField = new CT_StyleMatrixReference();
			this.effectField = new CT_EffectProperties();
			this.fillRefField = new CT_StyleMatrixReference();
			this.fillField = new CT_FillProperties();
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00019F3B File Offset: 0x0001813B
		// (set) Token: 0x06000B8D RID: 2957 RVA: 0x00019F43 File Offset: 0x00018143
		[XmlElement(Order = 0)]
		public CT_FillProperties fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00019F4C File Offset: 0x0001814C
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x00019F54 File Offset: 0x00018154
		[XmlElement(Order = 1)]
		public CT_StyleMatrixReference fillRef
		{
			get
			{
				return this.fillRefField;
			}
			set
			{
				this.fillRefField = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00019F5D File Offset: 0x0001815D
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x00019F65 File Offset: 0x00018165
		[XmlElement(Order = 2)]
		public CT_EffectProperties effect
		{
			get
			{
				return this.effectField;
			}
			set
			{
				this.effectField = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00019F6E File Offset: 0x0001816E
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x00019F76 File Offset: 0x00018176
		[XmlElement(Order = 3)]
		public CT_StyleMatrixReference effectRef
		{
			get
			{
				return this.effectRefField;
			}
			set
			{
				this.effectRefField = value;
			}
		}

		// Token: 0x040005ED RID: 1517
		private CT_FillProperties fillField;

		// Token: 0x040005EE RID: 1518
		private CT_StyleMatrixReference fillRefField;

		// Token: 0x040005EF RID: 1519
		private CT_EffectProperties effectField;

		// Token: 0x040005F0 RID: 1520
		private CT_StyleMatrixReference effectRefField;
	}
}
