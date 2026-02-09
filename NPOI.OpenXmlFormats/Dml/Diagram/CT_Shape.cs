using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000065 RID: 101
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_Shape
	{
		// Token: 0x060003DD RID: 989 RVA: 0x0000A8FC File Offset: 0x00008AFC
		public CT_Shape()
		{
			this.adjLstField = new List<CT_Adj>();
			this.rotField = 0.0;
			this.typeField = "none";
			this.blipField = "";
			this.zOrderOffField = 0;
			this.hideGeomField = false;
			this.lkTxEntryField = false;
			this.blipPhldrField = false;
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000A95B File Offset: 0x00008B5B
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000A963 File Offset: 0x00008B63
		[XmlArrayItem("adj", IsNullable = false)]
		[XmlArray(Order = 0)]
		public List<CT_Adj> adjLst
		{
			get
			{
				return this.adjLstField;
			}
			set
			{
				this.adjLstField = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000A96C File Offset: 0x00008B6C
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0000A974 File Offset: 0x00008B74
		[XmlElement(Order = 1)]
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

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000A97D File Offset: 0x00008B7D
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0000A985 File Offset: 0x00008B85
		[DefaultValue(0.0)]
		[XmlAttribute]
		public double rot
		{
			get
			{
				return this.rotField;
			}
			set
			{
				this.rotField = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000A98E File Offset: 0x00008B8E
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0000A996 File Offset: 0x00008B96
		[XmlAttribute]
		[DefaultValue("none")]
		public string type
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

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000A99F File Offset: 0x00008B9F
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x0000A9A7 File Offset: 0x00008BA7
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		[DefaultValue("")]
		public string blip
		{
			get
			{
				return this.blipField;
			}
			set
			{
				this.blipField = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000A9B0 File Offset: 0x00008BB0
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000A9B8 File Offset: 0x00008BB8
		[XmlAttribute]
		[DefaultValue(0)]
		public int zOrderOff
		{
			get
			{
				return this.zOrderOffField;
			}
			set
			{
				this.zOrderOffField = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000A9C1 File Offset: 0x00008BC1
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0000A9C9 File Offset: 0x00008BC9
		[XmlAttribute]
		[DefaultValue(false)]
		public bool hideGeom
		{
			get
			{
				return this.hideGeomField;
			}
			set
			{
				this.hideGeomField = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000A9D2 File Offset: 0x00008BD2
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000A9DA File Offset: 0x00008BDA
		[DefaultValue(false)]
		[XmlAttribute]
		public bool lkTxEntry
		{
			get
			{
				return this.lkTxEntryField;
			}
			set
			{
				this.lkTxEntryField = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000A9E3 File Offset: 0x00008BE3
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x0000A9EB File Offset: 0x00008BEB
		[DefaultValue(false)]
		[XmlAttribute]
		public bool blipPhldr
		{
			get
			{
				return this.blipPhldrField;
			}
			set
			{
				this.blipPhldrField = value;
			}
		}

		// Token: 0x0400026A RID: 618
		private List<CT_Adj> adjLstField;

		// Token: 0x0400026B RID: 619
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x0400026C RID: 620
		private double rotField;

		// Token: 0x0400026D RID: 621
		private string typeField;

		// Token: 0x0400026E RID: 622
		private string blipField;

		// Token: 0x0400026F RID: 623
		private int zOrderOffField;

		// Token: 0x04000270 RID: 624
		private bool hideGeomField;

		// Token: 0x04000271 RID: 625
		private bool lkTxEntryField;

		// Token: 0x04000272 RID: 626
		private bool blipPhldrField;
	}
}
