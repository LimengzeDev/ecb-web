using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000146 RID: 326
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextAutonumberBullet
	{
		// Token: 0x06000CC1 RID: 3265 RVA: 0x0001BF64 File Offset: 0x0001A164
		public static CT_TextAutonumberBullet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextAutonumberBullet ct_TextAutonumberBullet = new CT_TextAutonumberBullet();
			if (node.Attributes["type"] != null)
			{
				ct_TextAutonumberBullet.type = (ST_TextAutonumberScheme)Enum.Parse(typeof(ST_TextAutonumberScheme), node.Attributes["type"].Value);
			}
			ct_TextAutonumberBullet.startAt = XmlHelper.ReadInt(node.Attributes["startAt"]);
			return ct_TextAutonumberBullet;
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0001BFDC File Offset: 0x0001A1DC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "startAt", this.startAt);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0001C042 File Offset: 0x0001A242
		public CT_TextAutonumberBullet()
		{
			this.startAtField = 1;
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0001C051 File Offset: 0x0001A251
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x0001C059 File Offset: 0x0001A259
		[XmlAttribute]
		public ST_TextAutonumberScheme type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0001C062 File Offset: 0x0001A262
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x0001C06A File Offset: 0x0001A26A
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0001C073 File Offset: 0x0001A273
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x0001C07B File Offset: 0x0001A27B
		[DefaultValue(1)]
		[XmlAttribute]
		public int startAt
		{
			get
			{
				return this.startAtField;
			}
			set
			{
				this.startAtField = value;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0001C084 File Offset: 0x0001A284
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x0001C08C File Offset: 0x0001A28C
		[XmlIgnore]
		public bool startAtSpecified
		{
			get
			{
				return this.startAtFieldSpecified;
			}
			set
			{
				this.startAtFieldSpecified = value;
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0001C095 File Offset: 0x0001A295
		public bool IsSetStartAt()
		{
			return this.startAtField >= 1;
		}

		// Token: 0x04000666 RID: 1638
		private ST_TextAutonumberScheme typeField;

		// Token: 0x04000667 RID: 1639
		private bool typeFieldSpecified;

		// Token: 0x04000668 RID: 1640
		private int startAtField;

		// Token: 0x04000669 RID: 1641
		private bool startAtFieldSpecified;
	}
}
