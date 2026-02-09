using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000172 RID: 370
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Bevel
	{
		// Token: 0x06000E65 RID: 3685 RVA: 0x0001FCB0 File Offset: 0x0001DEB0
		public static CT_Bevel Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Bevel ct_Bevel = new CT_Bevel();
			ct_Bevel.w = XmlHelper.ReadLong(node.Attributes["w"]);
			ct_Bevel.h = XmlHelper.ReadLong(node.Attributes["h"]);
			if (node.Attributes["prst"] != null)
			{
				ct_Bevel.prst = (ST_BevelPresetType)Enum.Parse(typeof(ST_BevelPresetType), node.Attributes["prst"].Value);
			}
			return ct_Bevel;
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0001FD40 File Offset: 0x0001DF40
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w", (double)this.w);
			XmlHelper.WriteAttribute(sw, "h", (double)this.h);
			XmlHelper.WriteAttribute(sw, "prst", this.prst.ToString());
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0001FDB9 File Offset: 0x0001DFB9
		public CT_Bevel()
		{
			this.wField = 76200L;
			this.hField = 76200L;
			this.prstField = ST_BevelPresetType.circle;
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0001FDE0 File Offset: 0x0001DFE0
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x0001FDE8 File Offset: 0x0001DFE8
		[DefaultValue(typeof(long), "76200")]
		[XmlAttribute]
		public long w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x0001FDF1 File Offset: 0x0001DFF1
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x0001FDF9 File Offset: 0x0001DFF9
		[XmlAttribute]
		[DefaultValue(typeof(long), "76200")]
		public long h
		{
			get
			{
				return this.hField;
			}
			set
			{
				this.hField = value;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x0001FE02 File Offset: 0x0001E002
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x0001FE0A File Offset: 0x0001E00A
		[XmlAttribute]
		[DefaultValue(ST_BevelPresetType.circle)]
		public ST_BevelPresetType prst
		{
			get
			{
				return this.prstField;
			}
			set
			{
				this.prstField = value;
			}
		}

		// Token: 0x04000787 RID: 1927
		private long wField;

		// Token: 0x04000788 RID: 1928
		private long hField;

		// Token: 0x04000789 RID: 1929
		private ST_BevelPresetType prstField;
	}
}
