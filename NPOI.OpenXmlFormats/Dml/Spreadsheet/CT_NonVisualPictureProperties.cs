using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200041F RID: 1055
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_NonVisualPictureProperties
	{
		// Token: 0x06002942 RID: 10562 RVA: 0x0006EF4C File Offset: 0x0006D14C
		public static CT_NonVisualPictureProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NonVisualPictureProperties ct_NonVisualPictureProperties = new CT_NonVisualPictureProperties();
			ct_NonVisualPictureProperties.preferRelativeResize = XmlHelper.ReadBool(node.Attributes["preferRelativeResize"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "picLocks")
				{
					ct_NonVisualPictureProperties.picLocks = CT_PictureLocking.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NonVisualPictureProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NonVisualPictureProperties;
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x0006F008 File Offset: 0x0006D208
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			if (!this.preferRelativeResize)
			{
				XmlHelper.WriteAttribute(sw, "preferRelativeResize", this.preferRelativeResize);
			}
			sw.Write(">");
			if (this.picLocks != null)
			{
				this.picLocks.Write(sw, "picLocks");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x0006F09C File Offset: 0x0006D29C
		public CT_PictureLocking AddNewPicLocks()
		{
			this.picLocksField = new CT_PictureLocking();
			return this.picLocksField;
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06002946 RID: 10566 RVA: 0x0006F0AF File Offset: 0x0006D2AF
		// (set) Token: 0x06002947 RID: 10567 RVA: 0x0006F0B7 File Offset: 0x0006D2B7
		[XmlElement(Order = 0)]
		public CT_PictureLocking picLocks
		{
			get
			{
				return this.picLocksField;
			}
			set
			{
				this.picLocksField = value;
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06002948 RID: 10568 RVA: 0x0006F0C0 File Offset: 0x0006D2C0
		// (set) Token: 0x06002949 RID: 10569 RVA: 0x0006F0C8 File Offset: 0x0006D2C8
		[XmlElement(Order = 1)]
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

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x0600294A RID: 10570 RVA: 0x0006F0D1 File Offset: 0x0006D2D1
		// (set) Token: 0x0600294B RID: 10571 RVA: 0x0006F0D9 File Offset: 0x0006D2D9
		[XmlAttribute]
		public bool preferRelativeResize
		{
			get
			{
				return this.preferRelativeResizeField;
			}
			set
			{
				this.preferRelativeResizeField = value;
			}
		}

		// Token: 0x04001AD4 RID: 6868
		private CT_PictureLocking picLocksField;

		// Token: 0x04001AD5 RID: 6869
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001AD6 RID: 6870
		private bool preferRelativeResizeField = true;
	}
}
