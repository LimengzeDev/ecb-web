using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000452 RID: 1106
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TileInfoProperties
	{
		// Token: 0x06002C04 RID: 11268 RVA: 0x00074BB8 File Offset: 0x00072DB8
		public static CT_TileInfoProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TileInfoProperties ct_TileInfoProperties = new CT_TileInfoProperties();
			ct_TileInfoProperties.tx = XmlHelper.ReadLong(node.Attributes["tx"]);
			ct_TileInfoProperties.ty = XmlHelper.ReadLong(node.Attributes["ty"]);
			ct_TileInfoProperties.sx = XmlHelper.ReadInt(node.Attributes["sx"]);
			ct_TileInfoProperties.sy = XmlHelper.ReadInt(node.Attributes["sy"]);
			if (node.Attributes["flip"] != null)
			{
				ct_TileInfoProperties.flip = (ST_TileFlipMode)Enum.Parse(typeof(ST_TileFlipMode), node.Attributes["flip"].Value);
			}
			if (node.Attributes["algn"] != null)
			{
				ct_TileInfoProperties.algn = (ST_RectAlignment)Enum.Parse(typeof(ST_RectAlignment), node.Attributes["algn"].Value);
			}
			return ct_TileInfoProperties;
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x00074CC0 File Offset: 0x00072EC0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "tx", (double)this.tx);
			XmlHelper.WriteAttribute(sw, "ty", (double)this.ty);
			XmlHelper.WriteAttribute(sw, "sx", this.sx);
			XmlHelper.WriteAttribute(sw, "sy", this.sy);
			XmlHelper.WriteAttribute(sw, "flip", this.flip.ToString());
			XmlHelper.WriteAttribute(sw, "algn", this.algn.ToString());
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06002C06 RID: 11270 RVA: 0x00074D76 File Offset: 0x00072F76
		// (set) Token: 0x06002C07 RID: 11271 RVA: 0x00074D7E File Offset: 0x00072F7E
		[XmlAttribute]
		public long tx
		{
			get
			{
				return this.txField;
			}
			set
			{
				this.txField = value;
			}
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06002C08 RID: 11272 RVA: 0x00074D87 File Offset: 0x00072F87
		// (set) Token: 0x06002C09 RID: 11273 RVA: 0x00074D8F File Offset: 0x00072F8F
		[XmlIgnore]
		public bool txSpecified
		{
			get
			{
				return this.txFieldSpecified;
			}
			set
			{
				this.txFieldSpecified = value;
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06002C0A RID: 11274 RVA: 0x00074D98 File Offset: 0x00072F98
		// (set) Token: 0x06002C0B RID: 11275 RVA: 0x00074DA0 File Offset: 0x00072FA0
		[XmlAttribute]
		public long ty
		{
			get
			{
				return this.tyField;
			}
			set
			{
				this.tyField = value;
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06002C0C RID: 11276 RVA: 0x00074DA9 File Offset: 0x00072FA9
		// (set) Token: 0x06002C0D RID: 11277 RVA: 0x00074DB1 File Offset: 0x00072FB1
		[XmlIgnore]
		public bool tySpecified
		{
			get
			{
				return this.tyFieldSpecified;
			}
			set
			{
				this.tyFieldSpecified = value;
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06002C0E RID: 11278 RVA: 0x00074DBA File Offset: 0x00072FBA
		// (set) Token: 0x06002C0F RID: 11279 RVA: 0x00074DC2 File Offset: 0x00072FC2
		[XmlAttribute]
		public int sx
		{
			get
			{
				return this.sxField;
			}
			set
			{
				this.sxField = value;
			}
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06002C10 RID: 11280 RVA: 0x00074DCB File Offset: 0x00072FCB
		// (set) Token: 0x06002C11 RID: 11281 RVA: 0x00074DD3 File Offset: 0x00072FD3
		[XmlIgnore]
		public bool sxSpecified
		{
			get
			{
				return this.sxFieldSpecified;
			}
			set
			{
				this.sxFieldSpecified = value;
			}
		}

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06002C12 RID: 11282 RVA: 0x00074DDC File Offset: 0x00072FDC
		// (set) Token: 0x06002C13 RID: 11283 RVA: 0x00074DE4 File Offset: 0x00072FE4
		[XmlAttribute]
		public int sy
		{
			get
			{
				return this.syField;
			}
			set
			{
				this.syField = value;
			}
		}

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06002C14 RID: 11284 RVA: 0x00074DED File Offset: 0x00072FED
		// (set) Token: 0x06002C15 RID: 11285 RVA: 0x00074DF5 File Offset: 0x00072FF5
		[XmlIgnore]
		public bool sySpecified
		{
			get
			{
				return this.syFieldSpecified;
			}
			set
			{
				this.syFieldSpecified = value;
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06002C16 RID: 11286 RVA: 0x00074DFE File Offset: 0x00072FFE
		// (set) Token: 0x06002C17 RID: 11287 RVA: 0x00074E06 File Offset: 0x00073006
		[XmlAttribute]
		public ST_TileFlipMode flip
		{
			get
			{
				return this.flipField;
			}
			set
			{
				this.flipField = value;
			}
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06002C18 RID: 11288 RVA: 0x00074E0F File Offset: 0x0007300F
		// (set) Token: 0x06002C19 RID: 11289 RVA: 0x00074E17 File Offset: 0x00073017
		[XmlIgnore]
		public bool flipSpecified
		{
			get
			{
				return this.flipFieldSpecified;
			}
			set
			{
				this.flipFieldSpecified = value;
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06002C1A RID: 11290 RVA: 0x00074E20 File Offset: 0x00073020
		// (set) Token: 0x06002C1B RID: 11291 RVA: 0x00074E28 File Offset: 0x00073028
		[XmlAttribute]
		public ST_RectAlignment algn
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

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06002C1C RID: 11292 RVA: 0x00074E31 File Offset: 0x00073031
		// (set) Token: 0x06002C1D RID: 11293 RVA: 0x00074E39 File Offset: 0x00073039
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

		// Token: 0x04001C0C RID: 7180
		private long txField;

		// Token: 0x04001C0D RID: 7181
		private bool txFieldSpecified;

		// Token: 0x04001C0E RID: 7182
		private long tyField;

		// Token: 0x04001C0F RID: 7183
		private bool tyFieldSpecified;

		// Token: 0x04001C10 RID: 7184
		private int sxField;

		// Token: 0x04001C11 RID: 7185
		private bool sxFieldSpecified;

		// Token: 0x04001C12 RID: 7186
		private int syField;

		// Token: 0x04001C13 RID: 7187
		private bool syFieldSpecified;

		// Token: 0x04001C14 RID: 7188
		private ST_TileFlipMode flipField;

		// Token: 0x04001C15 RID: 7189
		private bool flipFieldSpecified;

		// Token: 0x04001C16 RID: 7190
		private ST_RectAlignment algnField;

		// Token: 0x04001C17 RID: 7191
		private bool algnFieldSpecified;
	}
}
