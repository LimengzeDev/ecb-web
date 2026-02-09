using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000439 RID: 1081
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot("blip", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[Serializable]
	public class CT_Blip
	{
		// Token: 0x06002AD5 RID: 10965 RVA: 0x000724C1 File Offset: 0x000706C1
		public CT_Blip()
		{
			this.embedField = "";
			this.linkField = "";
			this.cstateField = ST_BlipCompression.none;
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000724E8 File Offset: 0x000706E8
		public static CT_Blip Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Blip ct_Blip = new CT_Blip();
			ct_Blip.embed = XmlHelper.ReadString(node.Attributes["r:embed"]);
			ct_Blip.link = XmlHelper.ReadString(node.Attributes["r:link"]);
			if (node.Attributes["cstate"] != null)
			{
				ct_Blip.cstate = (ST_BlipCompression)Enum.Parse(typeof(ST_BlipCompression), node.Attributes["cstate"].Value);
			}
			ct_Blip.Items = new List<object>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_Blip.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Blip;
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x000725E8 File Offset: 0x000707E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0} xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"", nodeName));
			XmlHelper.WriteAttribute(sw, "r:embed", this.embed);
			XmlHelper.WriteAttribute(sw, "r:link", this.link);
			if (this.cstate != ST_BlipCompression.none)
			{
				XmlHelper.WriteAttribute(sw, "cstate", this.cstate.ToString());
			}
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06002AD8 RID: 10968 RVA: 0x00072681 File Offset: 0x00070881
		// (set) Token: 0x06002AD9 RID: 10969 RVA: 0x00072689 File Offset: 0x00070889
		[XmlElement("grayscl", typeof(CT_GrayscaleEffect), Order = 0)]
		[XmlElement("alphaRepl", typeof(CT_AlphaReplaceEffect), Order = 0)]
		[XmlElement("duotone", typeof(CT_DuotoneEffect), Order = 0)]
		[XmlElement("alphaBiLevel", typeof(CT_AlphaBiLevelEffect), Order = 0)]
		[XmlElement("alphaCeiling", typeof(CT_AlphaCeilingEffect), Order = 0)]
		[XmlElement("alphaFloor", typeof(CT_AlphaFloorEffect), Order = 0)]
		[XmlElement("alphaInv", typeof(CT_AlphaInverseEffect), Order = 0)]
		[XmlElement("alphaMod", typeof(CT_AlphaModulateEffect), Order = 0)]
		[XmlElement("alphaModFix", typeof(CT_AlphaModulateFixedEffect), Order = 0)]
		[XmlElement("fillOverlay", typeof(CT_FillOverlayEffect), Order = 0)]
		[XmlElement("lum", typeof(CT_LuminanceEffect), Order = 0)]
		[XmlElement("biLevel", typeof(CT_BiLevelEffect), Order = 0)]
		[XmlElement("blur", typeof(CT_BlurEffect), Order = 0)]
		[XmlElement("clrChange", typeof(CT_ColorChangeEffect), Order = 0)]
		[XmlElement("hsl", typeof(CT_HSLEffect), Order = 0)]
		[XmlElement("clrRepl", typeof(CT_ColorReplaceEffect), Order = 0)]
		[XmlElement("tint", typeof(CT_TintEffect), Order = 0)]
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

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06002ADA RID: 10970 RVA: 0x00072692 File Offset: 0x00070892
		// (set) Token: 0x06002ADB RID: 10971 RVA: 0x0007269A File Offset: 0x0007089A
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

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06002ADC RID: 10972 RVA: 0x000726A3 File Offset: 0x000708A3
		// (set) Token: 0x06002ADD RID: 10973 RVA: 0x000726AB File Offset: 0x000708AB
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		[DefaultValue("")]
		public string embed
		{
			get
			{
				return this.embedField;
			}
			set
			{
				this.embedField = value;
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06002ADE RID: 10974 RVA: 0x000726B4 File Offset: 0x000708B4
		// (set) Token: 0x06002ADF RID: 10975 RVA: 0x000726BC File Offset: 0x000708BC
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		[DefaultValue("")]
		public string link
		{
			get
			{
				return this.linkField;
			}
			set
			{
				this.linkField = value;
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06002AE0 RID: 10976 RVA: 0x000726C5 File Offset: 0x000708C5
		// (set) Token: 0x06002AE1 RID: 10977 RVA: 0x000726CD File Offset: 0x000708CD
		[XmlAttribute]
		[DefaultValue(ST_BlipCompression.none)]
		public ST_BlipCompression cstate
		{
			get
			{
				return this.cstateField;
			}
			set
			{
				this.cstateField = value;
			}
		}

		// Token: 0x04001B77 RID: 7031
		private List<object> itemsField;

		// Token: 0x04001B78 RID: 7032
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001B79 RID: 7033
		private string embedField;

		// Token: 0x04001B7A RID: 7034
		private string linkField;

		// Token: 0x04001B7B RID: 7035
		private ST_BlipCompression cstateField;
	}
}
