using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003DB RID: 987
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_EmbeddedWAVAudioFile
	{
		// Token: 0x060026CD RID: 9933 RVA: 0x00069B85 File Offset: 0x00067D85
		public CT_EmbeddedWAVAudioFile()
		{
			this.nameField = "";
			this.builtInField = false;
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x00069BA0 File Offset: 0x00067DA0
		public static CT_EmbeddedWAVAudioFile Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_EmbeddedWAVAudioFile
			{
				embed = XmlHelper.ReadString(node.Attributes["embed"]),
				name = XmlHelper.ReadString(node.Attributes["name"]),
				builtIn = XmlHelper.ReadBool(node.Attributes["builtIn"])
			};
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x00069C0C File Offset: 0x00067E0C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "embed", this.embed);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "builtIn", this.builtIn);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x00069C79 File Offset: 0x00067E79
		// (set) Token: 0x060026D1 RID: 9937 RVA: 0x00069C81 File Offset: 0x00067E81
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string embed
		{
			get
			{
				return this.embedField;
			}
			set
			{
				this.embedField = value;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x00069C8A File Offset: 0x00067E8A
		// (set) Token: 0x060026D3 RID: 9939 RVA: 0x00069C92 File Offset: 0x00067E92
		[XmlAttribute]
		[DefaultValue("")]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x00069C9B File Offset: 0x00067E9B
		// (set) Token: 0x060026D5 RID: 9941 RVA: 0x00069CA3 File Offset: 0x00067EA3
		[XmlAttribute]
		[DefaultValue(false)]
		public bool builtIn
		{
			get
			{
				return this.builtInField;
			}
			set
			{
				this.builtInField = value;
			}
		}

		// Token: 0x0400189A RID: 6298
		private string embedField;

		// Token: 0x0400189B RID: 6299
		private string nameField;

		// Token: 0x0400189C RID: 6300
		private bool builtInField;
	}
}
