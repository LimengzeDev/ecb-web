using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000630 RID: 1584
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_MailMerge
	{
		// Token: 0x06004271 RID: 17009 RVA: 0x0009E5A0 File Offset: 0x0009C7A0
		public static CT_MailMerge Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MailMerge ct_MailMerge = new CT_MailMerge();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "mainDocumentType")
				{
					ct_MailMerge.mainDocumentType = CT_MailMergeDocType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "linkToQuery")
				{
					ct_MailMerge.linkToQuery = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dataType")
				{
					ct_MailMerge.dataType = CT_MailMergeDataType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "connectString")
				{
					ct_MailMerge.connectString = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "query")
				{
					ct_MailMerge.query = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dataSource")
				{
					ct_MailMerge.dataSource = CT_Rel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "headerSource")
				{
					ct_MailMerge.headerSource = CT_Rel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "doNotSuppressBlankLines")
				{
					ct_MailMerge.doNotSuppressBlankLines = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "destination")
				{
					ct_MailMerge.destination = CT_MailMergeDest.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "addressFieldName")
				{
					ct_MailMerge.addressFieldName = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mailSubject")
				{
					ct_MailMerge.mailSubject = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mailAsAttachment")
				{
					ct_MailMerge.mailAsAttachment = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "viewMergedData")
				{
					ct_MailMerge.viewMergedData = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "activeRecord")
				{
					ct_MailMerge.activeRecord = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "checkErrors")
				{
					ct_MailMerge.checkErrors = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "odso")
				{
					ct_MailMerge.odso = CT_Odso.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_MailMerge;
		}

		// Token: 0x06004272 RID: 17010 RVA: 0x0009E844 File Offset: 0x0009CA44
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.mainDocumentType != null)
			{
				this.mainDocumentType.Write(sw, "mainDocumentType");
			}
			if (this.linkToQuery != null)
			{
				this.linkToQuery.Write(sw, "linkToQuery");
			}
			if (this.dataType != null)
			{
				this.dataType.Write(sw, "dataType");
			}
			if (this.connectString != null)
			{
				this.connectString.Write(sw, "connectString");
			}
			if (this.query != null)
			{
				this.query.Write(sw, "query");
			}
			if (this.dataSource != null)
			{
				this.dataSource.Write(sw, "dataSource");
			}
			if (this.headerSource != null)
			{
				this.headerSource.Write(sw, "headerSource");
			}
			if (this.doNotSuppressBlankLines != null)
			{
				this.doNotSuppressBlankLines.Write(sw, "doNotSuppressBlankLines");
			}
			if (this.destination != null)
			{
				this.destination.Write(sw, "destination");
			}
			if (this.addressFieldName != null)
			{
				this.addressFieldName.Write(sw, "addressFieldName");
			}
			if (this.mailSubject != null)
			{
				this.mailSubject.Write(sw, "mailSubject");
			}
			if (this.mailAsAttachment != null)
			{
				this.mailAsAttachment.Write(sw, "mailAsAttachment");
			}
			if (this.viewMergedData != null)
			{
				this.viewMergedData.Write(sw, "viewMergedData");
			}
			if (this.activeRecord != null)
			{
				this.activeRecord.Write(sw, "activeRecord");
			}
			if (this.checkErrors != null)
			{
				this.checkErrors.Write(sw, "checkErrors");
			}
			if (this.odso != null)
			{
				this.odso.Write(sw, "odso");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700193E RID: 6462
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x0009EA16 File Offset: 0x0009CC16
		// (set) Token: 0x06004275 RID: 17013 RVA: 0x0009EA1E File Offset: 0x0009CC1E
		[XmlElement(Order = 0)]
		public CT_MailMergeDocType mainDocumentType
		{
			get
			{
				return this.mainDocumentTypeField;
			}
			set
			{
				this.mainDocumentTypeField = value;
			}
		}

		// Token: 0x1700193F RID: 6463
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x0009EA27 File Offset: 0x0009CC27
		// (set) Token: 0x06004277 RID: 17015 RVA: 0x0009EA2F File Offset: 0x0009CC2F
		[XmlElement(Order = 1)]
		public CT_OnOff linkToQuery
		{
			get
			{
				return this.linkToQueryField;
			}
			set
			{
				this.linkToQueryField = value;
			}
		}

		// Token: 0x17001940 RID: 6464
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x0009EA38 File Offset: 0x0009CC38
		// (set) Token: 0x06004279 RID: 17017 RVA: 0x0009EA40 File Offset: 0x0009CC40
		[XmlElement(Order = 2)]
		public CT_MailMergeDataType dataType
		{
			get
			{
				return this.dataTypeField;
			}
			set
			{
				this.dataTypeField = value;
			}
		}

		// Token: 0x17001941 RID: 6465
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x0009EA49 File Offset: 0x0009CC49
		// (set) Token: 0x0600427B RID: 17019 RVA: 0x0009EA51 File Offset: 0x0009CC51
		[XmlElement(Order = 3)]
		public CT_String connectString
		{
			get
			{
				return this.connectStringField;
			}
			set
			{
				this.connectStringField = value;
			}
		}

		// Token: 0x17001942 RID: 6466
		// (get) Token: 0x0600427C RID: 17020 RVA: 0x0009EA5A File Offset: 0x0009CC5A
		// (set) Token: 0x0600427D RID: 17021 RVA: 0x0009EA62 File Offset: 0x0009CC62
		[XmlElement(Order = 4)]
		public CT_String query
		{
			get
			{
				return this.queryField;
			}
			set
			{
				this.queryField = value;
			}
		}

		// Token: 0x17001943 RID: 6467
		// (get) Token: 0x0600427E RID: 17022 RVA: 0x0009EA6B File Offset: 0x0009CC6B
		// (set) Token: 0x0600427F RID: 17023 RVA: 0x0009EA73 File Offset: 0x0009CC73
		[XmlElement(Order = 5)]
		public CT_Rel dataSource
		{
			get
			{
				return this.dataSourceField;
			}
			set
			{
				this.dataSourceField = value;
			}
		}

		// Token: 0x17001944 RID: 6468
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x0009EA7C File Offset: 0x0009CC7C
		// (set) Token: 0x06004281 RID: 17025 RVA: 0x0009EA84 File Offset: 0x0009CC84
		[XmlElement(Order = 6)]
		public CT_Rel headerSource
		{
			get
			{
				return this.headerSourceField;
			}
			set
			{
				this.headerSourceField = value;
			}
		}

		// Token: 0x17001945 RID: 6469
		// (get) Token: 0x06004282 RID: 17026 RVA: 0x0009EA8D File Offset: 0x0009CC8D
		// (set) Token: 0x06004283 RID: 17027 RVA: 0x0009EA95 File Offset: 0x0009CC95
		[XmlElement(Order = 7)]
		public CT_OnOff doNotSuppressBlankLines
		{
			get
			{
				return this.doNotSuppressBlankLinesField;
			}
			set
			{
				this.doNotSuppressBlankLinesField = value;
			}
		}

		// Token: 0x17001946 RID: 6470
		// (get) Token: 0x06004284 RID: 17028 RVA: 0x0009EA9E File Offset: 0x0009CC9E
		// (set) Token: 0x06004285 RID: 17029 RVA: 0x0009EAA6 File Offset: 0x0009CCA6
		[XmlElement(Order = 8)]
		public CT_MailMergeDest destination
		{
			get
			{
				return this.destinationField;
			}
			set
			{
				this.destinationField = value;
			}
		}

		// Token: 0x17001947 RID: 6471
		// (get) Token: 0x06004286 RID: 17030 RVA: 0x0009EAAF File Offset: 0x0009CCAF
		// (set) Token: 0x06004287 RID: 17031 RVA: 0x0009EAB7 File Offset: 0x0009CCB7
		[XmlElement(Order = 9)]
		public CT_String addressFieldName
		{
			get
			{
				return this.addressFieldNameField;
			}
			set
			{
				this.addressFieldNameField = value;
			}
		}

		// Token: 0x17001948 RID: 6472
		// (get) Token: 0x06004288 RID: 17032 RVA: 0x0009EAC0 File Offset: 0x0009CCC0
		// (set) Token: 0x06004289 RID: 17033 RVA: 0x0009EAC8 File Offset: 0x0009CCC8
		[XmlElement(Order = 10)]
		public CT_String mailSubject
		{
			get
			{
				return this.mailSubjectField;
			}
			set
			{
				this.mailSubjectField = value;
			}
		}

		// Token: 0x17001949 RID: 6473
		// (get) Token: 0x0600428A RID: 17034 RVA: 0x0009EAD1 File Offset: 0x0009CCD1
		// (set) Token: 0x0600428B RID: 17035 RVA: 0x0009EAD9 File Offset: 0x0009CCD9
		[XmlElement(Order = 11)]
		public CT_OnOff mailAsAttachment
		{
			get
			{
				return this.mailAsAttachmentField;
			}
			set
			{
				this.mailAsAttachmentField = value;
			}
		}

		// Token: 0x1700194A RID: 6474
		// (get) Token: 0x0600428C RID: 17036 RVA: 0x0009EAE2 File Offset: 0x0009CCE2
		// (set) Token: 0x0600428D RID: 17037 RVA: 0x0009EAEA File Offset: 0x0009CCEA
		[XmlElement(Order = 12)]
		public CT_OnOff viewMergedData
		{
			get
			{
				return this.viewMergedDataField;
			}
			set
			{
				this.viewMergedDataField = value;
			}
		}

		// Token: 0x1700194B RID: 6475
		// (get) Token: 0x0600428E RID: 17038 RVA: 0x0009EAF3 File Offset: 0x0009CCF3
		// (set) Token: 0x0600428F RID: 17039 RVA: 0x0009EAFB File Offset: 0x0009CCFB
		[XmlElement(Order = 13)]
		public CT_DecimalNumber activeRecord
		{
			get
			{
				return this.activeRecordField;
			}
			set
			{
				this.activeRecordField = value;
			}
		}

		// Token: 0x1700194C RID: 6476
		// (get) Token: 0x06004290 RID: 17040 RVA: 0x0009EB04 File Offset: 0x0009CD04
		// (set) Token: 0x06004291 RID: 17041 RVA: 0x0009EB0C File Offset: 0x0009CD0C
		[XmlElement(Order = 14)]
		public CT_DecimalNumber checkErrors
		{
			get
			{
				return this.checkErrorsField;
			}
			set
			{
				this.checkErrorsField = value;
			}
		}

		// Token: 0x1700194D RID: 6477
		// (get) Token: 0x06004292 RID: 17042 RVA: 0x0009EB15 File Offset: 0x0009CD15
		// (set) Token: 0x06004293 RID: 17043 RVA: 0x0009EB1D File Offset: 0x0009CD1D
		[XmlElement(Order = 15)]
		public CT_Odso odso
		{
			get
			{
				return this.odsoField;
			}
			set
			{
				this.odsoField = value;
			}
		}

		// Token: 0x04002A23 RID: 10787
		private CT_MailMergeDocType mainDocumentTypeField;

		// Token: 0x04002A24 RID: 10788
		private CT_OnOff linkToQueryField;

		// Token: 0x04002A25 RID: 10789
		private CT_MailMergeDataType dataTypeField;

		// Token: 0x04002A26 RID: 10790
		private CT_String connectStringField;

		// Token: 0x04002A27 RID: 10791
		private CT_String queryField;

		// Token: 0x04002A28 RID: 10792
		private CT_Rel dataSourceField;

		// Token: 0x04002A29 RID: 10793
		private CT_Rel headerSourceField;

		// Token: 0x04002A2A RID: 10794
		private CT_OnOff doNotSuppressBlankLinesField;

		// Token: 0x04002A2B RID: 10795
		private CT_MailMergeDest destinationField;

		// Token: 0x04002A2C RID: 10796
		private CT_String addressFieldNameField;

		// Token: 0x04002A2D RID: 10797
		private CT_String mailSubjectField;

		// Token: 0x04002A2E RID: 10798
		private CT_OnOff mailAsAttachmentField;

		// Token: 0x04002A2F RID: 10799
		private CT_OnOff viewMergedDataField;

		// Token: 0x04002A30 RID: 10800
		private CT_DecimalNumber activeRecordField;

		// Token: 0x04002A31 RID: 10801
		private CT_DecimalNumber checkErrorsField;

		// Token: 0x04002A32 RID: 10802
		private CT_Odso odsoField;
	}
}
