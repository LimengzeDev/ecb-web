using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D8 RID: 984
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_RelativeRect
	{
		// Token: 0x060026A9 RID: 9897 RVA: 0x000696D8 File Offset: 0x000678D8
		public static CT_RelativeRect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_RelativeRect
			{
				l = XmlHelper.ReadInt(node.Attributes["l"]),
				t = XmlHelper.ReadInt(node.Attributes["t"]),
				r = XmlHelper.ReadInt(node.Attributes["r"]),
				b = XmlHelper.ReadInt(node.Attributes["b"])
			};
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x00069760 File Offset: 0x00067960
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "l", this.l);
			XmlHelper.WriteAttribute(sw, "t", this.t);
			XmlHelper.WriteAttribute(sw, "r", this.r);
			XmlHelper.WriteAttribute(sw, "b", this.b);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060026AB RID: 9899 RVA: 0x000697DE File Offset: 0x000679DE
		// (set) Token: 0x060026AC RID: 9900 RVA: 0x000697FA File Offset: 0x000679FA
		[DefaultValue(0)]
		[XmlAttribute]
		public int l
		{
			get
			{
				if (this.lField == null)
				{
					return 0;
				}
				return this.lField.Value;
			}
			set
			{
				this.lField = new int?(value);
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060026AD RID: 9901 RVA: 0x00069808 File Offset: 0x00067A08
		[XmlIgnore]
		public bool lSpecified
		{
			get
			{
				return this.lField != null;
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060026AE RID: 9902 RVA: 0x00069815 File Offset: 0x00067A15
		// (set) Token: 0x060026AF RID: 9903 RVA: 0x00069831 File Offset: 0x00067A31
		[DefaultValue(0)]
		[XmlAttribute]
		public int t
		{
			get
			{
				if (this.tField == null)
				{
					return 0;
				}
				return this.tField.Value;
			}
			set
			{
				this.tField = new int?(value);
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x0006983F File Offset: 0x00067A3F
		[XmlIgnore]
		public bool tSpecified
		{
			get
			{
				return this.tField != null;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x0006984C File Offset: 0x00067A4C
		// (set) Token: 0x060026B2 RID: 9906 RVA: 0x00069868 File Offset: 0x00067A68
		[XmlAttribute]
		[DefaultValue(0)]
		public int r
		{
			get
			{
				if (this.rField == null)
				{
					return 0;
				}
				return this.rField.Value;
			}
			set
			{
				this.rField = new int?(value);
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x060026B3 RID: 9907 RVA: 0x00069876 File Offset: 0x00067A76
		[XmlIgnore]
		public bool rSpecified
		{
			get
			{
				return this.rField != null;
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x00069883 File Offset: 0x00067A83
		// (set) Token: 0x060026B5 RID: 9909 RVA: 0x0006989F File Offset: 0x00067A9F
		[XmlAttribute]
		[DefaultValue(0)]
		public int b
		{
			get
			{
				if (this.bField == null)
				{
					return 0;
				}
				return this.bField.Value;
			}
			set
			{
				this.bField = new int?(value);
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x000698AD File Offset: 0x00067AAD
		[XmlIgnore]
		public bool bSpecified
		{
			get
			{
				return this.bField != null;
			}
		}

		// Token: 0x0400188F RID: 6287
		private int? lField;

		// Token: 0x04001890 RID: 6288
		private int? tField;

		// Token: 0x04001891 RID: 6289
		private int? rField;

		// Token: 0x04001892 RID: 6290
		private int? bField;
	}
}
