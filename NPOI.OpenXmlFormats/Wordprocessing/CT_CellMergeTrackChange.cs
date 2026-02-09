using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000671 RID: 1649
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_CellMergeTrackChange : CT_TrackChange
	{
		// Token: 0x060045B4 RID: 17844 RVA: 0x000A8948 File Offset: 0x000A6B48
		public new static CT_CellMergeTrackChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellMergeTrackChange ct_CellMergeTrackChange = new CT_CellMergeTrackChange();
			if (node.Attributes["w:vMerge"] != null)
			{
				ct_CellMergeTrackChange.vMerge = (ST_AnnotationVMerge)Enum.Parse(typeof(ST_AnnotationVMerge), node.Attributes["w:vMerge"].Value);
			}
			if (node.Attributes["w:vMergeOrig"] != null)
			{
				ct_CellMergeTrackChange.vMergeOrig = (ST_AnnotationVMerge)Enum.Parse(typeof(ST_AnnotationVMerge), node.Attributes["w:vMergeOrig"].Value);
			}
			ct_CellMergeTrackChange.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_CellMergeTrackChange.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_CellMergeTrackChange.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			return ct_CellMergeTrackChange;
		}

		// Token: 0x060045B5 RID: 17845 RVA: 0x000A8A34 File Offset: 0x000A6C34
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:vMerge", this.vMerge.ToString());
			XmlHelper.WriteAttribute(sw, "w:vMergeOrig", this.vMergeOrig.ToString());
			XmlHelper.WriteAttribute(sw, "w:author", base.author);
			XmlHelper.WriteAttribute(sw, "w:date", base.date);
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A6E RID: 6766
		// (get) Token: 0x060045B6 RID: 17846 RVA: 0x000A8AD7 File Offset: 0x000A6CD7
		// (set) Token: 0x060045B7 RID: 17847 RVA: 0x000A8ADF File Offset: 0x000A6CDF
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_AnnotationVMerge vMerge
		{
			get
			{
				return this.vMergeField;
			}
			set
			{
				this.vMergeField = value;
			}
		}

		// Token: 0x17001A6F RID: 6767
		// (get) Token: 0x060045B8 RID: 17848 RVA: 0x000A8AE8 File Offset: 0x000A6CE8
		// (set) Token: 0x060045B9 RID: 17849 RVA: 0x000A8AF0 File Offset: 0x000A6CF0
		[XmlIgnore]
		public bool vMergeSpecified
		{
			get
			{
				return this.vMergeFieldSpecified;
			}
			set
			{
				this.vMergeFieldSpecified = value;
			}
		}

		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x060045BA RID: 17850 RVA: 0x000A8AF9 File Offset: 0x000A6CF9
		// (set) Token: 0x060045BB RID: 17851 RVA: 0x000A8B01 File Offset: 0x000A6D01
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_AnnotationVMerge vMergeOrig
		{
			get
			{
				return this.vMergeOrigField;
			}
			set
			{
				this.vMergeOrigField = value;
			}
		}

		// Token: 0x17001A71 RID: 6769
		// (get) Token: 0x060045BC RID: 17852 RVA: 0x000A8B0A File Offset: 0x000A6D0A
		// (set) Token: 0x060045BD RID: 17853 RVA: 0x000A8B12 File Offset: 0x000A6D12
		[XmlIgnore]
		public bool vMergeOrigSpecified
		{
			get
			{
				return this.vMergeOrigFieldSpecified;
			}
			set
			{
				this.vMergeOrigFieldSpecified = value;
			}
		}

		// Token: 0x04002BD7 RID: 11223
		private ST_AnnotationVMerge vMergeField;

		// Token: 0x04002BD8 RID: 11224
		private bool vMergeFieldSpecified;

		// Token: 0x04002BD9 RID: 11225
		private ST_AnnotationVMerge vMergeOrigField;

		// Token: 0x04002BDA RID: 11226
		private bool vMergeOrigFieldSpecified;
	}
}
