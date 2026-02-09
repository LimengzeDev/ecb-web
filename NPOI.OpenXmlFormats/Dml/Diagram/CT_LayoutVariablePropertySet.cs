using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200007E RID: 126
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_LayoutVariablePropertySet
	{
		// Token: 0x060004A8 RID: 1192 RVA: 0x0000B178 File Offset: 0x00009378
		public CT_LayoutVariablePropertySet()
		{
			this.resizeHandlesField = new CT_ResizeHandles();
			this.animLvlField = new CT_AnimLvl();
			this.animOneField = new CT_AnimOne();
			this.hierBranchField = new CT_HierBranchStyle();
			this.dirField = new CT_Direction();
			this.bulletEnabledField = new CT_BulletEnabled();
			this.chPrefField = new CT_ChildPref();
			this.chMaxField = new CT_ChildMax();
			this.orgChartField = new CT_OrgChart();
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0000B1EE File Offset: 0x000093EE
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0000B1F6 File Offset: 0x000093F6
		[XmlElement(Order = 0)]
		public CT_OrgChart orgChart
		{
			get
			{
				return this.orgChartField;
			}
			set
			{
				this.orgChartField = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0000B1FF File Offset: 0x000093FF
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x0000B207 File Offset: 0x00009407
		[XmlElement(Order = 1)]
		public CT_ChildMax chMax
		{
			get
			{
				return this.chMaxField;
			}
			set
			{
				this.chMaxField = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0000B210 File Offset: 0x00009410
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x0000B218 File Offset: 0x00009418
		[XmlElement(Order = 2)]
		public CT_ChildPref chPref
		{
			get
			{
				return this.chPrefField;
			}
			set
			{
				this.chPrefField = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0000B221 File Offset: 0x00009421
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0000B229 File Offset: 0x00009429
		[XmlElement(Order = 3)]
		public CT_BulletEnabled bulletEnabled
		{
			get
			{
				return this.bulletEnabledField;
			}
			set
			{
				this.bulletEnabledField = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000B232 File Offset: 0x00009432
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x0000B23A File Offset: 0x0000943A
		[XmlElement(Order = 4)]
		public CT_Direction dir
		{
			get
			{
				return this.dirField;
			}
			set
			{
				this.dirField = value;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000B243 File Offset: 0x00009443
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x0000B24B File Offset: 0x0000944B
		[XmlElement(Order = 5)]
		public CT_HierBranchStyle hierBranch
		{
			get
			{
				return this.hierBranchField;
			}
			set
			{
				this.hierBranchField = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0000B254 File Offset: 0x00009454
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x0000B25C File Offset: 0x0000945C
		[XmlElement(Order = 6)]
		public CT_AnimOne animOne
		{
			get
			{
				return this.animOneField;
			}
			set
			{
				this.animOneField = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0000B265 File Offset: 0x00009465
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0000B26D File Offset: 0x0000946D
		[XmlElement(Order = 7)]
		public CT_AnimLvl animLvl
		{
			get
			{
				return this.animLvlField;
			}
			set
			{
				this.animLvlField = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000B276 File Offset: 0x00009476
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x0000B27E File Offset: 0x0000947E
		[XmlElement(Order = 8)]
		public CT_ResizeHandles resizeHandles
		{
			get
			{
				return this.resizeHandlesField;
			}
			set
			{
				this.resizeHandlesField = value;
			}
		}

		// Token: 0x040002EE RID: 750
		private CT_OrgChart orgChartField;

		// Token: 0x040002EF RID: 751
		private CT_ChildMax chMaxField;

		// Token: 0x040002F0 RID: 752
		private CT_ChildPref chPrefField;

		// Token: 0x040002F1 RID: 753
		private CT_BulletEnabled bulletEnabledField;

		// Token: 0x040002F2 RID: 754
		private CT_Direction dirField;

		// Token: 0x040002F3 RID: 755
		private CT_HierBranchStyle hierBranchField;

		// Token: 0x040002F4 RID: 756
		private CT_AnimOne animOneField;

		// Token: 0x040002F5 RID: 757
		private CT_AnimLvl animLvlField;

		// Token: 0x040002F6 RID: 758
		private CT_ResizeHandles resizeHandlesField;
	}
}
