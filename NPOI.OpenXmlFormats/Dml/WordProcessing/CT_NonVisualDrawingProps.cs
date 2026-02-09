using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000181 RID: 385
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_NonVisualDrawingProps
	{
		// Token: 0x06000ECF RID: 3791 RVA: 0x00020DD4 File Offset: 0x0001EFD4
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

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00020F00 File Offset: 0x0001F100
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<wp:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "descr", this.descr);
			if (this.hidden)
			{
				XmlHelper.WriteAttribute(sw, "hidden", this.hidden);
			}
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
			sw.Write(string.Format("</wp:{0}>", nodeName));
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00020FD1 File Offset: 0x0001F1D1
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x00020FD9 File Offset: 0x0001F1D9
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

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x00020FE2 File Offset: 0x0001F1E2
		// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x00020FEA File Offset: 0x0001F1EA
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

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x00020FF3 File Offset: 0x0001F1F3
		// (set) Token: 0x06000ED6 RID: 3798 RVA: 0x00020FFB File Offset: 0x0001F1FB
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

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x00021004 File Offset: 0x0001F204
		// (set) Token: 0x06000ED8 RID: 3800 RVA: 0x0002100C File Offset: 0x0001F20C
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

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x00021015 File Offset: 0x0001F215
		// (set) Token: 0x06000EDA RID: 3802 RVA: 0x0002101D File Offset: 0x0001F21D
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

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x00021026 File Offset: 0x0001F226
		// (set) Token: 0x06000EDC RID: 3804 RVA: 0x0002103C File Offset: 0x0001F23C
		[DefaultValue("")]
		[XmlAttribute]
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

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x00021045 File Offset: 0x0001F245
		[XmlIgnore]
		public bool descrSpecified
		{
			get
			{
				return null != this.descrField;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00021053 File Offset: 0x0001F253
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x0002106F File Offset: 0x0001F26F
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x0002107D File Offset: 0x0001F27D
		[XmlIgnore]
		public bool hiddenSpecified
		{
			get
			{
				return this.hiddenField != null;
			}
		}

		// Token: 0x0400082C RID: 2092
		private CT_Hyperlink hlinkClickField;

		// Token: 0x0400082D RID: 2093
		private CT_Hyperlink hlinkHoverField;

		// Token: 0x0400082E RID: 2094
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x0400082F RID: 2095
		private uint idField;

		// Token: 0x04000830 RID: 2096
		private string nameField;

		// Token: 0x04000831 RID: 2097
		private string descrField;

		// Token: 0x04000832 RID: 2098
		private bool? hiddenField = null;
	}
}
