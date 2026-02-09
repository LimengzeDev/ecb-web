using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200040F RID: 1039
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ConnectorLocking
	{
		// Token: 0x06002822 RID: 10274 RVA: 0x0006C3F4 File Offset: 0x0006A5F4
		public static CT_ConnectorLocking Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ConnectorLocking ct_ConnectorLocking = new CT_ConnectorLocking();
			ct_ConnectorLocking.noGrp = XmlHelper.ReadBool(node.Attributes["noGrp"]);
			ct_ConnectorLocking.noSelect = XmlHelper.ReadBool(node.Attributes["noSelect"]);
			ct_ConnectorLocking.noRot = XmlHelper.ReadBool(node.Attributes["noRot"]);
			ct_ConnectorLocking.noChangeAspect = XmlHelper.ReadBool(node.Attributes["noChangeAspect"]);
			ct_ConnectorLocking.noMove = XmlHelper.ReadBool(node.Attributes["noMove"]);
			ct_ConnectorLocking.noResize = XmlHelper.ReadBool(node.Attributes["noResize"]);
			ct_ConnectorLocking.noEditPoints = XmlHelper.ReadBool(node.Attributes["noEditPoints"]);
			ct_ConnectorLocking.noAdjustHandles = XmlHelper.ReadBool(node.Attributes["noAdjustHandles"]);
			ct_ConnectorLocking.noChangeArrowheads = XmlHelper.ReadBool(node.Attributes["noChangeArrowheads"]);
			ct_ConnectorLocking.noChangeShapeType = XmlHelper.ReadBool(node.Attributes["noChangeShapeType"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_ConnectorLocking.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ConnectorLocking;
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x0006C580 File Offset: 0x0006A780
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "noGrp", this.noGrp);
			XmlHelper.WriteAttribute(sw, "noSelect", this.noSelect);
			XmlHelper.WriteAttribute(sw, "noRot", this.noRot);
			XmlHelper.WriteAttribute(sw, "noChangeAspect", this.noChangeAspect);
			XmlHelper.WriteAttribute(sw, "noMove", this.noMove);
			XmlHelper.WriteAttribute(sw, "noResize", this.noResize);
			XmlHelper.WriteAttribute(sw, "noEditPoints", this.noEditPoints);
			XmlHelper.WriteAttribute(sw, "noAdjustHandles", this.noAdjustHandles);
			XmlHelper.WriteAttribute(sw, "noChangeArrowheads", this.noChangeArrowheads);
			XmlHelper.WriteAttribute(sw, "noChangeShapeType", this.noChangeShapeType);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x0006C680 File Offset: 0x0006A880
		public CT_ConnectorLocking()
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
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x0006C6D9 File Offset: 0x0006A8D9
		// (set) Token: 0x06002826 RID: 10278 RVA: 0x0006C6E1 File Offset: 0x0006A8E1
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

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x0006C6EA File Offset: 0x0006A8EA
		// (set) Token: 0x06002828 RID: 10280 RVA: 0x0006C6F2 File Offset: 0x0006A8F2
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

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x0006C6FB File Offset: 0x0006A8FB
		// (set) Token: 0x0600282A RID: 10282 RVA: 0x0006C703 File Offset: 0x0006A903
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x0600282B RID: 10283 RVA: 0x0006C70C File Offset: 0x0006A90C
		// (set) Token: 0x0600282C RID: 10284 RVA: 0x0006C714 File Offset: 0x0006A914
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

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x0600282D RID: 10285 RVA: 0x0006C71D File Offset: 0x0006A91D
		// (set) Token: 0x0600282E RID: 10286 RVA: 0x0006C725 File Offset: 0x0006A925
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x0600282F RID: 10287 RVA: 0x0006C72E File Offset: 0x0006A92E
		// (set) Token: 0x06002830 RID: 10288 RVA: 0x0006C736 File Offset: 0x0006A936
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

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x0006C73F File Offset: 0x0006A93F
		// (set) Token: 0x06002832 RID: 10290 RVA: 0x0006C747 File Offset: 0x0006A947
		[DefaultValue(false)]
		[XmlAttribute]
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

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06002833 RID: 10291 RVA: 0x0006C750 File Offset: 0x0006A950
		// (set) Token: 0x06002834 RID: 10292 RVA: 0x0006C758 File Offset: 0x0006A958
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

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06002835 RID: 10293 RVA: 0x0006C761 File Offset: 0x0006A961
		// (set) Token: 0x06002836 RID: 10294 RVA: 0x0006C769 File Offset: 0x0006A969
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

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06002837 RID: 10295 RVA: 0x0006C772 File Offset: 0x0006A972
		// (set) Token: 0x06002838 RID: 10296 RVA: 0x0006C77A File Offset: 0x0006A97A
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

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06002839 RID: 10297 RVA: 0x0006C783 File Offset: 0x0006A983
		// (set) Token: 0x0600283A RID: 10298 RVA: 0x0006C78B File Offset: 0x0006A98B
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x04001A65 RID: 6757
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001A66 RID: 6758
		private bool noGrpField;

		// Token: 0x04001A67 RID: 6759
		private bool noSelectField;

		// Token: 0x04001A68 RID: 6760
		private bool noRotField;

		// Token: 0x04001A69 RID: 6761
		private bool noChangeAspectField;

		// Token: 0x04001A6A RID: 6762
		private bool noMoveField;

		// Token: 0x04001A6B RID: 6763
		private bool noResizeField;

		// Token: 0x04001A6C RID: 6764
		private bool noEditPointsField;

		// Token: 0x04001A6D RID: 6765
		private bool noAdjustHandlesField;

		// Token: 0x04001A6E RID: 6766
		private bool noChangeArrowheadsField;

		// Token: 0x04001A6F RID: 6767
		private bool noChangeShapeTypeField;
	}
}
