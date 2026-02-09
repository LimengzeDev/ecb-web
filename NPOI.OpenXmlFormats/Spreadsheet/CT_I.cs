using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000232 RID: 562
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_I
	{
		// Token: 0x06001734 RID: 5940 RVA: 0x00037970 File Offset: 0x00035B70
		public static CT_I Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_I ct_I = new CT_I();
			if (node.Attributes["t"] != null)
			{
				ct_I.t = (ST_ItemType)Enum.Parse(typeof(ST_ItemType), node.Attributes["t"].Value);
			}
			if (node.Attributes["r"] != null)
			{
				ct_I.r = XmlHelper.ReadUInt(node.Attributes["r"]);
			}
			if (node.Attributes["i"] != null)
			{
				ct_I.i = XmlHelper.ReadUInt(node.Attributes["i"]);
			}
			ct_I.x = new List<CT_X>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "x")
				{
					ct_I.x.Add(CT_X.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_I;
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x00037A98 File Offset: 0x00035C98
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "t", this.t.ToString());
			XmlHelper.WriteAttribute(sw, "r", this.r);
			XmlHelper.WriteAttribute(sw, "i", this.i);
			sw.Write(">");
			if (this.x != null)
			{
				foreach (CT_X ct_X in this.x)
				{
					ct_X.Write(sw, "x");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001736 RID: 5942 RVA: 0x00037B64 File Offset: 0x00035D64
		public CT_I()
		{
			this.xField = new List<CT_X>();
			this.tField = ST_ItemType.data;
			this.rField = 0U;
			this.iField = 0U;
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x00037B8C File Offset: 0x00035D8C
		// (set) Token: 0x06001738 RID: 5944 RVA: 0x00037B94 File Offset: 0x00035D94
		[XmlElement("x", Order = 0)]
		public List<CT_X> x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x00037B9D File Offset: 0x00035D9D
		// (set) Token: 0x0600173A RID: 5946 RVA: 0x00037BA5 File Offset: 0x00035DA5
		[DefaultValue(ST_ItemType.data)]
		[XmlAttribute]
		public ST_ItemType t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x00037BAE File Offset: 0x00035DAE
		// (set) Token: 0x0600173C RID: 5948 RVA: 0x00037BB6 File Offset: 0x00035DB6
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x00037BBF File Offset: 0x00035DBF
		// (set) Token: 0x0600173E RID: 5950 RVA: 0x00037BC7 File Offset: 0x00035DC7
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x04000C75 RID: 3189
		private List<CT_X> xField;

		// Token: 0x04000C76 RID: 3190
		private ST_ItemType tField;

		// Token: 0x04000C77 RID: 3191
		private uint rField;

		// Token: 0x04000C78 RID: 3192
		private uint iField;
	}
}
