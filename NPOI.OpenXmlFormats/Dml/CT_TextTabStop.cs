using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000137 RID: 311
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TextTabStop
	{
		// Token: 0x06000BEC RID: 3052 RVA: 0x0001A738 File Offset: 0x00018938
		public static CT_TextTabStop Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextTabStop ct_TextTabStop = new CT_TextTabStop();
			ct_TextTabStop.pos = XmlHelper.ReadInt(node.Attributes["pos"]);
			if (node.Attributes["algn"] != null)
			{
				ct_TextTabStop.algn = (ST_TextTabAlignType)Enum.Parse(typeof(ST_TextTabAlignType), node.Attributes["algn"].Value);
			}
			return ct_TextTabStop;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0001A7B0 File Offset: 0x000189B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "pos", this.pos);
			XmlHelper.WriteAttribute(sw, "algn", this.algn.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x0001A805 File Offset: 0x00018A05
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x0001A80D File Offset: 0x00018A0D
		[XmlAttribute]
		public int pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x0001A816 File Offset: 0x00018A16
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x0001A81E File Offset: 0x00018A1E
		[XmlIgnore]
		public bool posSpecified
		{
			get
			{
				return this.posFieldSpecified;
			}
			set
			{
				this.posFieldSpecified = value;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x0001A827 File Offset: 0x00018A27
		// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x0001A82F File Offset: 0x00018A2F
		[XmlAttribute]
		public ST_TextTabAlignType algn
		{
			get
			{
				return this.algnField;
			}
			set
			{
				this.algnField = value;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0001A838 File Offset: 0x00018A38
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x0001A840 File Offset: 0x00018A40
		[XmlIgnore]
		public bool algnSpecified
		{
			get
			{
				return this.algnFieldSpecified;
			}
			set
			{
				this.algnFieldSpecified = value;
			}
		}

		// Token: 0x04000615 RID: 1557
		private int posField;

		// Token: 0x04000616 RID: 1558
		private bool posFieldSpecified;

		// Token: 0x04000617 RID: 1559
		private ST_TextTabAlignType algnField;

		// Token: 0x04000618 RID: 1560
		private bool algnFieldSpecified;
	}
}
