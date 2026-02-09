using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200025D RID: 605
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Border
	{
		// Token: 0x0600196B RID: 6507 RVA: 0x0003CF80 File Offset: 0x0003B180
		public override string ToString()
		{
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream);
			this.Write(streamWriter, "border");
			streamWriter.Flush();
			memoryStream.Position = 0L;
			string result;
			using (StreamReader streamReader = new StreamReader(memoryStream))
			{
				result = streamReader.ReadToEnd();
			}
			return result;
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x0003CFE0 File Offset: 0x0003B1E0
		public static CT_Border Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Border ct_Border = new CT_Border();
			ct_Border.diagonalUp = XmlHelper.ReadBool(node.Attributes["diagonalUp"]);
			ct_Border.diagonalDown = XmlHelper.ReadBool(node.Attributes["diagonalDown"]);
			ct_Border.outline = XmlHelper.ReadBool(node.Attributes["outline"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "left")
				{
					ct_Border.left = CT_BorderPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "right")
				{
					ct_Border.right = CT_BorderPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "top")
				{
					ct_Border.top = CT_BorderPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bottom")
				{
					ct_Border.bottom = CT_BorderPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "diagonal")
				{
					ct_Border.diagonal = CT_BorderPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vertical")
				{
					ct_Border.vertical = CT_BorderPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "horizontal")
				{
					ct_Border.horizontal = CT_BorderPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Border;
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x0003D190 File Offset: 0x0003B390
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "diagonalUp", this.diagonalUp, false);
			XmlHelper.WriteAttribute(sw, "diagonalDown", this.diagonalDown, false);
			XmlHelper.WriteAttribute(sw, "outline", this.outline, false);
			sw.Write(">");
			if (this.left != null)
			{
				this.left.Write(sw, "left");
			}
			if (this.right != null)
			{
				this.right.Write(sw, "right");
			}
			if (this.top != null)
			{
				this.top.Write(sw, "top");
			}
			if (this.bottom != null)
			{
				this.bottom.Write(sw, "bottom");
			}
			if (this.diagonal != null)
			{
				this.diagonal.Write(sw, "diagonal");
			}
			if (this.vertical != null)
			{
				this.vertical.Write(sw, "vertical");
			}
			if (this.horizontal != null)
			{
				this.horizontal.Write(sw, "horizontal");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x0003D2B0 File Offset: 0x0003B4B0
		public CT_Border Copy()
		{
			return new CT_Border
			{
				bottomField = ((this.bottomField == null) ? null : this.bottomField.Copy()),
				topField = ((this.topField == null) ? null : this.topField.Copy()),
				rightField = ((this.rightField == null) ? null : this.rightField.Copy()),
				leftField = ((this.leftField == null) ? null : this.leftField.Copy()),
				diagonalField = ((this.diagonalField == null) ? null : this.diagonalField.Copy()),
				verticalField = ((this.verticalField == null) ? null : this.verticalField.Copy()),
				horizontalField = ((this.horizontalField == null) ? null : this.horizontalField.Copy()),
				diagonalUpField = this.diagonalUpField,
				diagonalUpFieldSpecified = this.diagonalUpFieldSpecified,
				diagonalDownField = this.diagonalDownField,
				diagonalDownFieldSpecified = this.diagonalDownFieldSpecified,
				outlineField = this.outlineField
			};
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x0003D3C4 File Offset: 0x0003B5C4
		public CT_BorderPr AddNewDiagonal()
		{
			if (this.diagonalField == null)
			{
				this.diagonalField = new CT_BorderPr();
			}
			return this.diagonalField;
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x0003D3DF File Offset: 0x0003B5DF
		public bool IsSetDiagonal()
		{
			return this.diagonalField != null;
		}

		// Token: 0x06001971 RID: 6513 RVA: 0x0003D3ED File Offset: 0x0003B5ED
		public void unsetDiagonal()
		{
			this.diagonalField = null;
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x0003D3F6 File Offset: 0x0003B5F6
		public void unsetRight()
		{
			this.rightField = null;
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x0003D3FF File Offset: 0x0003B5FF
		public void unsetLeft()
		{
			this.leftField = null;
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x0003D408 File Offset: 0x0003B608
		public void unsetTop()
		{
			this.topField = null;
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x0003D411 File Offset: 0x0003B611
		public void UnsetBottom()
		{
			this.bottomField = null;
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x0003D41A File Offset: 0x0003B61A
		public bool IsSetBottom()
		{
			return this.bottomField != null;
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x0003D428 File Offset: 0x0003B628
		public bool IsSetLeft()
		{
			return this.leftField != null;
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x0003D436 File Offset: 0x0003B636
		public bool IsSetRight()
		{
			return this.rightField != null;
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x0003D444 File Offset: 0x0003B644
		public bool IsSetTop()
		{
			return this.topField != null;
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x0003D452 File Offset: 0x0003B652
		public bool IsSetBorder()
		{
			return this.leftField != null || this.rightField != null || this.topField != null || this.bottomField != null;
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x0003D47A File Offset: 0x0003B67A
		public CT_BorderPr AddNewTop()
		{
			if (this.topField == null)
			{
				this.topField = new CT_BorderPr();
			}
			return this.topField;
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x0003D495 File Offset: 0x0003B695
		public CT_BorderPr AddNewRight()
		{
			if (this.rightField == null)
			{
				this.rightField = new CT_BorderPr();
			}
			return this.rightField;
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x0003D4B0 File Offset: 0x0003B6B0
		public CT_BorderPr AddNewLeft()
		{
			if (this.leftField == null)
			{
				this.leftField = new CT_BorderPr();
			}
			return this.leftField;
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x0003D4CB File Offset: 0x0003B6CB
		public CT_BorderPr AddNewBottom()
		{
			if (this.bottomField == null)
			{
				this.bottomField = new CT_BorderPr();
			}
			return this.bottomField;
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x0600197F RID: 6527 RVA: 0x0003D4E6 File Offset: 0x0003B6E6
		// (set) Token: 0x06001980 RID: 6528 RVA: 0x0003D4EE File Offset: 0x0003B6EE
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
		public CT_BorderPr left
		{
			get
			{
				return this.leftField;
			}
			set
			{
				this.leftField = value;
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06001981 RID: 6529 RVA: 0x0003D4F7 File Offset: 0x0003B6F7
		// (set) Token: 0x06001982 RID: 6530 RVA: 0x0003D4FF File Offset: 0x0003B6FF
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
		public CT_BorderPr right
		{
			get
			{
				return this.rightField;
			}
			set
			{
				this.rightField = value;
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x0003D508 File Offset: 0x0003B708
		// (set) Token: 0x06001984 RID: 6532 RVA: 0x0003D510 File Offset: 0x0003B710
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
		public CT_BorderPr top
		{
			get
			{
				return this.topField;
			}
			set
			{
				this.topField = value;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06001985 RID: 6533 RVA: 0x0003D519 File Offset: 0x0003B719
		// (set) Token: 0x06001986 RID: 6534 RVA: 0x0003D521 File Offset: 0x0003B721
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
		public CT_BorderPr bottom
		{
			get
			{
				return this.bottomField;
			}
			set
			{
				this.bottomField = value;
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06001987 RID: 6535 RVA: 0x0003D52A File Offset: 0x0003B72A
		// (set) Token: 0x06001988 RID: 6536 RVA: 0x0003D532 File Offset: 0x0003B732
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
		public CT_BorderPr diagonal
		{
			get
			{
				return this.diagonalField;
			}
			set
			{
				this.diagonalField = value;
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x0003D53B File Offset: 0x0003B73B
		// (set) Token: 0x0600198A RID: 6538 RVA: 0x0003D543 File Offset: 0x0003B743
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
		public CT_BorderPr vertical
		{
			get
			{
				return this.verticalField;
			}
			set
			{
				this.verticalField = value;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x0600198B RID: 6539 RVA: 0x0003D54C File Offset: 0x0003B74C
		// (set) Token: 0x0600198C RID: 6540 RVA: 0x0003D554 File Offset: 0x0003B754
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
		public CT_BorderPr horizontal
		{
			get
			{
				return this.horizontalField;
			}
			set
			{
				this.horizontalField = value;
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x0600198D RID: 6541 RVA: 0x0003D55D File Offset: 0x0003B75D
		// (set) Token: 0x0600198E RID: 6542 RVA: 0x0003D565 File Offset: 0x0003B765
		[XmlAttribute]
		public bool diagonalUp
		{
			get
			{
				return this.diagonalUpField;
			}
			set
			{
				this.diagonalUpField = value;
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x0600198F RID: 6543 RVA: 0x0003D56E File Offset: 0x0003B76E
		// (set) Token: 0x06001990 RID: 6544 RVA: 0x0003D576 File Offset: 0x0003B776
		[XmlIgnore]
		public bool diagonalUpSpecified
		{
			get
			{
				return this.diagonalUpFieldSpecified;
			}
			set
			{
				this.diagonalUpFieldSpecified = value;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06001991 RID: 6545 RVA: 0x0003D57F File Offset: 0x0003B77F
		// (set) Token: 0x06001992 RID: 6546 RVA: 0x0003D587 File Offset: 0x0003B787
		[XmlAttribute]
		public bool diagonalDown
		{
			get
			{
				return this.diagonalDownField;
			}
			set
			{
				this.diagonalDownField = value;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06001993 RID: 6547 RVA: 0x0003D590 File Offset: 0x0003B790
		// (set) Token: 0x06001994 RID: 6548 RVA: 0x0003D598 File Offset: 0x0003B798
		[XmlIgnore]
		public bool diagonalDownSpecified
		{
			get
			{
				return this.diagonalDownFieldSpecified;
			}
			set
			{
				this.diagonalDownFieldSpecified = value;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x0003D5A1 File Offset: 0x0003B7A1
		// (set) Token: 0x06001996 RID: 6550 RVA: 0x0003D5A9 File Offset: 0x0003B7A9
		[DefaultValue(false)]
		[XmlAttribute]
		public bool outline
		{
			get
			{
				return this.outlineField;
			}
			set
			{
				this.outlineField = value;
			}
		}

		// Token: 0x04000DDB RID: 3547
		private CT_BorderPr leftField;

		// Token: 0x04000DDC RID: 3548
		private CT_BorderPr rightField;

		// Token: 0x04000DDD RID: 3549
		private CT_BorderPr topField;

		// Token: 0x04000DDE RID: 3550
		private CT_BorderPr bottomField;

		// Token: 0x04000DDF RID: 3551
		private CT_BorderPr diagonalField;

		// Token: 0x04000DE0 RID: 3552
		private CT_BorderPr verticalField;

		// Token: 0x04000DE1 RID: 3553
		private CT_BorderPr horizontalField;

		// Token: 0x04000DE2 RID: 3554
		private bool diagonalUpField;

		// Token: 0x04000DE3 RID: 3555
		private bool diagonalUpFieldSpecified;

		// Token: 0x04000DE4 RID: 3556
		private bool diagonalDownField;

		// Token: 0x04000DE5 RID: 3557
		private bool diagonalDownFieldSpecified;

		// Token: 0x04000DE6 RID: 3558
		private bool outlineField;
	}
}
