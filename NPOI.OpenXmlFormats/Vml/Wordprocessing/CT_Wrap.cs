using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml.Wordprocessing
{
	// Token: 0x02000604 RID: 1540
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:word", IsNullable = true)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:word")]
	[Serializable]
	public class CT_Wrap
	{
		// Token: 0x06003E37 RID: 15927 RVA: 0x000911C8 File Offset: 0x0008F3C8
		public static CT_Wrap Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Wrap ct_Wrap = new CT_Wrap();
			if (node.Attributes["type"] != null)
			{
				ct_Wrap.type = (ST_WrapType)Enum.Parse(typeof(ST_WrapType), node.Attributes["type"].Value);
			}
			if (node.Attributes["side"] != null)
			{
				ct_Wrap.side = (ST_WrapSide)Enum.Parse(typeof(ST_WrapSide), node.Attributes["side"].Value);
			}
			if (node.Attributes["anchorx"] != null)
			{
				ct_Wrap.anchorx = (ST_HorizontalAnchor)Enum.Parse(typeof(ST_HorizontalAnchor), node.Attributes["anchorx"].Value);
			}
			if (node.Attributes["anchory"] != null)
			{
				ct_Wrap.anchory = (ST_VerticalAnchor)Enum.Parse(typeof(ST_VerticalAnchor), node.Attributes["anchory"].Value);
			}
			return ct_Wrap;
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x000912E8 File Offset: 0x0008F4E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.type != ST_WrapType.none)
			{
				XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			}
			XmlHelper.WriteAttribute(sw, "side", this.side.ToString());
			XmlHelper.WriteAttribute(sw, "anchorx", this.anchorx.ToString());
			XmlHelper.WriteAttribute(sw, "anchory", this.anchory.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x06003E39 RID: 15929 RVA: 0x00091397 File Offset: 0x0008F597
		// (set) Token: 0x06003E3A RID: 15930 RVA: 0x0009139F File Offset: 0x0008F59F
		[XmlAttribute]
		public ST_WrapType type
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

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x06003E3B RID: 15931 RVA: 0x000913A8 File Offset: 0x0008F5A8
		// (set) Token: 0x06003E3C RID: 15932 RVA: 0x000913B0 File Offset: 0x0008F5B0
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

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x06003E3D RID: 15933 RVA: 0x000913B9 File Offset: 0x0008F5B9
		// (set) Token: 0x06003E3E RID: 15934 RVA: 0x000913C1 File Offset: 0x0008F5C1
		[XmlAttribute]
		public ST_WrapSide side
		{
			get
			{
				return this.sideField;
			}
			set
			{
				this.sideField = value;
			}
		}

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x06003E3F RID: 15935 RVA: 0x000913CA File Offset: 0x0008F5CA
		// (set) Token: 0x06003E40 RID: 15936 RVA: 0x000913D2 File Offset: 0x0008F5D2
		[XmlIgnore]
		public bool sideSpecified
		{
			get
			{
				return this.sideFieldSpecified;
			}
			set
			{
				this.sideFieldSpecified = value;
			}
		}

		// Token: 0x17001786 RID: 6022
		// (get) Token: 0x06003E41 RID: 15937 RVA: 0x000913DB File Offset: 0x0008F5DB
		// (set) Token: 0x06003E42 RID: 15938 RVA: 0x000913E3 File Offset: 0x0008F5E3
		[XmlAttribute]
		public ST_HorizontalAnchor anchorx
		{
			get
			{
				return this.anchorxField;
			}
			set
			{
				this.anchorxField = value;
			}
		}

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x06003E43 RID: 15939 RVA: 0x000913EC File Offset: 0x0008F5EC
		// (set) Token: 0x06003E44 RID: 15940 RVA: 0x000913F4 File Offset: 0x0008F5F4
		[XmlIgnore]
		public bool anchorxSpecified
		{
			get
			{
				return this.anchorxFieldSpecified;
			}
			set
			{
				this.anchorxFieldSpecified = value;
			}
		}

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x06003E45 RID: 15941 RVA: 0x000913FD File Offset: 0x0008F5FD
		// (set) Token: 0x06003E46 RID: 15942 RVA: 0x00091405 File Offset: 0x0008F605
		[XmlAttribute]
		public ST_VerticalAnchor anchory
		{
			get
			{
				return this.anchoryField;
			}
			set
			{
				this.anchoryField = value;
			}
		}

		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x06003E47 RID: 15943 RVA: 0x0009140E File Offset: 0x0008F60E
		// (set) Token: 0x06003E48 RID: 15944 RVA: 0x00091416 File Offset: 0x0008F616
		[XmlIgnore]
		public bool anchorySpecified
		{
			get
			{
				return this.anchoryFieldSpecified;
			}
			set
			{
				this.anchoryFieldSpecified = value;
			}
		}

		// Token: 0x040027D5 RID: 10197
		private ST_WrapType typeField;

		// Token: 0x040027D6 RID: 10198
		private bool typeFieldSpecified;

		// Token: 0x040027D7 RID: 10199
		private ST_WrapSide sideField;

		// Token: 0x040027D8 RID: 10200
		private bool sideFieldSpecified;

		// Token: 0x040027D9 RID: 10201
		private ST_HorizontalAnchor anchorxField;

		// Token: 0x040027DA RID: 10202
		private bool anchorxFieldSpecified;

		// Token: 0x040027DB RID: 10203
		private ST_VerticalAnchor anchoryField;

		// Token: 0x040027DC RID: 10204
		private bool anchoryFieldSpecified;
	}
}
