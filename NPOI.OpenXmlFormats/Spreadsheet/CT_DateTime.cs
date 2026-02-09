using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001FB RID: 507
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_DateTime
	{
		// Token: 0x06001329 RID: 4905 RVA: 0x0002DB40 File Offset: 0x0002BD40
		public static CT_DateTime Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DateTime ct_DateTime = new CT_DateTime();
			if (node.Attributes["v"] != null)
			{
				ct_DateTime.v = XmlHelper.ReadDateTime(node.Attributes["v"]);
			}
			if (node.Attributes["u"] != null)
			{
				ct_DateTime.u = XmlHelper.ReadBool(node.Attributes["u"]);
			}
			if (node.Attributes["f"] != null)
			{
				ct_DateTime.f = XmlHelper.ReadBool(node.Attributes["f"]);
			}
			ct_DateTime.c = XmlHelper.ReadString(node.Attributes["c"]);
			if (node.Attributes["cp"] != null)
			{
				ct_DateTime.cp = XmlHelper.ReadUInt(node.Attributes["cp"]);
			}
			ct_DateTime.x = new List<CT_X>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "x")
				{
					ct_DateTime.x.Add(CT_X.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DateTime;
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x0002DC9C File Offset: 0x0002BE9C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v", this.v);
			XmlHelper.WriteAttribute(sw, "u", this.u);
			XmlHelper.WriteAttribute(sw, "f", this.f);
			XmlHelper.WriteAttribute(sw, "c", this.c);
			XmlHelper.WriteAttribute(sw, "cp", this.cp);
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

		// Token: 0x0600132B RID: 4907 RVA: 0x0002DD80 File Offset: 0x0002BF80
		public CT_DateTime()
		{
			this.xField = new List<CT_X>();
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x0002DD93 File Offset: 0x0002BF93
		// (set) Token: 0x0600132D RID: 4909 RVA: 0x0002DD9B File Offset: 0x0002BF9B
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

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x0002DDA4 File Offset: 0x0002BFA4
		// (set) Token: 0x0600132F RID: 4911 RVA: 0x0002DDAC File Offset: 0x0002BFAC
		[XmlAttribute]
		public DateTime? v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x0002DDB5 File Offset: 0x0002BFB5
		// (set) Token: 0x06001331 RID: 4913 RVA: 0x0002DDBD File Offset: 0x0002BFBD
		[XmlAttribute]
		public bool u
		{
			get
			{
				return this.uField;
			}
			set
			{
				this.uField = value;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x0002DDC6 File Offset: 0x0002BFC6
		// (set) Token: 0x06001333 RID: 4915 RVA: 0x0002DDCE File Offset: 0x0002BFCE
		[XmlIgnore]
		public bool uSpecified
		{
			get
			{
				return this.uFieldSpecified;
			}
			set
			{
				this.uFieldSpecified = value;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x0002DDD7 File Offset: 0x0002BFD7
		// (set) Token: 0x06001335 RID: 4917 RVA: 0x0002DDDF File Offset: 0x0002BFDF
		[XmlAttribute]
		public bool f
		{
			get
			{
				return this.fField;
			}
			set
			{
				this.fField = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x0002DDE8 File Offset: 0x0002BFE8
		// (set) Token: 0x06001337 RID: 4919 RVA: 0x0002DDF0 File Offset: 0x0002BFF0
		[XmlIgnore]
		public bool fSpecified
		{
			get
			{
				return this.fFieldSpecified;
			}
			set
			{
				this.fFieldSpecified = value;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x0002DDF9 File Offset: 0x0002BFF9
		// (set) Token: 0x06001339 RID: 4921 RVA: 0x0002DE01 File Offset: 0x0002C001
		[XmlAttribute]
		public string c
		{
			get
			{
				return this.cField;
			}
			set
			{
				this.cField = value;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x0002DE0A File Offset: 0x0002C00A
		// (set) Token: 0x0600133B RID: 4923 RVA: 0x0002DE12 File Offset: 0x0002C012
		[XmlAttribute]
		public uint cp
		{
			get
			{
				return this.cpField;
			}
			set
			{
				this.cpField = value;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x0002DE1B File Offset: 0x0002C01B
		// (set) Token: 0x0600133D RID: 4925 RVA: 0x0002DE23 File Offset: 0x0002C023
		[XmlIgnore]
		public bool cpSpecified
		{
			get
			{
				return this.cpFieldSpecified;
			}
			set
			{
				this.cpFieldSpecified = value;
			}
		}

		// Token: 0x04000AA1 RID: 2721
		private List<CT_X> xField;

		// Token: 0x04000AA2 RID: 2722
		private DateTime? vField;

		// Token: 0x04000AA3 RID: 2723
		private bool uField;

		// Token: 0x04000AA4 RID: 2724
		private bool uFieldSpecified;

		// Token: 0x04000AA5 RID: 2725
		private bool fField;

		// Token: 0x04000AA6 RID: 2726
		private bool fFieldSpecified;

		// Token: 0x04000AA7 RID: 2727
		private string cField;

		// Token: 0x04000AA8 RID: 2728
		private uint cpField;

		// Token: 0x04000AA9 RID: 2729
		private bool cpFieldSpecified;
	}
}
