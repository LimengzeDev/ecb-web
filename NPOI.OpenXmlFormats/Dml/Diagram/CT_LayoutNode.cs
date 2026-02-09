using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000051 RID: 81
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_LayoutNode
	{
		// Token: 0x0600034A RID: 842 RVA: 0x00009FD2 File Offset: 0x000081D2
		public CT_LayoutNode()
		{
			this.itemsField = new List<object>();
			this.nameField = "";
			this.styleLblField = "";
			this.chOrderField = ST_ChildOrderType.b;
			this.moveWithField = "";
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000A00D File Offset: 0x0000820D
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0000A015 File Offset: 0x00008215
		[XmlElement("forEach", typeof(CT_ForEach), Order = 0)]
		[XmlElement("constrLst", typeof(CT_Constraints), Order = 0)]
		[XmlElement("extLst", typeof(CT_OfficeArtExtensionList), Order = 0)]
		[XmlElement("alg", typeof(CT_Algorithm), Order = 0)]
		[XmlElement("layoutNode", typeof(CT_LayoutNode), Order = 0)]
		[XmlElement("presOf", typeof(CT_PresentationOf), Order = 0)]
		[XmlElement("ruleLst", typeof(CT_Rules), Order = 0)]
		[XmlElement("shape", typeof(CT_Shape), Order = 0)]
		[XmlElement("varLst", typeof(CT_LayoutVariablePropertySet), Order = 0)]
		[XmlElement("choose", typeof(CT_Choose), Order = 0)]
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

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000A01E File Offset: 0x0000821E
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0000A026 File Offset: 0x00008226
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

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000A02F File Offset: 0x0000822F
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0000A037 File Offset: 0x00008237
		[DefaultValue("")]
		[XmlAttribute]
		public string styleLbl
		{
			get
			{
				return this.styleLblField;
			}
			set
			{
				this.styleLblField = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000A040 File Offset: 0x00008240
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0000A048 File Offset: 0x00008248
		[XmlAttribute]
		[DefaultValue(ST_ChildOrderType.b)]
		public ST_ChildOrderType chOrder
		{
			get
			{
				return this.chOrderField;
			}
			set
			{
				this.chOrderField = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000A051 File Offset: 0x00008251
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0000A059 File Offset: 0x00008259
		[DefaultValue("")]
		[XmlAttribute]
		public string moveWith
		{
			get
			{
				return this.moveWithField;
			}
			set
			{
				this.moveWithField = value;
			}
		}

		// Token: 0x04000181 RID: 385
		private List<object> itemsField;

		// Token: 0x04000182 RID: 386
		private string nameField;

		// Token: 0x04000183 RID: 387
		private string styleLblField;

		// Token: 0x04000184 RID: 388
		private ST_ChildOrderType chOrderField;

		// Token: 0x04000185 RID: 389
		private string moveWithField;
	}
}
