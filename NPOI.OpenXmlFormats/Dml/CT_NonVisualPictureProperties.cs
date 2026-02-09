using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000415 RID: 1045
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_NonVisualPictureProperties
	{
		// Token: 0x0600288E RID: 10382 RVA: 0x0006D474 File Offset: 0x0006B674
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

		// Token: 0x0600288F RID: 10383 RVA: 0x0006D530 File Offset: 0x0006B730
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<pic:{0}", nodeName));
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
			sw.Write(string.Format("</pic:{0}>", nodeName));
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x0006D5C4 File Offset: 0x0006B7C4
		public CT_PictureLocking AddNewPicLocks()
		{
			this.picLocksField = new CT_PictureLocking();
			return this.picLocksField;
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x0006D5D7 File Offset: 0x0006B7D7
		// (set) Token: 0x06002893 RID: 10387 RVA: 0x0006D5DF File Offset: 0x0006B7DF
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

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06002894 RID: 10388 RVA: 0x0006D5E8 File Offset: 0x0006B7E8
		// (set) Token: 0x06002895 RID: 10389 RVA: 0x0006D5F0 File Offset: 0x0006B7F0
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

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x0006D5F9 File Offset: 0x0006B7F9
		// (set) Token: 0x06002897 RID: 10391 RVA: 0x0006D601 File Offset: 0x0006B801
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

		// Token: 0x04001A91 RID: 6801
		private CT_PictureLocking picLocksField;

		// Token: 0x04001A92 RID: 6802
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001A93 RID: 6803
		private bool preferRelativeResizeField = true;
	}
}
