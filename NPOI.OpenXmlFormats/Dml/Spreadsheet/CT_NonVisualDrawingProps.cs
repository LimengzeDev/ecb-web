using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200041C RID: 1052
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_NonVisualDrawingProps
	{
		// Token: 0x0600291F RID: 10527 RVA: 0x0006E9F0 File Offset: 0x0006CBF0
		public static CT_NonVisualDrawingProps Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NonVisualDrawingProps ct_NonVisualDrawingProps = new CT_NonVisualDrawingProps();
			ct_NonVisualDrawingProps.id = XmlHelper.ReadUInt(node.Attributes["id"]);
			ct_NonVisualDrawingProps.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_NonVisualDrawingProps.descr = XmlHelper.ReadString(node.Attributes["descr"]);
			ct_NonVisualDrawingProps.hidden = XmlHelper.ReadBool(node.Attributes["hidden"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "hlinkClick")
				{
					ct_NonVisualDrawingProps.hlinkClick = CT_Hyperlink.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hlinkHover")
				{
					ct_NonVisualDrawingProps.hlinkHover = CT_Hyperlink.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NonVisualDrawingProps.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NonVisualDrawingProps;
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x0006EB1C File Offset: 0x0006CD1C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id, true);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "descr", this.descr);
			XmlHelper.WriteAttribute(sw, "hidden", this.hidden, false);
			sw.Write(">");
			if (this.hlinkClick != null)
			{
				this.hlinkClick.Write(sw, "hlinkClick");
			}
			if (this.hlinkHover != null)
			{
				this.hlinkHover.Write(sw, "hlinkHover");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06002921 RID: 10529 RVA: 0x0006EBE9 File Offset: 0x0006CDE9
		// (set) Token: 0x06002922 RID: 10530 RVA: 0x0006EBF1 File Offset: 0x0006CDF1
		[XmlElement(Order = 0)]
		public CT_Hyperlink hlinkClick
		{
			get
			{
				return this.hlinkClickField;
			}
			set
			{
				this.hlinkClickField = value;
			}
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06002923 RID: 10531 RVA: 0x0006EBFA File Offset: 0x0006CDFA
		// (set) Token: 0x06002924 RID: 10532 RVA: 0x0006EC02 File Offset: 0x0006CE02
		[XmlElement(Order = 1)]
		public CT_Hyperlink hlinkHover
		{
			get
			{
				return this.hlinkHoverField;
			}
			set
			{
				this.hlinkHoverField = value;
			}
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06002925 RID: 10533 RVA: 0x0006EC0B File Offset: 0x0006CE0B
		// (set) Token: 0x06002926 RID: 10534 RVA: 0x0006EC13 File Offset: 0x0006CE13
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

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06002927 RID: 10535 RVA: 0x0006EC1C File Offset: 0x0006CE1C
		// (set) Token: 0x06002928 RID: 10536 RVA: 0x0006EC24 File Offset: 0x0006CE24
		[XmlAttribute]
		public uint id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06002929 RID: 10537 RVA: 0x0006EC2D File Offset: 0x0006CE2D
		// (set) Token: 0x0600292A RID: 10538 RVA: 0x0006EC35 File Offset: 0x0006CE35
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

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x0600292B RID: 10539 RVA: 0x0006EC3E File Offset: 0x0006CE3E
		// (set) Token: 0x0600292C RID: 10540 RVA: 0x0006EC54 File Offset: 0x0006CE54
		[XmlAttribute]
		[DefaultValue("")]
		public string descr
		{
			get
			{
				if (this.descrField != null)
				{
					return this.descrField;
				}
				return "";
			}
			set
			{
				this.descrField = value;
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x0600292D RID: 10541 RVA: 0x0006EC5D File Offset: 0x0006CE5D
		[XmlIgnore]
		public bool descrSpecified
		{
			get
			{
				return null != this.descrField;
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x0600292E RID: 10542 RVA: 0x0006EC6B File Offset: 0x0006CE6B
		// (set) Token: 0x0600292F RID: 10543 RVA: 0x0006EC87 File Offset: 0x0006CE87
		[XmlAttribute]
		[DefaultValue(false)]
		public bool hidden
		{
			get
			{
				return this.hiddenField != null && this.hiddenField.Value;
			}
			set
			{
				this.hiddenField = new bool?(value);
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06002930 RID: 10544 RVA: 0x0006EC95 File Offset: 0x0006CE95
		[XmlIgnore]
		public bool hiddenSpecified
		{
			get
			{
				return this.hiddenField != null;
			}
		}

		// Token: 0x04001AC9 RID: 6857
		private CT_Hyperlink hlinkClickField;

		// Token: 0x04001ACA RID: 6858
		private CT_Hyperlink hlinkHoverField;

		// Token: 0x04001ACB RID: 6859
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001ACC RID: 6860
		private uint idField;

		// Token: 0x04001ACD RID: 6861
		private string nameField;

		// Token: 0x04001ACE RID: 6862
		private string descrField;

		// Token: 0x04001ACF RID: 6863
		private bool? hiddenField = null;
	}
}
