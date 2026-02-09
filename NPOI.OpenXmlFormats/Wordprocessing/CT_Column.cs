using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000679 RID: 1657
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Column
	{
		// Token: 0x060045F1 RID: 17905 RVA: 0x000A96A0 File Offset: 0x000A78A0
		public static CT_Column Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Column
			{
				w = XmlHelper.ReadULong(node.Attributes["w:w"]),
				space = XmlHelper.ReadULong(node.Attributes["w:space"])
			};
		}

		// Token: 0x060045F2 RID: 17906 RVA: 0x000A96F0 File Offset: 0x000A78F0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:w", this.w);
			XmlHelper.WriteAttribute(sw, "w:space", this.space);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A83 RID: 6787
		// (get) Token: 0x060045F3 RID: 17907 RVA: 0x000A9750 File Offset: 0x000A7950
		// (set) Token: 0x060045F4 RID: 17908 RVA: 0x000A9758 File Offset: 0x000A7958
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

		// Token: 0x17001A84 RID: 6788
		// (get) Token: 0x060045F5 RID: 17909 RVA: 0x000A9761 File Offset: 0x000A7961
		// (set) Token: 0x060045F6 RID: 17910 RVA: 0x000A9769 File Offset: 0x000A7969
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

		// Token: 0x17001A85 RID: 6789
		// (get) Token: 0x060045F7 RID: 17911 RVA: 0x000A9772 File Offset: 0x000A7972
		// (set) Token: 0x060045F8 RID: 17912 RVA: 0x000A977A File Offset: 0x000A797A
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

		// Token: 0x17001A86 RID: 6790
		// (get) Token: 0x060045F9 RID: 17913 RVA: 0x000A9783 File Offset: 0x000A7983
		// (set) Token: 0x060045FA RID: 17914 RVA: 0x000A978B File Offset: 0x000A798B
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

		// Token: 0x04002BF2 RID: 11250
		private ulong wField;

		// Token: 0x04002BF3 RID: 11251
		private bool wFieldSpecified;

		// Token: 0x04002BF4 RID: 11252
		private ulong spaceField;

		// Token: 0x04002BF5 RID: 11253
		private bool spaceFieldSpecified;
	}
}
