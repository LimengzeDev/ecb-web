using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000473 RID: 1139
	[DesignerCategory("code")]
	[XmlRoot("theme", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_OfficeStyleSheet
	{
		// Token: 0x06002CE1 RID: 11489 RVA: 0x00076260 File Offset: 0x00074460
		public static CT_OfficeStyleSheet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OfficeStyleSheet ct_OfficeStyleSheet = new CT_OfficeStyleSheet();
			ct_OfficeStyleSheet.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_OfficeStyleSheet.extraClrSchemeLst = new List<CT_ColorSchemeAndMapping>();
			ct_OfficeStyleSheet.custClrLst = new List<CT_CustomColor>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "themeElements")
				{
					ct_OfficeStyleSheet.themeElements = CT_BaseStyles.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "objectDefaults")
				{
					ct_OfficeStyleSheet.objectDefaults = CT_ObjectStyleDefaults.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_OfficeStyleSheet.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extraClrSchemeLst")
				{
					ct_OfficeStyleSheet.extraClrSchemeLst.Add(CT_ColorSchemeAndMapping.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "custClrLst")
				{
					ct_OfficeStyleSheet.custClrLst.Add(CT_CustomColor.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_OfficeStyleSheet;
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000763A8 File Offset: 0x000745A8
		internal void Write(StreamWriter sw)
		{
			sw.Write("<a:theme xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\"");
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			if (this.themeElements != null)
			{
				this.themeElements.Write(sw, "themeElements");
			}
			if (this.objectDefaults != null)
			{
				this.objectDefaults.Write(sw, "objectDefaults");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.extraClrSchemeLst != null)
			{
				foreach (CT_ColorSchemeAndMapping ct_ColorSchemeAndMapping in this.extraClrSchemeLst)
				{
					ct_ColorSchemeAndMapping.Write(sw, "extraClrSchemeLst");
				}
			}
			if (this.custClrLst != null)
			{
				foreach (CT_CustomColor ct_CustomColor in this.custClrLst)
				{
					ct_CustomColor.Write(sw, "custClrLst");
				}
			}
			sw.Write(string.Format("</a:theme>", new object[0]));
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x000764E0 File Offset: 0x000746E0
		// (set) Token: 0x06002CE4 RID: 11492 RVA: 0x000764E8 File Offset: 0x000746E8
		[XmlElement]
		public CT_BaseStyles themeElements
		{
			get
			{
				return this.themeElementsField;
			}
			set
			{
				this.themeElementsField = value;
			}
		}

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06002CE5 RID: 11493 RVA: 0x000764F1 File Offset: 0x000746F1
		// (set) Token: 0x06002CE6 RID: 11494 RVA: 0x000764F9 File Offset: 0x000746F9
		[XmlElement]
		public CT_ObjectStyleDefaults objectDefaults
		{
			get
			{
				return this.objectDefaultsField;
			}
			set
			{
				this.objectDefaultsField = value;
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06002CE7 RID: 11495 RVA: 0x00076502 File Offset: 0x00074702
		// (set) Token: 0x06002CE8 RID: 11496 RVA: 0x0007650A File Offset: 0x0007470A
		[XmlElement]
		public List<CT_ColorSchemeAndMapping> extraClrSchemeLst
		{
			get
			{
				return this.extraClrSchemeLstField;
			}
			set
			{
				this.extraClrSchemeLstField = value;
			}
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06002CE9 RID: 11497 RVA: 0x00076513 File Offset: 0x00074713
		// (set) Token: 0x06002CEA RID: 11498 RVA: 0x0007651B File Offset: 0x0007471B
		[XmlElement]
		public List<CT_CustomColor> custClrLst
		{
			get
			{
				return this.custClrLstField;
			}
			set
			{
				this.custClrLstField = value;
			}
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06002CEB RID: 11499 RVA: 0x00076524 File Offset: 0x00074724
		// (set) Token: 0x06002CEC RID: 11500 RVA: 0x0007652C File Offset: 0x0007472C
		[XmlElement]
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

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06002CED RID: 11501 RVA: 0x00076535 File Offset: 0x00074735
		// (set) Token: 0x06002CEE RID: 11502 RVA: 0x0007653D File Offset: 0x0007473D
		[DefaultValue("")]
		[XmlAttribute]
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

		// Token: 0x04001CA8 RID: 7336
		private CT_BaseStyles themeElementsField;

		// Token: 0x04001CA9 RID: 7337
		private CT_ObjectStyleDefaults objectDefaultsField;

		// Token: 0x04001CAA RID: 7338
		private List<CT_ColorSchemeAndMapping> extraClrSchemeLstField;

		// Token: 0x04001CAB RID: 7339
		private List<CT_CustomColor> custClrLstField;

		// Token: 0x04001CAC RID: 7340
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001CAD RID: 7341
		private string nameField;
	}
}
