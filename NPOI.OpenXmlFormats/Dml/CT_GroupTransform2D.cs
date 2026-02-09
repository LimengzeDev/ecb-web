using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D4 RID: 980
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_GroupTransform2D
	{
		// Token: 0x06002679 RID: 9849 RVA: 0x000690A7 File Offset: 0x000672A7
		public CT_GroupTransform2D()
		{
			this.rotField = 0;
			this.flipHField = false;
			this.flipVField = false;
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x000690C4 File Offset: 0x000672C4
		public static CT_GroupTransform2D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupTransform2D ct_GroupTransform2D = new CT_GroupTransform2D();
			ct_GroupTransform2D.rot = XmlHelper.ReadInt(node.Attributes["rot"]);
			ct_GroupTransform2D.flipH = XmlHelper.ReadBool(node.Attributes["flipH"]);
			ct_GroupTransform2D.flipV = XmlHelper.ReadBool(node.Attributes["flipV"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "off")
				{
					ct_GroupTransform2D.off = CT_Point2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ext")
				{
					ct_GroupTransform2D.ext = CT_PositiveSize2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "chOff")
				{
					ct_GroupTransform2D.chOff = CT_Point2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "chExt")
				{
					ct_GroupTransform2D.chExt = CT_PositiveSize2D.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GroupTransform2D;
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x000691FC File Offset: 0x000673FC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "rot", this.rot);
			XmlHelper.WriteAttribute(sw, "flipH", this.flipH, false);
			XmlHelper.WriteAttribute(sw, "flipV", this.flipV, false);
			sw.Write(">");
			if (this.off != null)
			{
				this.off.Write(sw, "off");
			}
			if (this.ext != null)
			{
				this.ext.Write(sw, "a:ext");
			}
			if (this.chOff != null)
			{
				this.chOff.Write(sw, "chOff");
			}
			if (this.chExt != null)
			{
				this.chExt.Write(sw, "a:chExt");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x000692CF File Offset: 0x000674CF
		public CT_PositiveSize2D AddNewExt()
		{
			this.extField = new CT_PositiveSize2D();
			return this.extField;
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000692E2 File Offset: 0x000674E2
		public CT_Point2D AddNewOff()
		{
			this.offField = new CT_Point2D();
			return this.offField;
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x000692F5 File Offset: 0x000674F5
		public CT_PositiveSize2D AddNewChExt()
		{
			this.chExtField = new CT_PositiveSize2D();
			return this.chExtField;
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x00069308 File Offset: 0x00067508
		public CT_Point2D AddNewChOff()
		{
			this.chOffField = new CT_Point2D();
			return this.chOffField;
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06002680 RID: 9856 RVA: 0x0006931B File Offset: 0x0006751B
		// (set) Token: 0x06002681 RID: 9857 RVA: 0x00069323 File Offset: 0x00067523
		[XmlElement(Order = 0)]
		public CT_Point2D off
		{
			get
			{
				return this.offField;
			}
			set
			{
				this.offField = value;
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x0006932C File Offset: 0x0006752C
		// (set) Token: 0x06002683 RID: 9859 RVA: 0x00069334 File Offset: 0x00067534
		[XmlElement(Order = 1)]
		public CT_PositiveSize2D ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06002684 RID: 9860 RVA: 0x0006933D File Offset: 0x0006753D
		// (set) Token: 0x06002685 RID: 9861 RVA: 0x00069345 File Offset: 0x00067545
		[XmlElement(Order = 2)]
		public CT_Point2D chOff
		{
			get
			{
				return this.chOffField;
			}
			set
			{
				this.chOffField = value;
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06002686 RID: 9862 RVA: 0x0006934E File Offset: 0x0006754E
		// (set) Token: 0x06002687 RID: 9863 RVA: 0x00069356 File Offset: 0x00067556
		[XmlElement(Order = 3)]
		public CT_PositiveSize2D chExt
		{
			get
			{
				return this.chExtField;
			}
			set
			{
				this.chExtField = value;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06002688 RID: 9864 RVA: 0x0006935F File Offset: 0x0006755F
		// (set) Token: 0x06002689 RID: 9865 RVA: 0x00069367 File Offset: 0x00067567
		[DefaultValue(0)]
		[XmlAttribute]
		public int rot
		{
			get
			{
				return this.rotField;
			}
			set
			{
				this.rotField = value;
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600268A RID: 9866 RVA: 0x00069370 File Offset: 0x00067570
		// (set) Token: 0x0600268B RID: 9867 RVA: 0x00069378 File Offset: 0x00067578
		[XmlAttribute]
		[DefaultValue(false)]
		public bool flipH
		{
			get
			{
				return this.flipHField;
			}
			set
			{
				this.flipHField = value;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x0600268C RID: 9868 RVA: 0x00069381 File Offset: 0x00067581
		// (set) Token: 0x0600268D RID: 9869 RVA: 0x00069389 File Offset: 0x00067589
		[XmlAttribute]
		[DefaultValue(false)]
		public bool flipV
		{
			get
			{
				return this.flipVField;
			}
			set
			{
				this.flipVField = value;
			}
		}

		// Token: 0x0400187F RID: 6271
		private CT_Point2D offField;

		// Token: 0x04001880 RID: 6272
		private CT_PositiveSize2D extField;

		// Token: 0x04001881 RID: 6273
		private CT_Point2D chOffField;

		// Token: 0x04001882 RID: 6274
		private CT_PositiveSize2D chExtField;

		// Token: 0x04001883 RID: 6275
		private int rotField;

		// Token: 0x04001884 RID: 6276
		private bool flipHField;

		// Token: 0x04001885 RID: 6277
		private bool flipVField;
	}
}
