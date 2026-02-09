using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000414 RID: 1044
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_NonVisualConnectorProperties
	{
		// Token: 0x06002883 RID: 10371 RVA: 0x0006D2A0 File Offset: 0x0006B4A0
		public static CT_NonVisualConnectorProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NonVisualConnectorProperties ct_NonVisualConnectorProperties = new CT_NonVisualConnectorProperties();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cxnSpLocks")
				{
					ct_NonVisualConnectorProperties.cxnSpLocks = CT_ConnectorLocking.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "stCxn")
				{
					ct_NonVisualConnectorProperties.stCxn = CT_Connection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "endCxn")
				{
					ct_NonVisualConnectorProperties.endCxn = CT_Connection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NonVisualConnectorProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NonVisualConnectorProperties;
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x0006D388 File Offset: 0x0006B588
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.cxnSpLocks != null)
			{
				this.cxnSpLocks.Write(sw, "cxnSpLocks");
			}
			if (this.stCxn != null)
			{
				this.stCxn.Write(sw, "stCxn");
			}
			if (this.endCxn != null)
			{
				this.endCxn.Write(sw, "endCxn");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06002886 RID: 10374 RVA: 0x0006D42E File Offset: 0x0006B62E
		// (set) Token: 0x06002887 RID: 10375 RVA: 0x0006D436 File Offset: 0x0006B636
		[XmlElement(Order = 0)]
		public CT_ConnectorLocking cxnSpLocks
		{
			get
			{
				return this.cxnSpLocksField;
			}
			set
			{
				this.cxnSpLocksField = value;
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06002888 RID: 10376 RVA: 0x0006D43F File Offset: 0x0006B63F
		// (set) Token: 0x06002889 RID: 10377 RVA: 0x0006D447 File Offset: 0x0006B647
		[XmlElement(Order = 1)]
		public CT_Connection stCxn
		{
			get
			{
				return this.stCxnField;
			}
			set
			{
				this.stCxnField = value;
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x0600288A RID: 10378 RVA: 0x0006D450 File Offset: 0x0006B650
		// (set) Token: 0x0600288B RID: 10379 RVA: 0x0006D458 File Offset: 0x0006B658
		[XmlElement(Order = 2)]
		public CT_Connection endCxn
		{
			get
			{
				return this.endCxnField;
			}
			set
			{
				this.endCxnField = value;
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x0600288C RID: 10380 RVA: 0x0006D461 File Offset: 0x0006B661
		// (set) Token: 0x0600288D RID: 10381 RVA: 0x0006D469 File Offset: 0x0006B669
		[XmlElement(Order = 3)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x04001A8D RID: 6797
		private CT_ConnectorLocking cxnSpLocksField;

		// Token: 0x04001A8E RID: 6798
		private CT_Connection stCxnField;

		// Token: 0x04001A8F RID: 6799
		private CT_Connection endCxnField;

		// Token: 0x04001A90 RID: 6800
		private CT_OfficeArtExtensionList extLstField;
	}
}
