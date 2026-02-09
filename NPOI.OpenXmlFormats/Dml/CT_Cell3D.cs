using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000129 RID: 297
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Cell3D
	{
		// Token: 0x06000B55 RID: 2901 RVA: 0x00019CA5 File Offset: 0x00017EA5
		public CT_Cell3D()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.lightRigField = new CT_LightRig();
			this.bevelField = new CT_Bevel();
			this.prstMaterialField = ST_PresetMaterialType.plastic;
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00019CD5 File Offset: 0x00017ED5
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x00019CDD File Offset: 0x00017EDD
		[XmlElement(Order = 0)]
		public CT_Bevel bevel
		{
			get
			{
				return this.bevelField;
			}
			set
			{
				this.bevelField = value;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00019CE6 File Offset: 0x00017EE6
		// (set) Token: 0x06000B59 RID: 2905 RVA: 0x00019CEE File Offset: 0x00017EEE
		[XmlElement(Order = 1)]
		public CT_LightRig lightRig
		{
			get
			{
				return this.lightRigField;
			}
			set
			{
				this.lightRigField = value;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x00019CF7 File Offset: 0x00017EF7
		// (set) Token: 0x06000B5B RID: 2907 RVA: 0x00019CFF File Offset: 0x00017EFF
		[XmlElement(Order = 2)]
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

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x00019D08 File Offset: 0x00017F08
		// (set) Token: 0x06000B5D RID: 2909 RVA: 0x00019D10 File Offset: 0x00017F10
		[XmlAttribute]
		[DefaultValue(ST_PresetMaterialType.plastic)]
		public ST_PresetMaterialType prstMaterial
		{
			get
			{
				return this.prstMaterialField;
			}
			set
			{
				this.prstMaterialField = value;
			}
		}

		// Token: 0x040005D0 RID: 1488
		private CT_Bevel bevelField;

		// Token: 0x040005D1 RID: 1489
		private CT_LightRig lightRigField;

		// Token: 0x040005D2 RID: 1490
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040005D3 RID: 1491
		private ST_PresetMaterialType prstMaterialField;
	}
}
