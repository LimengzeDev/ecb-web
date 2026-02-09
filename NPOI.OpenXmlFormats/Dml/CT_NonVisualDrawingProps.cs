using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000412 RID: 1042
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_NonVisualDrawingProps
	{
		// Token: 0x06002867 RID: 10343 RVA: 0x0006CE58 File Offset: 0x0006B058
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

		// Token: 0x06002868 RID: 10344 RVA: 0x0006CF84 File Offset: 0x0006B184
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<pic:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id, true);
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
			sw.Write(string.Format("</pic:{0}>", nodeName));
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06002869 RID: 10345 RVA: 0x0006D058 File Offset: 0x0006B258
		// (set) Token: 0x0600286A RID: 10346 RVA: 0x0006D060 File Offset: 0x0006B260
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

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x0600286B RID: 10347 RVA: 0x0006D069 File Offset: 0x0006B269
		// (set) Token: 0x0600286C RID: 10348 RVA: 0x0006D071 File Offset: 0x0006B271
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

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x0600286D RID: 10349 RVA: 0x0006D07A File Offset: 0x0006B27A
		// (set) Token: 0x0600286E RID: 10350 RVA: 0x0006D082 File Offset: 0x0006B282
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

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x0600286F RID: 10351 RVA: 0x0006D08B File Offset: 0x0006B28B
		// (set) Token: 0x06002870 RID: 10352 RVA: 0x0006D093 File Offset: 0x0006B293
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

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x0006D09C File Offset: 0x0006B29C
		// (set) Token: 0x06002872 RID: 10354 RVA: 0x0006D0A4 File Offset: 0x0006B2A4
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

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x0006D0AD File Offset: 0x0006B2AD
		// (set) Token: 0x06002874 RID: 10356 RVA: 0x0006D0C3 File Offset: 0x0006B2C3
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

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06002875 RID: 10357 RVA: 0x0006D0CC File Offset: 0x0006B2CC
		[XmlIgnore]
		public bool descrSpecified
		{
			get
			{
				return null != this.descrField;
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06002876 RID: 10358 RVA: 0x0006D0DA File Offset: 0x0006B2DA
		// (set) Token: 0x06002877 RID: 10359 RVA: 0x0006D0F6 File Offset: 0x0006B2F6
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

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x0006D104 File Offset: 0x0006B304
		[XmlIgnore]
		public bool hiddenSpecified
		{
			get
			{
				return this.hiddenField != null;
			}
		}

		// Token: 0x04001A83 RID: 6787
		private CT_Hyperlink hlinkClickField;

		// Token: 0x04001A84 RID: 6788
		private CT_Hyperlink hlinkHoverField;

		// Token: 0x04001A85 RID: 6789
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001A86 RID: 6790
		private uint idField;

		// Token: 0x04001A87 RID: 6791
		private string nameField;

		// Token: 0x04001A88 RID: 6792
		private string descrField;

		// Token: 0x04001A89 RID: 6793
		private bool? hiddenField = null;
	}
}
