using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000068 RID: 104
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Otherwise
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x0000A9F4 File Offset: 0x00008BF4
		public CT_Otherwise()
		{
			this.itemsField = new List<object>();
			this.nameField = "";
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0000AA12 File Offset: 0x00008C12
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x0000AA1A File Offset: 0x00008C1A
		[XmlElement("forEach", typeof(CT_ForEach), Order = 0)]
		[XmlElement("extLst", typeof(CT_OfficeArtExtensionList), Order = 0)]
		[XmlElement("alg", typeof(CT_Algorithm), Order = 0)]
		[XmlElement("choose", typeof(CT_Choose), Order = 0)]
		[XmlElement("constrLst", typeof(CT_Constraints), Order = 0)]
		[XmlElement("presOf", typeof(CT_PresentationOf), Order = 0)]
		[XmlElement("layoutNode", typeof(CT_LayoutNode), Order = 0)]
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

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x0000AA23 File Offset: 0x00008C23
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0000AA2B File Offset: 0x00008C2B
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

		// Token: 0x04000283 RID: 643
		private List<object> itemsField;

		// Token: 0x04000284 RID: 644
		private string nameField;
	}
}
