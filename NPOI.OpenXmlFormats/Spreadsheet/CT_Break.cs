using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F9 RID: 1273
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Break
	{
		// Token: 0x0600327F RID: 12927 RVA: 0x0007EF58 File Offset: 0x0007D158
		public CT_Break()
		{
			this.idField = 0U;
			this.minField = 0U;
			this.maxField = 0U;
			this.manField = false;
			this.ptField = false;
		}

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06003280 RID: 12928 RVA: 0x0007EF83 File Offset: 0x0007D183
		// (set) Token: 0x06003281 RID: 12929 RVA: 0x0007EF8B File Offset: 0x0007D18B
		[DefaultValue(typeof(uint), "0")]
		public uint id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06003282 RID: 12930 RVA: 0x0007EF94 File Offset: 0x0007D194
		// (set) Token: 0x06003283 RID: 12931 RVA: 0x0007EF9C File Offset: 0x0007D19C
		[DefaultValue(typeof(uint), "0")]
		public uint min
		{
			get
			{
				return this.minField;
			}
			set
			{
				this.minField = value;
			}
		}

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06003284 RID: 12932 RVA: 0x0007EFA5 File Offset: 0x0007D1A5
		// (set) Token: 0x06003285 RID: 12933 RVA: 0x0007EFAD File Offset: 0x0007D1AD
		[DefaultValue(typeof(uint), "0")]
		public uint max
		{
			get
			{
				return this.maxField;
			}
			set
			{
				this.maxField = value;
			}
		}

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06003286 RID: 12934 RVA: 0x0007EFB6 File Offset: 0x0007D1B6
		// (set) Token: 0x06003287 RID: 12935 RVA: 0x0007EFBE File Offset: 0x0007D1BE
		[DefaultValue(false)]
		public bool man
		{
			get
			{
				return this.manField;
			}
			set
			{
				this.manField = value;
			}
		}

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x06003288 RID: 12936 RVA: 0x0007EFC7 File Offset: 0x0007D1C7
		// (set) Token: 0x06003289 RID: 12937 RVA: 0x0007EFCF File Offset: 0x0007D1CF
		[DefaultValue(false)]
		public bool pt
		{
			get
			{
				return this.ptField;
			}
			set
			{
				this.ptField = value;
			}
		}

		// Token: 0x0600328A RID: 12938 RVA: 0x0007EFD8 File Offset: 0x0007D1D8
		public static CT_Break Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Break
			{
				id = XmlHelper.ReadUInt(node.Attributes["id"]),
				min = XmlHelper.ReadUInt(node.Attributes["min"]),
				max = XmlHelper.ReadUInt(node.Attributes["max"]),
				man = XmlHelper.ReadBool(node.Attributes["man"]),
				pt = XmlHelper.ReadBool(node.Attributes["pt"])
			};
		}

		// Token: 0x0600328B RID: 12939 RVA: 0x0007F078 File Offset: 0x0007D278
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "min", this.min);
			XmlHelper.WriteAttribute(sw, "max", this.max);
			XmlHelper.WriteAttribute(sw, "man", this.man);
			XmlHelper.WriteAttribute(sw, "pt", this.pt);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002030 RID: 8240
		private uint idField;

		// Token: 0x04002031 RID: 8241
		private uint minField;

		// Token: 0x04002032 RID: 8242
		private uint maxField;

		// Token: 0x04002033 RID: 8243
		private bool manField;

		// Token: 0x04002034 RID: 8244
		private bool ptField;
	}
}
