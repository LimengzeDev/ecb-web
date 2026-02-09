using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200063A RID: 1594
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_OdsoFieldMapData
	{
		// Token: 0x060042BB RID: 17083 RVA: 0x0009F200 File Offset: 0x0009D400
		public static CT_OdsoFieldMapData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OdsoFieldMapData ct_OdsoFieldMapData = new CT_OdsoFieldMapData();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "type")
				{
					ct_OdsoFieldMapData.type = CT_MailMergeOdsoFMDFieldType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "name")
				{
					ct_OdsoFieldMapData.name = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mappedName")
				{
					ct_OdsoFieldMapData.mappedName = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "column")
				{
					ct_OdsoFieldMapData.column = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lid")
				{
					ct_OdsoFieldMapData.lid = CT_Lang.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dynamicAddress")
				{
					ct_OdsoFieldMapData.dynamicAddress = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_OdsoFieldMapData;
		}

		// Token: 0x060042BC RID: 17084 RVA: 0x0009F330 File Offset: 0x0009D530
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.type != null)
			{
				this.type.Write(sw, "type");
			}
			if (this.name != null)
			{
				this.name.Write(sw, "name");
			}
			if (this.mappedName != null)
			{
				this.mappedName.Write(sw, "mappedName");
			}
			if (this.column != null)
			{
				this.column.Write(sw, "column");
			}
			if (this.lid != null)
			{
				this.lid.Write(sw, "lid");
			}
			if (this.dynamicAddress != null)
			{
				this.dynamicAddress.Write(sw, "dynamicAddress");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x1700195A RID: 6490
		// (get) Token: 0x060042BE RID: 17086 RVA: 0x0009F408 File Offset: 0x0009D608
		// (set) Token: 0x060042BF RID: 17087 RVA: 0x0009F410 File Offset: 0x0009D610
		[XmlElement(Order = 0)]
		public CT_MailMergeOdsoFMDFieldType type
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

		// Token: 0x1700195B RID: 6491
		// (get) Token: 0x060042C0 RID: 17088 RVA: 0x0009F419 File Offset: 0x0009D619
		// (set) Token: 0x060042C1 RID: 17089 RVA: 0x0009F421 File Offset: 0x0009D621
		[XmlElement(Order = 1)]
		public CT_String name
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

		// Token: 0x1700195C RID: 6492
		// (get) Token: 0x060042C2 RID: 17090 RVA: 0x0009F42A File Offset: 0x0009D62A
		// (set) Token: 0x060042C3 RID: 17091 RVA: 0x0009F432 File Offset: 0x0009D632
		[XmlElement(Order = 2)]
		public CT_String mappedName
		{
			get
			{
				return this.mappedNameField;
			}
			set
			{
				this.mappedNameField = value;
			}
		}

		// Token: 0x1700195D RID: 6493
		// (get) Token: 0x060042C4 RID: 17092 RVA: 0x0009F43B File Offset: 0x0009D63B
		// (set) Token: 0x060042C5 RID: 17093 RVA: 0x0009F443 File Offset: 0x0009D643
		[XmlElement(Order = 3)]
		public CT_DecimalNumber column
		{
			get
			{
				return this.columnField;
			}
			set
			{
				this.columnField = value;
			}
		}

		// Token: 0x1700195E RID: 6494
		// (get) Token: 0x060042C6 RID: 17094 RVA: 0x0009F44C File Offset: 0x0009D64C
		// (set) Token: 0x060042C7 RID: 17095 RVA: 0x0009F454 File Offset: 0x0009D654
		[XmlElement(Order = 4)]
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

		// Token: 0x1700195F RID: 6495
		// (get) Token: 0x060042C8 RID: 17096 RVA: 0x0009F45D File Offset: 0x0009D65D
		// (set) Token: 0x060042C9 RID: 17097 RVA: 0x0009F465 File Offset: 0x0009D665
		[XmlElement(Order = 5)]
		public CT_OnOff dynamicAddress
		{
			get
			{
				return this.dynamicAddressField;
			}
			set
			{
				this.dynamicAddressField = value;
			}
		}

		// Token: 0x04002A5C RID: 10844
		private CT_MailMergeOdsoFMDFieldType typeField;

		// Token: 0x04002A5D RID: 10845
		private CT_String nameField;

		// Token: 0x04002A5E RID: 10846
		private CT_String mappedNameField;

		// Token: 0x04002A5F RID: 10847
		private CT_DecimalNumber columnField;

		// Token: 0x04002A60 RID: 10848
		private CT_Lang lidField;

		// Token: 0x04002A61 RID: 10849
		private CT_OnOff dynamicAddressField;
	}
}
