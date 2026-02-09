using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005DD RID: 1501
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot("shapelayout", Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[Serializable]
	public class CT_ShapeLayout
	{
		// Token: 0x06003CF9 RID: 15609 RVA: 0x0008F7E8 File Offset: 0x0008D9E8
		public CT_IdMap AddNewIdmap()
		{
			this.idmapField = new CT_IdMap();
			return this.idmapField;
		}

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06003CFA RID: 15610 RVA: 0x0008F7FB File Offset: 0x0008D9FB
		// (set) Token: 0x06003CFB RID: 15611 RVA: 0x0008F803 File Offset: 0x0008DA03
		[XmlElement]
		public CT_IdMap idmap
		{
			get
			{
				return this.idmapField;
			}
			set
			{
				this.idmapField = value;
			}
		}

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x06003CFC RID: 15612 RVA: 0x0008F80C File Offset: 0x0008DA0C
		// (set) Token: 0x06003CFD RID: 15613 RVA: 0x0008F814 File Offset: 0x0008DA14
		[XmlElement]
		public CT_RegroupTable regrouptable
		{
			get
			{
				return this.regrouptableField;
			}
			set
			{
				this.regrouptableField = value;
			}
		}

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x06003CFE RID: 15614 RVA: 0x0008F81D File Offset: 0x0008DA1D
		// (set) Token: 0x06003CFF RID: 15615 RVA: 0x0008F825 File Offset: 0x0008DA25
		[XmlElement]
		public CT_Rules rules
		{
			get
			{
				return this.rulesField;
			}
			set
			{
				this.rulesField = value;
			}
		}

		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x06003D00 RID: 15616 RVA: 0x0008F82E File Offset: 0x0008DA2E
		// (set) Token: 0x06003D01 RID: 15617 RVA: 0x0008F836 File Offset: 0x0008DA36
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "urn:schemas-microsoft-com:vml")]
		public ST_Ext ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x06003D02 RID: 15618 RVA: 0x0008F83F File Offset: 0x0008DA3F
		[XmlIgnore]
		public bool extSpecified
		{
			get
			{
				return ST_Ext.NONE != this.extField;
			}
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x0008F850 File Offset: 0x0008DA50
		public static CT_ShapeLayout Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ShapeLayout ct_ShapeLayout = new CT_ShapeLayout();
			if (node.Attributes["v:ext"] != null)
			{
				ct_ShapeLayout.ext = (ST_Ext)Enum.Parse(typeof(ST_Ext), node.Attributes["v:ext"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "idmap")
				{
					ct_ShapeLayout.idmap = CT_IdMap.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "regrouptable")
				{
					ct_ShapeLayout.regrouptable = CT_RegroupTable.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rules")
				{
					ct_ShapeLayout.rules = CT_Rules.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ShapeLayout;
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x0008F950 File Offset: 0x0008DB50
		public void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<o:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v:ext", this.ext.ToString());
			sw.Write(">");
			if (this.idmap != null)
			{
				this.idmap.Write(sw, "idmap");
			}
			if (this.regrouptable != null)
			{
				this.regrouptable.Write(sw, "regrouptable");
			}
			if (this.rules != null)
			{
				this.rules.Write(sw, "rules");
			}
			sw.Write(string.Format("</o:{0}>", nodeName));
		}

		// Token: 0x04002687 RID: 9863
		private CT_IdMap idmapField;

		// Token: 0x04002688 RID: 9864
		private CT_RegroupTable regrouptableField;

		// Token: 0x04002689 RID: 9865
		private CT_Rules rulesField;

		// Token: 0x0400268A RID: 9866
		private ST_Ext extField;
	}
}
