using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000629 RID: 1577
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Zoom
	{
		// Token: 0x06004247 RID: 16967 RVA: 0x0009E01E File Offset: 0x0009C21E
		public CT_Zoom()
		{
			this.valField = ST_Zoom.none;
			this.percent = "100";
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x0009E038 File Offset: 0x0009C238
		public static CT_Zoom Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Zoom ct_Zoom = new CT_Zoom();
			if (node.Attributes["w:val"] != null)
			{
				ct_Zoom.val = (ST_Zoom)Enum.Parse(typeof(ST_Zoom), node.Attributes["w:val"].Value);
			}
			ct_Zoom.percent = XmlHelper.ReadString(node.Attributes["w:percent"]);
			return ct_Zoom;
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x0009E0B0 File Offset: 0x0009C2B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.val != ST_Zoom.none)
			{
				XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:percent", this.percent);
			sw.Write("/>");
		}

		// Token: 0x1700192F RID: 6447
		// (get) Token: 0x0600424A RID: 16970 RVA: 0x0009E10D File Offset: 0x0009C30D
		// (set) Token: 0x0600424B RID: 16971 RVA: 0x0009E115 File Offset: 0x0009C315
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Zoom val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x17001930 RID: 6448
		// (get) Token: 0x0600424C RID: 16972 RVA: 0x0009E11E File Offset: 0x0009C31E
		// (set) Token: 0x0600424D RID: 16973 RVA: 0x0009E126 File Offset: 0x0009C326
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x17001931 RID: 6449
		// (get) Token: 0x0600424E RID: 16974 RVA: 0x0009E12F File Offset: 0x0009C32F
		// (set) Token: 0x0600424F RID: 16975 RVA: 0x0009E137 File Offset: 0x0009C337
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string percent
		{
			get
			{
				return this.percentField;
			}
			set
			{
				this.percentField = value;
			}
		}

		// Token: 0x04002A08 RID: 10760
		private ST_Zoom valField;

		// Token: 0x04002A09 RID: 10761
		private bool valFieldSpecified;

		// Token: 0x04002A0A RID: 10762
		private string percentField;
	}
}
