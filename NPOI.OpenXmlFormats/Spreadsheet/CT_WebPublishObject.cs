using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000299 RID: 665
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_WebPublishObject
	{
		// Token: 0x06001E56 RID: 7766 RVA: 0x000483FB File Offset: 0x000465FB
		public CT_WebPublishObject()
		{
			this.autoRepublishField = false;
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x0004840C File Offset: 0x0004660C
		public static CT_WebPublishObject Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_WebPublishObject
			{
				id = XmlHelper.ReadUInt(node.Attributes["id"]),
				divId = XmlHelper.ReadString(node.Attributes["divId"]),
				sourceObject = XmlHelper.ReadString(node.Attributes["sourceObject"]),
				destinationFile = XmlHelper.ReadString(node.Attributes["destinationFile"]),
				title = XmlHelper.ReadString(node.Attributes["title"]),
				autoRepublish = XmlHelper.ReadBool(node.Attributes["autoRepublish"])
			};
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000484C8 File Offset: 0x000466C8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "divId", this.divId);
			XmlHelper.WriteAttribute(sw, "sourceObject", this.sourceObject);
			XmlHelper.WriteAttribute(sw, "destinationFile", this.destinationFile);
			XmlHelper.WriteAttribute(sw, "title", this.title);
			XmlHelper.WriteAttribute(sw, "autoRepublish", this.autoRepublish);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06001E59 RID: 7769 RVA: 0x00048568 File Offset: 0x00046768
		// (set) Token: 0x06001E5A RID: 7770 RVA: 0x00048570 File Offset: 0x00046770
		[XmlAnyAttribute]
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

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06001E5B RID: 7771 RVA: 0x00048579 File Offset: 0x00046779
		// (set) Token: 0x06001E5C RID: 7772 RVA: 0x00048581 File Offset: 0x00046781
		[XmlAnyAttribute]
		public string divId
		{
			get
			{
				return this.divIdField;
			}
			set
			{
				this.divIdField = value;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06001E5D RID: 7773 RVA: 0x0004858A File Offset: 0x0004678A
		// (set) Token: 0x06001E5E RID: 7774 RVA: 0x00048592 File Offset: 0x00046792
		[XmlAnyAttribute]
		public string sourceObject
		{
			get
			{
				return this.sourceObjectField;
			}
			set
			{
				this.sourceObjectField = value;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06001E5F RID: 7775 RVA: 0x0004859B File Offset: 0x0004679B
		// (set) Token: 0x06001E60 RID: 7776 RVA: 0x000485A3 File Offset: 0x000467A3
		[XmlAnyAttribute]
		public string destinationFile
		{
			get
			{
				return this.destinationFileField;
			}
			set
			{
				this.destinationFileField = value;
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06001E61 RID: 7777 RVA: 0x000485AC File Offset: 0x000467AC
		// (set) Token: 0x06001E62 RID: 7778 RVA: 0x000485B4 File Offset: 0x000467B4
		[XmlAnyAttribute]
		public string title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06001E63 RID: 7779 RVA: 0x000485BD File Offset: 0x000467BD
		// (set) Token: 0x06001E64 RID: 7780 RVA: 0x000485C5 File Offset: 0x000467C5
		[XmlAnyAttribute]
		[DefaultValue(false)]
		public bool autoRepublish
		{
			get
			{
				return this.autoRepublishField;
			}
			set
			{
				this.autoRepublishField = value;
			}
		}

		// Token: 0x04000F7C RID: 3964
		private uint idField;

		// Token: 0x04000F7D RID: 3965
		private string divIdField;

		// Token: 0x04000F7E RID: 3966
		private string sourceObjectField;

		// Token: 0x04000F7F RID: 3967
		private string destinationFileField;

		// Token: 0x04000F80 RID: 3968
		private string titleField;

		// Token: 0x04000F81 RID: 3969
		private bool autoRepublishField;
	}
}
