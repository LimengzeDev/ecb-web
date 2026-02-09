using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000341 RID: 833
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SdtDate
	{
		// Token: 0x060022B2 RID: 8882 RVA: 0x00059958 File Offset: 0x00057B58
		public static CT_SdtDate Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtDate ct_SdtDate = new CT_SdtDate();
			ct_SdtDate.fullDateField = XmlHelper.ReadString(node.Attributes["w.fullDate"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dateFormat")
				{
					ct_SdtDate.dateFormat = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lid")
				{
					ct_SdtDate.lid = CT_Lang.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "storeMappedDataAs")
				{
					ct_SdtDate.storeMappedDataAs = CT_SdtDateMappingType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "calendar")
				{
					ct_SdtDate.calendar = CT_CalendarType.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SdtDate;
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x00059A5C File Offset: 0x00057C5C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:fullDate", this.fullDateField);
			sw.Write(">");
			if (this.dateFormat != null)
			{
				this.dateFormat.Write(sw, "dateFormat");
			}
			if (this.lid != null)
			{
				this.lid.Write(sw, "lid");
			}
			if (this.storeMappedDataAs != null)
			{
				this.storeMappedDataAs.Write(sw, "storeMappedDataAs");
			}
			if (this.calendar != null)
			{
				this.calendar.Write(sw, "calendar");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x060022B4 RID: 8884 RVA: 0x00059B0B File Offset: 0x00057D0B
		// (set) Token: 0x060022B5 RID: 8885 RVA: 0x00059B13 File Offset: 0x00057D13
		[XmlElement(Order = 0)]
		public CT_String dateFormat
		{
			get
			{
				return this.dateFormatField;
			}
			set
			{
				this.dateFormatField = value;
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x060022B6 RID: 8886 RVA: 0x00059B1C File Offset: 0x00057D1C
		// (set) Token: 0x060022B7 RID: 8887 RVA: 0x00059B24 File Offset: 0x00057D24
		[XmlElement(Order = 1)]
		public CT_Lang lid
		{
			get
			{
				return this.lidField;
			}
			set
			{
				this.lidField = value;
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x060022B8 RID: 8888 RVA: 0x00059B2D File Offset: 0x00057D2D
		// (set) Token: 0x060022B9 RID: 8889 RVA: 0x00059B35 File Offset: 0x00057D35
		[XmlElement(Order = 2)]
		public CT_SdtDateMappingType storeMappedDataAs
		{
			get
			{
				return this.storeMappedDataAsField;
			}
			set
			{
				this.storeMappedDataAsField = value;
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x060022BA RID: 8890 RVA: 0x00059B3E File Offset: 0x00057D3E
		// (set) Token: 0x060022BB RID: 8891 RVA: 0x00059B46 File Offset: 0x00057D46
		[XmlElement(Order = 3)]
		public CT_CalendarType calendar
		{
			get
			{
				return this.calendarField;
			}
			set
			{
				this.calendarField = value;
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x060022BC RID: 8892 RVA: 0x00059B4F File Offset: 0x00057D4F
		// (set) Token: 0x060022BD RID: 8893 RVA: 0x00059B57 File Offset: 0x00057D57
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string fullDate
		{
			get
			{
				return this.fullDateField;
			}
			set
			{
				this.fullDateField = value;
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x060022BE RID: 8894 RVA: 0x00059B60 File Offset: 0x00057D60
		// (set) Token: 0x060022BF RID: 8895 RVA: 0x00059B68 File Offset: 0x00057D68
		[XmlIgnore]
		public bool fullDateSpecified
		{
			get
			{
				return this.fullDateFieldSpecified;
			}
			set
			{
				this.fullDateFieldSpecified = value;
			}
		}

		// Token: 0x04001387 RID: 4999
		private CT_String dateFormatField;

		// Token: 0x04001388 RID: 5000
		private CT_Lang lidField;

		// Token: 0x04001389 RID: 5001
		private CT_SdtDateMappingType storeMappedDataAsField;

		// Token: 0x0400138A RID: 5002
		private CT_CalendarType calendarField;

		// Token: 0x0400138B RID: 5003
		private string fullDateField;

		// Token: 0x0400138C RID: 5004
		private bool fullDateFieldSpecified;
	}
}
