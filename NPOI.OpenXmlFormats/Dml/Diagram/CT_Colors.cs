using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200003D RID: 61
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_Colors
	{
		// Token: 0x060002CA RID: 714 RVA: 0x000099F8 File Offset: 0x00007BF8
		public CT_Colors()
		{
			this.itemsField = new List<object>();
			this.methField = ST_ClrAppMethod.span;
			this.hueDirField = ST_HueDir.cw;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00009A19 File Offset: 0x00007C19
		// (set) Token: 0x060002CC RID: 716 RVA: 0x00009A21 File Offset: 0x00007C21
		[XmlElement("prstClr", typeof(CT_PresetColor), Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 0)]
		[XmlElement("hslClr", typeof(CT_HslColor), Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 0)]
		[XmlElement("schemeClr", typeof(CT_SchemeColor), Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 0)]
		[XmlElement("scrgbClr", typeof(CT_ScRgbColor), Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 0)]
		[XmlElement("srgbClr", typeof(CT_SRgbColor), Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 0)]
		[XmlElement("sysClr", typeof(CT_SystemColor), Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", Order = 0)]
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

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00009A2A File Offset: 0x00007C2A
		// (set) Token: 0x060002CE RID: 718 RVA: 0x00009A32 File Offset: 0x00007C32
		[DefaultValue(ST_ClrAppMethod.span)]
		[XmlAttribute]
		public ST_ClrAppMethod meth
		{
			get
			{
				return this.methField;
			}
			set
			{
				this.methField = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00009A3B File Offset: 0x00007C3B
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00009A43 File Offset: 0x00007C43
		[XmlAttribute]
		[DefaultValue(ST_HueDir.cw)]
		public ST_HueDir hueDir
		{
			get
			{
				return this.hueDirField;
			}
			set
			{
				this.hueDirField = value;
			}
		}

		// Token: 0x04000136 RID: 310
		private List<object> itemsField;

		// Token: 0x04000137 RID: 311
		private ST_ClrAppMethod methField;

		// Token: 0x04000138 RID: 312
		private ST_HueDir hueDirField;
	}
}
