using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;
using NPOI.OpenXmlFormats.Util;

namespace NPOI.OpenXmlFormats.Vml.Wordprocessing
{
	// Token: 0x02000601 RID: 1537
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:word", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:word")]
	[Serializable]
	public class CT_Border
	{
		// Token: 0x06003E2A RID: 15914 RVA: 0x0009105C File Offset: 0x0008F25C
		public static CT_Border Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Border ct_Border = new CT_Border();
			if (node.Attributes["type"] != null)
			{
				ct_Border.type = (ST_BorderType)Enum.Parse(typeof(ST_BorderType), node.Attributes["type"].Value);
			}
			ct_Border.width = NPOI.OpenXml4Net.Util.XmlHelper.ReadString(node.Attributes["width"]);
			ct_Border.shadow = NPOI.OpenXmlFormats.Util.XmlHelper.ReadBorderShadow(node.Attributes["shadow"]);
			return ct_Border;
		}

		// Token: 0x06003E2B RID: 15915 RVA: 0x000910EC File Offset: 0x0008F2EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.type != ST_BorderType.none)
			{
				NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			}
			NPOI.OpenXml4Net.Util.XmlHelper.WriteAttribute(sw, "width", this.width);
			NPOI.OpenXmlFormats.Util.XmlHelper.WriteAttribute(sw, "shadow", this.shadow);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700177D RID: 6013
		// (get) Token: 0x06003E2C RID: 15916 RVA: 0x0009116B File Offset: 0x0008F36B
		// (set) Token: 0x06003E2D RID: 15917 RVA: 0x00091173 File Offset: 0x0008F373
		[XmlAttribute]
		public ST_BorderType type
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

		// Token: 0x1700177E RID: 6014
		// (get) Token: 0x06003E2E RID: 15918 RVA: 0x0009117C File Offset: 0x0008F37C
		// (set) Token: 0x06003E2F RID: 15919 RVA: 0x00091184 File Offset: 0x0008F384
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

		// Token: 0x1700177F RID: 6015
		// (get) Token: 0x06003E30 RID: 15920 RVA: 0x0009118D File Offset: 0x0008F38D
		// (set) Token: 0x06003E31 RID: 15921 RVA: 0x00091195 File Offset: 0x0008F395
		[XmlAttribute(DataType = "positiveInteger")]
		public string width
		{
			get
			{
				return this.widthField;
			}
			set
			{
				this.widthField = value;
			}
		}

		// Token: 0x17001780 RID: 6016
		// (get) Token: 0x06003E32 RID: 15922 RVA: 0x0009119E File Offset: 0x0008F39E
		// (set) Token: 0x06003E33 RID: 15923 RVA: 0x000911A6 File Offset: 0x0008F3A6
		[XmlAttribute]
		public ST_BorderShadow shadow
		{
			get
			{
				return this.shadowField;
			}
			set
			{
				this.shadowField = value;
			}
		}

		// Token: 0x17001781 RID: 6017
		// (get) Token: 0x06003E34 RID: 15924 RVA: 0x000911AF File Offset: 0x0008F3AF
		// (set) Token: 0x06003E35 RID: 15925 RVA: 0x000911B7 File Offset: 0x0008F3B7
		[XmlIgnore]
		public bool shadowSpecified
		{
			get
			{
				return this.shadowFieldSpecified;
			}
			set
			{
				this.shadowFieldSpecified = value;
			}
		}

		// Token: 0x040027AF RID: 10159
		private ST_BorderType typeField;

		// Token: 0x040027B0 RID: 10160
		private bool typeFieldSpecified;

		// Token: 0x040027B1 RID: 10161
		private string widthField;

		// Token: 0x040027B2 RID: 10162
		private ST_BorderShadow shadowField;

		// Token: 0x040027B3 RID: 10163
		private bool shadowFieldSpecified;
	}
}
