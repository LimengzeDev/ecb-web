using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200014C RID: 332
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TextFont
	{
		// Token: 0x06000CE1 RID: 3297 RVA: 0x0001C3A1 File Offset: 0x0001A5A1
		public CT_TextFont()
		{
			this.pitchFamilyField = 0;
			this.charsetField = 1;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0001C3B8 File Offset: 0x0001A5B8
		public static CT_TextFont Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextFont ct_TextFont = new CT_TextFont();
			ct_TextFont.typeface = XmlHelper.ReadString(node.Attributes["typeface"]);
			ct_TextFont.panose = XmlHelper.ReadBytes(node.Attributes["panose"]);
			ct_TextFont.pitchFamily = XmlHelper.ReadSByte(node.Attributes["pitchFamily"]);
			if (node.Attributes["charset"] != null)
			{
				ct_TextFont.charsetField = XmlHelper.ReadSByte(node.Attributes["charset"]);
			}
			return ct_TextFont;
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0001C450 File Offset: 0x0001A650
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "typeface", this.typeface);
			XmlHelper.WriteAttribute(sw, "panose", this.panose);
			XmlHelper.WriteAttribute(sw, "pitchFamily", (int)this.pitchFamily);
			if (this.charsetField != 1)
			{
				XmlHelper.WriteAttribute(sw, "charset", (int)this.charset);
			}
			sw.Write("/>");
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0001C4C6 File Offset: 0x0001A6C6
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x0001C4CE File Offset: 0x0001A6CE
		[XmlAttribute]
		public string typeface
		{
			get
			{
				return this.typefaceField;
			}
			set
			{
				this.typefaceField = value;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0001C4D7 File Offset: 0x0001A6D7
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x0001C4DF File Offset: 0x0001A6DF
		[XmlAttribute(DataType = "hexBinary")]
		public byte[] panose
		{
			get
			{
				return this.panoseField;
			}
			set
			{
				this.panoseField = value;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0001C4E8 File Offset: 0x0001A6E8
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x0001C4F0 File Offset: 0x0001A6F0
		[XmlAttribute]
		[DefaultValue(typeof(sbyte), "0")]
		public sbyte pitchFamily
		{
			get
			{
				return this.pitchFamilyField;
			}
			set
			{
				this.pitchFamilyField = value;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x0001C4F9 File Offset: 0x0001A6F9
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x0001C501 File Offset: 0x0001A701
		[XmlAttribute]
		[DefaultValue(typeof(sbyte), "1")]
		public sbyte charset
		{
			get
			{
				return this.charsetField;
			}
			set
			{
				this.charsetField = value;
			}
		}

		// Token: 0x04000698 RID: 1688
		private string typefaceField;

		// Token: 0x04000699 RID: 1689
		private byte[] panoseField;

		// Token: 0x0400069A RID: 1690
		private sbyte pitchFamilyField;

		// Token: 0x0400069B RID: 1691
		private sbyte charsetField;
	}
}
