using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200045C RID: 1116
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_BlurEffect
	{
		// Token: 0x06002C55 RID: 11349 RVA: 0x00075260 File Offset: 0x00073460
		public static CT_BlurEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_BlurEffect
			{
				rad = XmlHelper.ReadLong(node.Attributes["rad"]),
				grow = XmlHelper.ReadBool(node.Attributes["grow"])
			};
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x000752B0 File Offset: 0x000734B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "rad", (double)this.rad);
			XmlHelper.WriteAttribute(sw, "grow", this.grow);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x0007530D File Offset: 0x0007350D
		public CT_BlurEffect()
		{
			this.radField = 0L;
			this.growField = true;
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06002C58 RID: 11352 RVA: 0x00075324 File Offset: 0x00073524
		// (set) Token: 0x06002C59 RID: 11353 RVA: 0x0007532C File Offset: 0x0007352C
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long rad
		{
			get
			{
				return this.radField;
			}
			set
			{
				this.radField = value;
			}
		}

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06002C5A RID: 11354 RVA: 0x00075335 File Offset: 0x00073535
		// (set) Token: 0x06002C5B RID: 11355 RVA: 0x0007533D File Offset: 0x0007353D
		[DefaultValue(true)]
		[XmlAttribute]
		public bool grow
		{
			get
			{
				return this.growField;
			}
			set
			{
				this.growField = value;
			}
		}

		// Token: 0x04001C6A RID: 7274
		private long radField;

		// Token: 0x04001C6B RID: 7275
		private bool growField;
	}
}
