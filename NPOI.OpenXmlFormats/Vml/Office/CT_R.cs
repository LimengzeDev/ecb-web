using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005E2 RID: 1506
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = true)]
	[Serializable]
	public class CT_R
	{
		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x06003D28 RID: 15656 RVA: 0x0008FFB8 File Offset: 0x0008E1B8
		// (set) Token: 0x06003D29 RID: 15657 RVA: 0x0008FFC0 File Offset: 0x0008E1C0
		[XmlElement("proxy")]
		public List<CT_Proxy> proxy
		{
			get
			{
				return this.proxyField;
			}
			set
			{
				this.proxyField = value;
			}
		}

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x06003D2A RID: 15658 RVA: 0x0008FFC9 File Offset: 0x0008E1C9
		// (set) Token: 0x06003D2B RID: 15659 RVA: 0x0008FFD1 File Offset: 0x0008E1D1
		[XmlAttribute]
		public string id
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

		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x06003D2C RID: 15660 RVA: 0x0008FFDA File Offset: 0x0008E1DA
		// (set) Token: 0x06003D2D RID: 15661 RVA: 0x0008FFE2 File Offset: 0x0008E1E2
		[XmlAttribute]
		public ST_RType type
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

		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x06003D2E RID: 15662 RVA: 0x0008FFEB File Offset: 0x0008E1EB
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return ST_RType.NONE != this.typeField;
			}
		}

		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x06003D2F RID: 15663 RVA: 0x0008FFF9 File Offset: 0x0008E1F9
		// (set) Token: 0x06003D30 RID: 15664 RVA: 0x00090001 File Offset: 0x0008E201
		[XmlAttribute]
		public ST_How how
		{
			get
			{
				return this.howField;
			}
			set
			{
				this.howField = value;
			}
		}

		// Token: 0x1700170C RID: 5900
		// (get) Token: 0x06003D31 RID: 15665 RVA: 0x0009000A File Offset: 0x0008E20A
		[XmlIgnore]
		public bool howSpecified
		{
			get
			{
				return ST_How.NONE != this.howField;
			}
		}

		// Token: 0x1700170D RID: 5901
		// (get) Token: 0x06003D32 RID: 15666 RVA: 0x00090018 File Offset: 0x0008E218
		// (set) Token: 0x06003D33 RID: 15667 RVA: 0x00090020 File Offset: 0x0008E220
		[XmlAttribute]
		public string idref
		{
			get
			{
				return this.idrefField;
			}
			set
			{
				this.idrefField = value;
			}
		}

		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x06003D34 RID: 15668 RVA: 0x00090029 File Offset: 0x0008E229
		[XmlIgnore]
		public bool idrefSpecified
		{
			get
			{
				return null != this.idrefField;
			}
		}

		// Token: 0x06003D35 RID: 15669 RVA: 0x00090038 File Offset: 0x0008E238
		public static CT_R Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_R ct_R = new CT_R();
			ct_R.id = XmlHelper.ReadString(node.Attributes["id"]);
			if (node.Attributes["type"] != null)
			{
				ct_R.type = (ST_RType)Enum.Parse(typeof(ST_RType), node.Attributes["type"].Value);
			}
			if (node.Attributes["how"] != null)
			{
				ct_R.how = (ST_How)Enum.Parse(typeof(ST_How), node.Attributes["how"].Value);
			}
			ct_R.idref = XmlHelper.ReadString(node.Attributes["idref"]);
			ct_R.proxy = new List<CT_Proxy>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "proxy")
				{
					ct_R.proxy.Add(CT_Proxy.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_R;
		}

		// Token: 0x06003D36 RID: 15670 RVA: 0x00090180 File Offset: 0x0008E380
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<o:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			if (this.type != ST_RType.NONE)
			{
				XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			}
			if (this.how != ST_How.NONE)
			{
				XmlHelper.WriteAttribute(sw, "how", this.how.ToString());
			}
			XmlHelper.WriteAttribute(sw, "idref", this.idref);
			sw.Write(">");
			if (this.proxy != null)
			{
				foreach (CT_Proxy ct_Proxy in this.proxy)
				{
					ct_Proxy.Write(sw, "proxy");
				}
			}
			sw.Write(string.Format("</o:{0}>", nodeName));
		}

		// Token: 0x04002693 RID: 9875
		private List<CT_Proxy> proxyField;

		// Token: 0x04002694 RID: 9876
		private string idField = string.Empty;

		// Token: 0x04002695 RID: 9877
		private ST_RType typeField;

		// Token: 0x04002696 RID: 9878
		private ST_How howField;

		// Token: 0x04002697 RID: 9879
		private string idrefField;
	}
}
