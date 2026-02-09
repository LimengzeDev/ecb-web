using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200031F RID: 799
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PageSz
	{
		// Token: 0x060021BC RID: 8636 RVA: 0x00054158 File Offset: 0x00052358
		public static CT_PageSz Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageSz ct_PageSz = new CT_PageSz();
			ct_PageSz.w = XmlHelper.ReadULong(node.Attributes["w:w"]);
			ct_PageSz.h = XmlHelper.ReadULong(node.Attributes["w:h"]);
			if (node.Attributes["w:orient"] != null)
			{
				ct_PageSz.orient = (ST_PageOrientation)Enum.Parse(typeof(ST_PageOrientation), node.Attributes["w:orient"].Value);
			}
			ct_PageSz.code = XmlHelper.ReadString(node.Attributes["w:code"]);
			return ct_PageSz;
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x00054204 File Offset: 0x00052404
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:w", this.w);
			XmlHelper.WriteAttribute(sw, "w:h", this.h);
			if (this.orientField != ST_PageOrientation.portrait)
			{
				XmlHelper.WriteAttribute(sw, "w:orient", this.orient.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:code", this.code);
			sw.Write("/>");
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x00054287 File Offset: 0x00052487
		// (set) Token: 0x060021BF RID: 8639 RVA: 0x0005428F File Offset: 0x0005248F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong w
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

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x00054298 File Offset: 0x00052498
		// (set) Token: 0x060021C1 RID: 8641 RVA: 0x000542A0 File Offset: 0x000524A0
		[XmlIgnore]
		public bool wSpecified
		{
			get
			{
				return this.wFieldSpecified;
			}
			set
			{
				this.wFieldSpecified = value;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x000542A9 File Offset: 0x000524A9
		// (set) Token: 0x060021C3 RID: 8643 RVA: 0x000542B1 File Offset: 0x000524B1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong h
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

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x000542BA File Offset: 0x000524BA
		// (set) Token: 0x060021C5 RID: 8645 RVA: 0x000542C2 File Offset: 0x000524C2
		[XmlIgnore]
		public bool hSpecified
		{
			get
			{
				return this.hFieldSpecified;
			}
			set
			{
				this.hFieldSpecified = value;
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060021C6 RID: 8646 RVA: 0x000542CB File Offset: 0x000524CB
		// (set) Token: 0x060021C7 RID: 8647 RVA: 0x000542D3 File Offset: 0x000524D3
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_PageOrientation orient
		{
			get
			{
				return this.orientField;
			}
			set
			{
				this.orientField = value;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060021C8 RID: 8648 RVA: 0x000542DC File Offset: 0x000524DC
		// (set) Token: 0x060021C9 RID: 8649 RVA: 0x000542E4 File Offset: 0x000524E4
		[XmlIgnore]
		public bool orientSpecified
		{
			get
			{
				return this.orientFieldSpecified;
			}
			set
			{
				this.orientFieldSpecified = value;
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x000542ED File Offset: 0x000524ED
		// (set) Token: 0x060021CB RID: 8651 RVA: 0x000542F5 File Offset: 0x000524F5
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string code
		{
			get
			{
				return this.codeField;
			}
			set
			{
				this.codeField = value;
			}
		}

		// Token: 0x040012A6 RID: 4774
		private ulong wField;

		// Token: 0x040012A7 RID: 4775
		private bool wFieldSpecified;

		// Token: 0x040012A8 RID: 4776
		private ulong hField;

		// Token: 0x040012A9 RID: 4777
		private bool hFieldSpecified;

		// Token: 0x040012AA RID: 4778
		private ST_PageOrientation orientField;

		// Token: 0x040012AB RID: 4779
		private bool orientFieldSpecified;

		// Token: 0x040012AC RID: 4780
		private string codeField;
	}
}
