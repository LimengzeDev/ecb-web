using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000327 RID: 807
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PageNumber
	{
		// Token: 0x060021FC RID: 8700 RVA: 0x00054934 File Offset: 0x00052B34
		public static CT_PageNumber Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageNumber ct_PageNumber = new CT_PageNumber();
			if (node.Attributes["w:fmt"] != null)
			{
				ct_PageNumber.fmt = (ST_NumberFormat)Enum.Parse(typeof(ST_NumberFormat), node.Attributes["w:fmt"].Value);
			}
			ct_PageNumber.start = XmlHelper.ReadString(node.Attributes["w:start"]);
			ct_PageNumber.chapStyle = XmlHelper.ReadString(node.Attributes["w:chapStyle"]);
			if (node.Attributes["w:chapSep"] != null)
			{
				ct_PageNumber.chapSep = (ST_ChapterSep)Enum.Parse(typeof(ST_ChapterSep), node.Attributes["w:chapSep"].Value);
			}
			return ct_PageNumber;
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x00054A08 File Offset: 0x00052C08
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:fmt", this.fmt.ToString());
			XmlHelper.WriteAttribute(sw, "w:start", this.start);
			XmlHelper.WriteAttribute(sw, "w:chapStyle", this.chapStyle);
			XmlHelper.WriteAttribute(sw, "w:chapSep", this.chapSep.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x00054A9A File Offset: 0x00052C9A
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x00054AA2 File Offset: 0x00052CA2
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_NumberFormat fmt
		{
			get
			{
				return this.fmtField;
			}
			set
			{
				this.fmtField = value;
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x00054AAB File Offset: 0x00052CAB
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x00054AB3 File Offset: 0x00052CB3
		[XmlIgnore]
		public bool fmtSpecified
		{
			get
			{
				return this.fmtFieldSpecified;
			}
			set
			{
				this.fmtFieldSpecified = value;
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x00054ABC File Offset: 0x00052CBC
		// (set) Token: 0x06002203 RID: 8707 RVA: 0x00054AC4 File Offset: 0x00052CC4
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x00054ACD File Offset: 0x00052CCD
		// (set) Token: 0x06002205 RID: 8709 RVA: 0x00054AD5 File Offset: 0x00052CD5
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string chapStyle
		{
			get
			{
				return this.chapStyleField;
			}
			set
			{
				this.chapStyleField = value;
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06002206 RID: 8710 RVA: 0x00054ADE File Offset: 0x00052CDE
		// (set) Token: 0x06002207 RID: 8711 RVA: 0x00054AE6 File Offset: 0x00052CE6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_ChapterSep chapSep
		{
			get
			{
				return this.chapSepField;
			}
			set
			{
				this.chapSepField = value;
			}
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06002208 RID: 8712 RVA: 0x00054AEF File Offset: 0x00052CEF
		// (set) Token: 0x06002209 RID: 8713 RVA: 0x00054AF7 File Offset: 0x00052CF7
		[XmlIgnore]
		public bool chapSepSpecified
		{
			get
			{
				return this.chapSepFieldSpecified;
			}
			set
			{
				this.chapSepFieldSpecified = value;
			}
		}

		// Token: 0x040012CD RID: 4813
		private ST_NumberFormat fmtField;

		// Token: 0x040012CE RID: 4814
		private bool fmtFieldSpecified;

		// Token: 0x040012CF RID: 4815
		private string startField;

		// Token: 0x040012D0 RID: 4816
		private string chapStyleField;

		// Token: 0x040012D1 RID: 4817
		private ST_ChapterSep chapSepField;

		// Token: 0x040012D2 RID: 4818
		private bool chapSepFieldSpecified;
	}
}
