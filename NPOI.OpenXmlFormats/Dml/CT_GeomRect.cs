using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003FA RID: 1018
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GeomRect
	{
		// Token: 0x06002770 RID: 10096 RVA: 0x0006ADD8 File Offset: 0x00068FD8
		public static CT_GeomRect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_GeomRect
			{
				l = XmlHelper.ReadString(node.Attributes["l"]),
				t = XmlHelper.ReadString(node.Attributes["t"]),
				r = XmlHelper.ReadString(node.Attributes["r"]),
				b = XmlHelper.ReadString(node.Attributes["b"])
			};
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x0006AE60 File Offset: 0x00069060
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "l", this.l);
			XmlHelper.WriteAttribute(sw, "t", this.t);
			XmlHelper.WriteAttribute(sw, "r", this.r);
			XmlHelper.WriteAttribute(sw, "b", this.b);
			sw.Write("/>");
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06002772 RID: 10098 RVA: 0x0006AECD File Offset: 0x000690CD
		// (set) Token: 0x06002773 RID: 10099 RVA: 0x0006AED5 File Offset: 0x000690D5
		[XmlAttribute]
		public string l
		{
			get
			{
				return this.lField;
			}
			set
			{
				this.lField = value;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06002774 RID: 10100 RVA: 0x0006AEDE File Offset: 0x000690DE
		// (set) Token: 0x06002775 RID: 10101 RVA: 0x0006AEE6 File Offset: 0x000690E6
		[XmlAttribute]
		public string t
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

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06002776 RID: 10102 RVA: 0x0006AEEF File Offset: 0x000690EF
		// (set) Token: 0x06002777 RID: 10103 RVA: 0x0006AEF7 File Offset: 0x000690F7
		[XmlAttribute]
		public string r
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

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06002778 RID: 10104 RVA: 0x0006AF00 File Offset: 0x00069100
		// (set) Token: 0x06002779 RID: 10105 RVA: 0x0006AF08 File Offset: 0x00069108
		[XmlAttribute]
		public string b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x04001A17 RID: 6679
		private string lField;

		// Token: 0x04001A18 RID: 6680
		private string tField;

		// Token: 0x04001A19 RID: 6681
		private string rField;

		// Token: 0x04001A1A RID: 6682
		private string bField;
	}
}
