using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200016E RID: 366
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_LineProperties
	{
		// Token: 0x06000E38 RID: 3640 RVA: 0x0001F61C File Offset: 0x0001D81C
		public static CT_LineProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LineProperties ct_LineProperties = new CT_LineProperties();
			ct_LineProperties.w = XmlHelper.ReadInt(node.Attributes["w"]);
			if (node.Attributes["cap"] != null)
			{
				ct_LineProperties.cap = (ST_LineCap)Enum.Parse(typeof(ST_LineCap), node.Attributes["cap"].Value);
			}
			if (node.Attributes["cmpd"] != null)
			{
				ct_LineProperties.cmpd = (ST_CompoundLine)Enum.Parse(typeof(ST_CompoundLine), node.Attributes["cmpd"].Value);
			}
			if (node.Attributes["algn"] != null)
			{
				ct_LineProperties.algn = (ST_PenAlignment)Enum.Parse(typeof(ST_PenAlignment), node.Attributes["algn"].Value);
			}
			ct_LineProperties.custDash = new List<CT_DashStop>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "noFill")
				{
					ct_LineProperties.noFill = new CT_NoFillProperties();
				}
				else if (xmlNode.LocalName == "solidFill")
				{
					ct_LineProperties.solidFill = CT_SolidColorFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gradFill")
				{
					ct_LineProperties.gradFill = CT_GradientFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pattFill")
				{
					ct_LineProperties.pattFill = CT_PatternFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstDash")
				{
					ct_LineProperties.prstDash = CT_PresetLineDashProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "round")
				{
					ct_LineProperties.round = new CT_LineJoinRound();
				}
				else if (xmlNode.LocalName == "bevel")
				{
					ct_LineProperties.bevel = new CT_LineJoinBevel();
				}
				else if (xmlNode.LocalName == "miter")
				{
					ct_LineProperties.miter = CT_LineJoinMiterProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "headEnd")
				{
					ct_LineProperties.headEnd = CT_LineEndProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tailEnd")
				{
					ct_LineProperties.tailEnd = CT_LineEndProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_LineProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "custDash")
				{
					ct_LineProperties.custDash.Add(CT_DashStop.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_LineProperties;
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0001F918 File Offset: 0x0001DB18
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w", this.w);
			if (this.cap != ST_LineCap.NONE)
			{
				XmlHelper.WriteAttribute(sw, "cap", this.cap.ToString());
			}
			if (this.cmpd != ST_CompoundLine.NONE)
			{
				XmlHelper.WriteAttribute(sw, "cmpd", this.cmpd.ToString());
			}
			if (this.algn != ST_PenAlignment.NONE)
			{
				XmlHelper.WriteAttribute(sw, "algn", this.algn.ToString());
			}
			sw.Write(">");
			if (this.noFill != null)
			{
				sw.Write("<a:noFill/>");
			}
			if (this.solidFill != null)
			{
				this.solidFill.Write(sw, "solidFill");
			}
			if (this.gradFill != null)
			{
				this.gradFill.Write(sw, "gradFill");
			}
			if (this.pattFill != null)
			{
				this.pattFill.Write(sw, "pattFill");
			}
			if (this.prstDash != null)
			{
				this.prstDash.Write(sw, "prstDash");
			}
			if (this.custDash != null)
			{
				foreach (CT_DashStop ct_DashStop in this.custDash)
				{
					ct_DashStop.Write(sw, "custDash");
				}
			}
			if (this.round != null)
			{
				sw.Write("<a:round/>");
			}
			if (this.bevel != null)
			{
				sw.Write("<a:bevel/>");
			}
			if (this.miter != null)
			{
				this.miter.Write(sw, "miter");
			}
			if (this.headEnd != null)
			{
				this.headEnd.Write(sw, "headEnd");
			}
			if (this.tailEnd != null)
			{
				this.tailEnd.Write(sw, "tailEnd");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0001FB28 File Offset: 0x0001DD28
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x0001FB30 File Offset: 0x0001DD30
		[XmlElement(Order = 0)]
		public CT_NoFillProperties noFill
		{
			get
			{
				return this.noFillField;
			}
			set
			{
				this.noFillField = value;
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0001FB39 File Offset: 0x0001DD39
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x0001FB41 File Offset: 0x0001DD41
		[XmlElement(Order = 1)]
		public CT_SolidColorFillProperties solidFill
		{
			get
			{
				return this.solidFillField;
			}
			set
			{
				this.solidFillField = value;
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x0001FB4A File Offset: 0x0001DD4A
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x0001FB52 File Offset: 0x0001DD52
		[XmlElement(Order = 2)]
		public CT_GradientFillProperties gradFill
		{
			get
			{
				return this.gradFillField;
			}
			set
			{
				this.gradFillField = value;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0001FB5B File Offset: 0x0001DD5B
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x0001FB63 File Offset: 0x0001DD63
		[XmlElement(Order = 3)]
		public CT_PatternFillProperties pattFill
		{
			get
			{
				return this.pattFillField;
			}
			set
			{
				this.pattFillField = value;
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x0001FB6C File Offset: 0x0001DD6C
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x0001FB74 File Offset: 0x0001DD74
		[XmlElement(Order = 4)]
		public CT_PresetLineDashProperties prstDash
		{
			get
			{
				return this.prstDashField;
			}
			set
			{
				this.prstDashField = value;
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0001FB7D File Offset: 0x0001DD7D
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x0001FB85 File Offset: 0x0001DD85
		[XmlElement(Order = 5)]
		public List<CT_DashStop> custDash
		{
			get
			{
				return this.custDashField;
			}
			set
			{
				this.custDashField = value;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x0001FB8E File Offset: 0x0001DD8E
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x0001FB96 File Offset: 0x0001DD96
		[XmlElement(Order = 6)]
		public CT_LineJoinRound round
		{
			get
			{
				return this.roundField;
			}
			set
			{
				this.roundField = value;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0001FB9F File Offset: 0x0001DD9F
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x0001FBA7 File Offset: 0x0001DDA7
		[XmlElement(Order = 7)]
		public CT_LineJoinBevel bevel
		{
			get
			{
				return this.bevelField;
			}
			set
			{
				this.bevelField = value;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0001FBB0 File Offset: 0x0001DDB0
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x0001FBB8 File Offset: 0x0001DDB8
		[XmlElement(Order = 8)]
		public CT_LineJoinMiterProperties miter
		{
			get
			{
				return this.miterField;
			}
			set
			{
				this.miterField = value;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0001FBC1 File Offset: 0x0001DDC1
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x0001FBC9 File Offset: 0x0001DDC9
		[XmlElement(Order = 9)]
		public CT_LineEndProperties headEnd
		{
			get
			{
				return this.headEndField;
			}
			set
			{
				this.headEndField = value;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0001FBD2 File Offset: 0x0001DDD2
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x0001FBDA File Offset: 0x0001DDDA
		[XmlElement(Order = 10)]
		public CT_LineEndProperties tailEnd
		{
			get
			{
				return this.tailEndField;
			}
			set
			{
				this.tailEndField = value;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0001FBE3 File Offset: 0x0001DDE3
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x0001FBEB File Offset: 0x0001DDEB
		[XmlElement(Order = 11)]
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

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0001FBF4 File Offset: 0x0001DDF4
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x0001FBFC File Offset: 0x0001DDFC
		[XmlAttribute]
		public int w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x0001FC05 File Offset: 0x0001DE05
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x0001FC0D File Offset: 0x0001DE0D
		[XmlIgnore]
		public bool wSpecified
		{
			get
			{
				return this.wFieldSpecified;
			}
			set
			{
				this.wFieldSpecified = value;
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x0001FC16 File Offset: 0x0001DE16
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x0001FC1E File Offset: 0x0001DE1E
		[XmlAttribute]
		public ST_LineCap cap
		{
			get
			{
				return this.capField;
			}
			set
			{
				this.capField = value;
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0001FC27 File Offset: 0x0001DE27
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x0001FC35 File Offset: 0x0001DE35
		[XmlIgnore]
		public bool capSpecified
		{
			get
			{
				return ST_LineCap.NONE != this.capField;
			}
			set
			{
				this.capFieldSpecified = value;
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0001FC3E File Offset: 0x0001DE3E
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x0001FC46 File Offset: 0x0001DE46
		[XmlAttribute]
		public ST_CompoundLine cmpd
		{
			get
			{
				return this.cmpdField;
			}
			set
			{
				this.cmpdField = value;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x0001FC4F File Offset: 0x0001DE4F
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x0001FC5D File Offset: 0x0001DE5D
		[XmlIgnore]
		public bool cmpdSpecified
		{
			get
			{
				return ST_CompoundLine.NONE != this.cmpdField;
			}
			set
			{
				this.cmpdFieldSpecified = value;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x0001FC66 File Offset: 0x0001DE66
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x0001FC6E File Offset: 0x0001DE6E
		[XmlAttribute]
		public ST_PenAlignment algn
		{
			get
			{
				return this.algnField;
			}
			set
			{
				this.algnField = value;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0001FC77 File Offset: 0x0001DE77
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x0001FC85 File Offset: 0x0001DE85
		[XmlIgnore]
		public bool algnSpecified
		{
			get
			{
				return ST_PenAlignment.NONE != this.algnField;
			}
			set
			{
				this.algnFieldSpecified = value;
			}
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0001FC8E File Offset: 0x0001DE8E
		public CT_SolidColorFillProperties AddNewSolidFill()
		{
			this.solidFillField = new CT_SolidColorFillProperties();
			return this.solidFillField;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0001FCA1 File Offset: 0x0001DEA1
		public bool IsSetSolidFill()
		{
			return this.solidFillField != null;
		}

		// Token: 0x04000763 RID: 1891
		private CT_NoFillProperties noFillField;

		// Token: 0x04000764 RID: 1892
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04000765 RID: 1893
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04000766 RID: 1894
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04000767 RID: 1895
		private CT_PresetLineDashProperties prstDashField;

		// Token: 0x04000768 RID: 1896
		private List<CT_DashStop> custDashField;

		// Token: 0x04000769 RID: 1897
		private CT_LineJoinRound roundField;

		// Token: 0x0400076A RID: 1898
		private CT_LineJoinBevel bevelField;

		// Token: 0x0400076B RID: 1899
		private CT_LineJoinMiterProperties miterField;

		// Token: 0x0400076C RID: 1900
		private CT_LineEndProperties headEndField;

		// Token: 0x0400076D RID: 1901
		private CT_LineEndProperties tailEndField;

		// Token: 0x0400076E RID: 1902
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x0400076F RID: 1903
		private int wField;

		// Token: 0x04000770 RID: 1904
		private bool wFieldSpecified;

		// Token: 0x04000771 RID: 1905
		private ST_LineCap capField;

		// Token: 0x04000772 RID: 1906
		private bool capFieldSpecified;

		// Token: 0x04000773 RID: 1907
		private ST_CompoundLine cmpdField;

		// Token: 0x04000774 RID: 1908
		private bool cmpdFieldSpecified;

		// Token: 0x04000775 RID: 1909
		private ST_PenAlignment algnField;

		// Token: 0x04000776 RID: 1910
		private bool algnFieldSpecified;
	}
}
