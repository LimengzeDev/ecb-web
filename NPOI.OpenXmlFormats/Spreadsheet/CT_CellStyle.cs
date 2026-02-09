using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200026B RID: 619
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellStyle
	{
		// Token: 0x06001A8D RID: 6797 RVA: 0x0003F530 File Offset: 0x0003D730
		public static CT_CellStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellStyle ct_CellStyle = new CT_CellStyle();
			ct_CellStyle.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_CellStyle.xfId = XmlHelper.ReadUInt(node.Attributes["xfId"]);
			ct_CellStyle.builtinId = XmlHelper.ReadUInt(node.Attributes["builtinId"]);
			ct_CellStyle.iLevel = XmlHelper.ReadUInt(node.Attributes["iLevel"]);
			ct_CellStyle.hidden = XmlHelper.ReadBool(node.Attributes["hidden"]);
			ct_CellStyle.customBuiltin = XmlHelper.ReadBool(node.Attributes["customBuiltin"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_CellStyle.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CellStyle;
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x0003F650 File Offset: 0x0003D850
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "xfId", this.xfId, true);
			XmlHelper.WriteAttribute(sw, "builtinId", this.builtinId, true);
			XmlHelper.WriteAttribute(sw, "iLevel", this.iLevel);
			XmlHelper.WriteAttribute(sw, "hidden", this.hidden, false);
			XmlHelper.WriteAttribute(sw, "customBuiltin", this.customBuiltin, false);
			if (this.extLst != null)
			{
				sw.Write(">");
				this.extLst.Write(sw, "extLst");
				sw.Write(string.Format("</{0}>", nodeName));
				return;
			}
			sw.Write("/>");
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06001A8F RID: 6799 RVA: 0x0003F71D File Offset: 0x0003D91D
		// (set) Token: 0x06001A90 RID: 6800 RVA: 0x0003F725 File Offset: 0x0003D925
		[XmlElement]
		public CT_ExtensionList extLst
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

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x0003F72E File Offset: 0x0003D92E
		// (set) Token: 0x06001A92 RID: 6802 RVA: 0x0003F736 File Offset: 0x0003D936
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

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x0003F73F File Offset: 0x0003D93F
		// (set) Token: 0x06001A94 RID: 6804 RVA: 0x0003F747 File Offset: 0x0003D947
		[XmlAttribute]
		public uint xfId
		{
			get
			{
				return this.xfIdField;
			}
			set
			{
				this.xfIdField = value;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x0003F750 File Offset: 0x0003D950
		// (set) Token: 0x06001A96 RID: 6806 RVA: 0x0003F758 File Offset: 0x0003D958
		[XmlAttribute]
		public uint builtinId
		{
			get
			{
				return this.builtinIdField;
			}
			set
			{
				this.builtinIdField = value;
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x0003F761 File Offset: 0x0003D961
		// (set) Token: 0x06001A98 RID: 6808 RVA: 0x0003F769 File Offset: 0x0003D969
		[XmlIgnore]
		public bool builtinIdSpecified
		{
			get
			{
				return this.builtinIdFieldSpecified;
			}
			set
			{
				this.builtinIdFieldSpecified = value;
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x0003F772 File Offset: 0x0003D972
		// (set) Token: 0x06001A9A RID: 6810 RVA: 0x0003F77A File Offset: 0x0003D97A
		[XmlAttribute]
		public uint iLevel
		{
			get
			{
				return this.iLevelField;
			}
			set
			{
				this.iLevelField = value;
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x0003F783 File Offset: 0x0003D983
		// (set) Token: 0x06001A9C RID: 6812 RVA: 0x0003F78B File Offset: 0x0003D98B
		[XmlIgnore]
		public bool iLevelSpecified
		{
			get
			{
				return this.iLevelFieldSpecified;
			}
			set
			{
				this.iLevelFieldSpecified = value;
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x0003F794 File Offset: 0x0003D994
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x0003F79C File Offset: 0x0003D99C
		[XmlAttribute]
		public bool hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x0003F7A5 File Offset: 0x0003D9A5
		// (set) Token: 0x06001AA0 RID: 6816 RVA: 0x0003F7AD File Offset: 0x0003D9AD
		[XmlIgnore]
		public bool hiddenSpecified
		{
			get
			{
				return this.hiddenFieldSpecified;
			}
			set
			{
				this.hiddenFieldSpecified = value;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x0003F7B6 File Offset: 0x0003D9B6
		// (set) Token: 0x06001AA2 RID: 6818 RVA: 0x0003F7BE File Offset: 0x0003D9BE
		[XmlAttribute]
		public bool customBuiltin
		{
			get
			{
				return this.customBuiltinField;
			}
			set
			{
				this.customBuiltinField = value;
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x0003F7C7 File Offset: 0x0003D9C7
		// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x0003F7CF File Offset: 0x0003D9CF
		[XmlIgnore]
		public bool customBuiltinSpecified
		{
			get
			{
				return this.customBuiltinFieldSpecified;
			}
			set
			{
				this.customBuiltinFieldSpecified = value;
			}
		}

		// Token: 0x04000E31 RID: 3633
		private CT_ExtensionList extLstField;

		// Token: 0x04000E32 RID: 3634
		private string nameField;

		// Token: 0x04000E33 RID: 3635
		private uint xfIdField;

		// Token: 0x04000E34 RID: 3636
		private uint builtinIdField;

		// Token: 0x04000E35 RID: 3637
		private bool builtinIdFieldSpecified;

		// Token: 0x04000E36 RID: 3638
		private uint iLevelField;

		// Token: 0x04000E37 RID: 3639
		private bool iLevelFieldSpecified;

		// Token: 0x04000E38 RID: 3640
		private bool hiddenField;

		// Token: 0x04000E39 RID: 3641
		private bool hiddenFieldSpecified;

		// Token: 0x04000E3A RID: 3642
		private bool customBuiltinField;

		// Token: 0x04000E3B RID: 3643
		private bool customBuiltinFieldSpecified;
	}
}
