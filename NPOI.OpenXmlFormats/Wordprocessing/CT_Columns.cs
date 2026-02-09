using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200067A RID: 1658
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Columns
	{
		// Token: 0x060045FC RID: 17916 RVA: 0x000A979C File Offset: 0x000A799C
		public CT_Columns()
		{
			this.equalWidthField = ST_OnOff.off;
			this.sepField = ST_OnOff.off;
		}

		// Token: 0x060045FD RID: 17917 RVA: 0x000A97B4 File Offset: 0x000A79B4
		public static CT_Columns Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Columns ct_Columns = new CT_Columns();
			if (node.Attributes["w:equalWidth"] != null)
			{
				ct_Columns.equalWidth = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:equalWidth"].Value);
			}
			ct_Columns.space = XmlHelper.ReadULong(node.Attributes["w:space"]);
			ct_Columns.num = XmlHelper.ReadString(node.Attributes["w:num"]);
			if (node.Attributes["w:sep"] != null)
			{
				ct_Columns.sep = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:sep"].Value);
			}
			ct_Columns.col = new List<CT_Column>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "col")
				{
					ct_Columns.col.Add(CT_Column.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Columns;
		}

		// Token: 0x060045FE RID: 17918 RVA: 0x000A98FC File Offset: 0x000A7AFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.equalWidth != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:equalWidth", this.equalWidth.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:space", this.space);
			XmlHelper.WriteAttribute(sw, "w:num", this.num);
			if (this.sep != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:sep", this.sep.ToString());
			}
			sw.Write(">");
			if (this.col != null)
			{
				foreach (CT_Column ct_Column in this.col)
				{
					ct_Column.Write(sw, "col");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A87 RID: 6791
		// (get) Token: 0x060045FF RID: 17919 RVA: 0x000A99F4 File Offset: 0x000A7BF4
		// (set) Token: 0x06004600 RID: 17920 RVA: 0x000A99FC File Offset: 0x000A7BFC
		[XmlElement("col", Order = 0)]
		public List<CT_Column> col
		{
			get
			{
				return this.colField;
			}
			set
			{
				this.colField = value;
			}
		}

		// Token: 0x17001A88 RID: 6792
		// (get) Token: 0x06004601 RID: 17921 RVA: 0x000A9A05 File Offset: 0x000A7C05
		// (set) Token: 0x06004602 RID: 17922 RVA: 0x000A9A0D File Offset: 0x000A7C0D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff equalWidth
		{
			get
			{
				return this.equalWidthField;
			}
			set
			{
				this.equalWidthField = value;
			}
		}

		// Token: 0x17001A89 RID: 6793
		// (get) Token: 0x06004603 RID: 17923 RVA: 0x000A9A16 File Offset: 0x000A7C16
		// (set) Token: 0x06004604 RID: 17924 RVA: 0x000A9A1E File Offset: 0x000A7C1E
		[XmlIgnore]
		public bool equalWidthSpecified
		{
			get
			{
				return this.equalWidthFieldSpecified;
			}
			set
			{
				this.equalWidthFieldSpecified = value;
			}
		}

		// Token: 0x17001A8A RID: 6794
		// (get) Token: 0x06004605 RID: 17925 RVA: 0x000A9A27 File Offset: 0x000A7C27
		// (set) Token: 0x06004606 RID: 17926 RVA: 0x000A9A2F File Offset: 0x000A7C2F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong space
		{
			get
			{
				return this.spaceField;
			}
			set
			{
				this.spaceField = value;
			}
		}

		// Token: 0x17001A8B RID: 6795
		// (get) Token: 0x06004607 RID: 17927 RVA: 0x000A9A38 File Offset: 0x000A7C38
		// (set) Token: 0x06004608 RID: 17928 RVA: 0x000A9A40 File Offset: 0x000A7C40
		[XmlIgnore]
		public bool spaceSpecified
		{
			get
			{
				return this.spaceFieldSpecified;
			}
			set
			{
				this.spaceFieldSpecified = value;
			}
		}

		// Token: 0x17001A8C RID: 6796
		// (get) Token: 0x06004609 RID: 17929 RVA: 0x000A9A49 File Offset: 0x000A7C49
		// (set) Token: 0x0600460A RID: 17930 RVA: 0x000A9A51 File Offset: 0x000A7C51
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string num
		{
			get
			{
				return this.numField;
			}
			set
			{
				this.numField = value;
			}
		}

		// Token: 0x17001A8D RID: 6797
		// (get) Token: 0x0600460B RID: 17931 RVA: 0x000A9A5A File Offset: 0x000A7C5A
		// (set) Token: 0x0600460C RID: 17932 RVA: 0x000A9A62 File Offset: 0x000A7C62
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff sep
		{
			get
			{
				return this.sepField;
			}
			set
			{
				this.sepField = value;
			}
		}

		// Token: 0x17001A8E RID: 6798
		// (get) Token: 0x0600460D RID: 17933 RVA: 0x000A9A6B File Offset: 0x000A7C6B
		// (set) Token: 0x0600460E RID: 17934 RVA: 0x000A9A73 File Offset: 0x000A7C73
		[XmlIgnore]
		public bool sepSpecified
		{
			get
			{
				return this.sepFieldSpecified;
			}
			set
			{
				this.sepFieldSpecified = value;
			}
		}

		// Token: 0x04002BF6 RID: 11254
		private List<CT_Column> colField;

		// Token: 0x04002BF7 RID: 11255
		private ST_OnOff equalWidthField;

		// Token: 0x04002BF8 RID: 11256
		private bool equalWidthFieldSpecified;

		// Token: 0x04002BF9 RID: 11257
		private ulong spaceField;

		// Token: 0x04002BFA RID: 11258
		private bool spaceFieldSpecified;

		// Token: 0x04002BFB RID: 11259
		private string numField;

		// Token: 0x04002BFC RID: 11260
		private ST_OnOff sepField;

		// Token: 0x04002BFD RID: 11261
		private bool sepFieldSpecified;
	}
}
