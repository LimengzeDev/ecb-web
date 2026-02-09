using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000418 RID: 1048
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ShapeLocking
	{
		// Token: 0x060028A6 RID: 10406 RVA: 0x0006D87C File Offset: 0x0006BA7C
		public static CT_ShapeLocking Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ShapeLocking ct_ShapeLocking = new CT_ShapeLocking();
			ct_ShapeLocking.noGrp = XmlHelper.ReadBool(node.Attributes["noGrp"]);
			ct_ShapeLocking.noSelect = XmlHelper.ReadBool(node.Attributes["noSelect"]);
			ct_ShapeLocking.noRot = XmlHelper.ReadBool(node.Attributes["noRot"]);
			ct_ShapeLocking.noChangeAspect = XmlHelper.ReadBool(node.Attributes["noChangeAspect"]);
			ct_ShapeLocking.noMove = XmlHelper.ReadBool(node.Attributes["noMove"]);
			ct_ShapeLocking.noResize = XmlHelper.ReadBool(node.Attributes["noResize"]);
			ct_ShapeLocking.noEditPoints = XmlHelper.ReadBool(node.Attributes["noEditPoints"]);
			ct_ShapeLocking.noAdjustHandles = XmlHelper.ReadBool(node.Attributes["noAdjustHandles"]);
			ct_ShapeLocking.noChangeArrowheads = XmlHelper.ReadBool(node.Attributes["noChangeArrowheads"]);
			ct_ShapeLocking.noChangeShapeType = XmlHelper.ReadBool(node.Attributes["noChangeShapeType"]);
			ct_ShapeLocking.noTextEdit = XmlHelper.ReadBool(node.Attributes["noTextEdit"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_ShapeLocking.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ShapeLocking;
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x0006DA24 File Offset: 0x0006BC24
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "noGrp", this.noGrp, false);
			XmlHelper.WriteAttribute(sw, "noSelect", this.noSelect, false);
			XmlHelper.WriteAttribute(sw, "noRot", this.noRot, false);
			XmlHelper.WriteAttribute(sw, "noChangeAspect", this.noChangeAspect, false);
			XmlHelper.WriteAttribute(sw, "noMove", this.noMove, false);
			XmlHelper.WriteAttribute(sw, "noResize", this.noResize, false);
			XmlHelper.WriteAttribute(sw, "noEditPoints", this.noEditPoints, false);
			XmlHelper.WriteAttribute(sw, "noAdjustHandles", this.noAdjustHandles, false);
			XmlHelper.WriteAttribute(sw, "noChangeArrowheads", this.noChangeArrowheads, false);
			XmlHelper.WriteAttribute(sw, "noChangeShapeType", this.noChangeShapeType, false);
			XmlHelper.WriteAttribute(sw, "noTextEdit", this.noTextEdit, false);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x0006DB40 File Offset: 0x0006BD40
		public CT_ShapeLocking()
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
			this.noTextEditField = false;
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x060028A9 RID: 10409 RVA: 0x0006DBA0 File Offset: 0x0006BDA0
		// (set) Token: 0x060028AA RID: 10410 RVA: 0x0006DBA8 File Offset: 0x0006BDA8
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

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x060028AB RID: 10411 RVA: 0x0006DBB1 File Offset: 0x0006BDB1
		// (set) Token: 0x060028AC RID: 10412 RVA: 0x0006DBB9 File Offset: 0x0006BDB9
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x060028AD RID: 10413 RVA: 0x0006DBC2 File Offset: 0x0006BDC2
		// (set) Token: 0x060028AE RID: 10414 RVA: 0x0006DBCA File Offset: 0x0006BDCA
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

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x060028AF RID: 10415 RVA: 0x0006DBD3 File Offset: 0x0006BDD3
		// (set) Token: 0x060028B0 RID: 10416 RVA: 0x0006DBDB File Offset: 0x0006BDDB
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x060028B1 RID: 10417 RVA: 0x0006DBE4 File Offset: 0x0006BDE4
		// (set) Token: 0x060028B2 RID: 10418 RVA: 0x0006DBEC File Offset: 0x0006BDEC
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

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x060028B3 RID: 10419 RVA: 0x0006DBF5 File Offset: 0x0006BDF5
		// (set) Token: 0x060028B4 RID: 10420 RVA: 0x0006DBFD File Offset: 0x0006BDFD
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x060028B5 RID: 10421 RVA: 0x0006DC06 File Offset: 0x0006BE06
		// (set) Token: 0x060028B6 RID: 10422 RVA: 0x0006DC0E File Offset: 0x0006BE0E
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

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x060028B7 RID: 10423 RVA: 0x0006DC17 File Offset: 0x0006BE17
		// (set) Token: 0x060028B8 RID: 10424 RVA: 0x0006DC1F File Offset: 0x0006BE1F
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

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x060028B9 RID: 10425 RVA: 0x0006DC28 File Offset: 0x0006BE28
		// (set) Token: 0x060028BA RID: 10426 RVA: 0x0006DC30 File Offset: 0x0006BE30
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

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x060028BB RID: 10427 RVA: 0x0006DC39 File Offset: 0x0006BE39
		// (set) Token: 0x060028BC RID: 10428 RVA: 0x0006DC41 File Offset: 0x0006BE41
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

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x060028BD RID: 10429 RVA: 0x0006DC4A File Offset: 0x0006BE4A
		// (set) Token: 0x060028BE RID: 10430 RVA: 0x0006DC52 File Offset: 0x0006BE52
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

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x060028BF RID: 10431 RVA: 0x0006DC5B File Offset: 0x0006BE5B
		// (set) Token: 0x060028C0 RID: 10432 RVA: 0x0006DC63 File Offset: 0x0006BE63
		[XmlAttribute]
		[DefaultValue(false)]
		public bool noTextEdit
		{
			get
			{
				return this.noTextEditField;
			}
			set
			{
				this.noTextEditField = value;
			}
		}

		// Token: 0x04001A98 RID: 6808
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001A99 RID: 6809
		private bool noGrpField;

		// Token: 0x04001A9A RID: 6810
		private bool noSelectField;

		// Token: 0x04001A9B RID: 6811
		private bool noRotField;

		// Token: 0x04001A9C RID: 6812
		private bool noChangeAspectField;

		// Token: 0x04001A9D RID: 6813
		private bool noMoveField;

		// Token: 0x04001A9E RID: 6814
		private bool noResizeField;

		// Token: 0x04001A9F RID: 6815
		private bool noEditPointsField;

		// Token: 0x04001AA0 RID: 6816
		private bool noAdjustHandlesField;

		// Token: 0x04001AA1 RID: 6817
		private bool noChangeArrowheadsField;

		// Token: 0x04001AA2 RID: 6818
		private bool noChangeShapeTypeField;

		// Token: 0x04001AA3 RID: 6819
		private bool noTextEditField;
	}
}
