using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000410 RID: 1040
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PictureLocking
	{
		// Token: 0x0600283B RID: 10299 RVA: 0x0006C794 File Offset: 0x0006A994
		public CT_PictureLocking()
		{
			this.noGrpField = false;
			this.noSelectField = false;
			this.noRotField = false;
			this.noChangeAspectField = false;
			this.noMoveField = false;
			this.noResizeField = false;
			this.noEditPointsField = false;
			this.noAdjustHandlesField = false;
			this.noChangeArrowheadsField = false;
			this.noChangeShapeTypeField = false;
			this.noCropField = false;
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x0006C7F4 File Offset: 0x0006A9F4
		public static CT_PictureLocking Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PictureLocking ct_PictureLocking = new CT_PictureLocking();
			ct_PictureLocking.noGrp = XmlHelper.ReadBool(node.Attributes["noGrp"]);
			ct_PictureLocking.noSelect = XmlHelper.ReadBool(node.Attributes["noSelect"]);
			ct_PictureLocking.noRot = XmlHelper.ReadBool(node.Attributes["noRot"]);
			ct_PictureLocking.noChangeAspect = XmlHelper.ReadBool(node.Attributes["noChangeAspect"]);
			ct_PictureLocking.noMove = XmlHelper.ReadBool(node.Attributes["noMove"]);
			ct_PictureLocking.noResize = XmlHelper.ReadBool(node.Attributes["noResize"]);
			ct_PictureLocking.noEditPoints = XmlHelper.ReadBool(node.Attributes["noEditPoints"]);
			ct_PictureLocking.noAdjustHandles = XmlHelper.ReadBool(node.Attributes["noAdjustHandles"]);
			ct_PictureLocking.noChangeArrowheads = XmlHelper.ReadBool(node.Attributes["noChangeArrowheads"]);
			ct_PictureLocking.noChangeShapeType = XmlHelper.ReadBool(node.Attributes["noChangeShapeType"]);
			ct_PictureLocking.noCrop = XmlHelper.ReadBool(node.Attributes["noCrop"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_PictureLocking.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PictureLocking;
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x0006C99C File Offset: 0x0006AB9C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			if (this.noGrp)
			{
				XmlHelper.WriteAttribute(sw, "noGrp", this.noGrp);
			}
			if (this.noSelect)
			{
				XmlHelper.WriteAttribute(sw, "noSelect", this.noSelect);
			}
			if (this.noRot)
			{
				XmlHelper.WriteAttribute(sw, "noRot", this.noRot);
			}
			if (this.noChangeAspect)
			{
				XmlHelper.WriteAttribute(sw, "noChangeAspect", this.noChangeAspect);
			}
			if (this.noMove)
			{
				XmlHelper.WriteAttribute(sw, "noMove", this.noMove);
			}
			if (this.noResize)
			{
				XmlHelper.WriteAttribute(sw, "noResize", this.noResize);
			}
			if (this.noEditPoints)
			{
				XmlHelper.WriteAttribute(sw, "noEditPoints", this.noEditPoints);
			}
			if (this.noAdjustHandles)
			{
				XmlHelper.WriteAttribute(sw, "noAdjustHandles", this.noAdjustHandles);
			}
			if (this.noChangeArrowheads)
			{
				XmlHelper.WriteAttribute(sw, "noChangeArrowheads", this.noChangeArrowheads);
			}
			if (this.noChangeShapeType)
			{
				XmlHelper.WriteAttribute(sw, "noChangeShapeType", this.noChangeShapeType);
			}
			if (this.noCrop)
			{
				XmlHelper.WriteAttribute(sw, "noCrop", this.noCrop);
			}
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x0600283E RID: 10302 RVA: 0x0006CB02 File Offset: 0x0006AD02
		// (set) Token: 0x0600283F RID: 10303 RVA: 0x0006CB0A File Offset: 0x0006AD0A
		[XmlElement(Order = 0)]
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

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x0006CB13 File Offset: 0x0006AD13
		// (set) Token: 0x06002841 RID: 10305 RVA: 0x0006CB1B File Offset: 0x0006AD1B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noGrp
		{
			get
			{
				return this.noGrpField;
			}
			set
			{
				this.noGrpField = value;
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x0006CB24 File Offset: 0x0006AD24
		// (set) Token: 0x06002843 RID: 10307 RVA: 0x0006CB2C File Offset: 0x0006AD2C
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noSelect
		{
			get
			{
				return this.noSelectField;
			}
			set
			{
				this.noSelectField = value;
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x0006CB35 File Offset: 0x0006AD35
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x0006CB3D File Offset: 0x0006AD3D
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noRot
		{
			get
			{
				return this.noRotField;
			}
			set
			{
				this.noRotField = value;
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x0006CB46 File Offset: 0x0006AD46
		// (set) Token: 0x06002847 RID: 10311 RVA: 0x0006CB4E File Offset: 0x0006AD4E
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noChangeAspect
		{
			get
			{
				return this.noChangeAspectField;
			}
			set
			{
				this.noChangeAspectField = value;
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x0006CB57 File Offset: 0x0006AD57
		// (set) Token: 0x06002849 RID: 10313 RVA: 0x0006CB5F File Offset: 0x0006AD5F
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noMove
		{
			get
			{
				return this.noMoveField;
			}
			set
			{
				this.noMoveField = value;
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x0006CB68 File Offset: 0x0006AD68
		// (set) Token: 0x0600284B RID: 10315 RVA: 0x0006CB70 File Offset: 0x0006AD70
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noResize
		{
			get
			{
				return this.noResizeField;
			}
			set
			{
				this.noResizeField = value;
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x0006CB79 File Offset: 0x0006AD79
		// (set) Token: 0x0600284D RID: 10317 RVA: 0x0006CB81 File Offset: 0x0006AD81
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noEditPoints
		{
			get
			{
				return this.noEditPointsField;
			}
			set
			{
				this.noEditPointsField = value;
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x0006CB8A File Offset: 0x0006AD8A
		// (set) Token: 0x0600284F RID: 10319 RVA: 0x0006CB92 File Offset: 0x0006AD92
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noAdjustHandles
		{
			get
			{
				return this.noAdjustHandlesField;
			}
			set
			{
				this.noAdjustHandlesField = value;
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x0006CB9B File Offset: 0x0006AD9B
		// (set) Token: 0x06002851 RID: 10321 RVA: 0x0006CBA3 File Offset: 0x0006ADA3
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noChangeArrowheads
		{
			get
			{
				return this.noChangeArrowheadsField;
			}
			set
			{
				this.noChangeArrowheadsField = value;
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06002852 RID: 10322 RVA: 0x0006CBAC File Offset: 0x0006ADAC
		// (set) Token: 0x06002853 RID: 10323 RVA: 0x0006CBB4 File Offset: 0x0006ADB4
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noChangeShapeType
		{
			get
			{
				return this.noChangeShapeTypeField;
			}
			set
			{
				this.noChangeShapeTypeField = value;
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06002854 RID: 10324 RVA: 0x0006CBBD File Offset: 0x0006ADBD
		// (set) Token: 0x06002855 RID: 10325 RVA: 0x0006CBC5 File Offset: 0x0006ADC5
		[DefaultValue(false)]
		[XmlAttribute]
		public bool noCrop
		{
			get
			{
				return this.noCropField;
			}
			set
			{
				this.noCropField = value;
			}
		}

		// Token: 0x04001A70 RID: 6768
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001A71 RID: 6769
		private bool noGrpField;

		// Token: 0x04001A72 RID: 6770
		private bool noSelectField;

		// Token: 0x04001A73 RID: 6771
		private bool noRotField;

		// Token: 0x04001A74 RID: 6772
		private bool noChangeAspectField;

		// Token: 0x04001A75 RID: 6773
		private bool noMoveField;

		// Token: 0x04001A76 RID: 6774
		private bool noResizeField;

		// Token: 0x04001A77 RID: 6775
		private bool noEditPointsField;

		// Token: 0x04001A78 RID: 6776
		private bool noAdjustHandlesField;

		// Token: 0x04001A79 RID: 6777
		private bool noChangeArrowheadsField;

		// Token: 0x04001A7A RID: 6778
		private bool noChangeShapeTypeField;

		// Token: 0x04001A7B RID: 6779
		private bool noCropField;
	}
}
