using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000309 RID: 777
	[XmlRoot("numbering", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Numbering
	{
		// Token: 0x060020F9 RID: 8441 RVA: 0x0005229C File Offset: 0x0005049C
		public static CT_Numbering Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Numbering ct_Numbering = new CT_Numbering();
			ct_Numbering.numPicBullet = new List<CT_NumPicBullet>();
			ct_Numbering.abstractNum = new List<CT_AbstractNum>();
			ct_Numbering.num = new List<CT_Num>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "numIdMacAtCleanup")
				{
					ct_Numbering.numIdMacAtCleanup = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numPicBullet")
				{
					ct_Numbering.numPicBullet.Add(CT_NumPicBullet.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "abstractNum")
				{
					ct_Numbering.abstractNum.Add(CT_AbstractNum.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "num")
				{
					ct_Numbering.num.Add(CT_Num.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Numbering;
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x000523B4 File Offset: 0x000505B4
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<w:numbering xmlns:ve=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" ");
			sw.Write("xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" ");
			sw.Write("xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" ");
			sw.Write("xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\">");
			if (this.numIdMacAtCleanup != null)
			{
				this.numIdMacAtCleanup.Write(sw, "numIdMacAtCleanup");
			}
			if (this.numPicBullet != null)
			{
				foreach (CT_NumPicBullet ct_NumPicBullet in this.numPicBullet)
				{
					ct_NumPicBullet.Write(sw, "numPicBullet");
				}
			}
			if (this.abstractNum != null)
			{
				foreach (CT_AbstractNum ct_AbstractNum in this.abstractNum)
				{
					ct_AbstractNum.Write(sw, "abstractNum");
				}
			}
			if (this.num != null)
			{
				foreach (CT_Num ct_Num in this.num)
				{
					ct_Num.Write(sw, "num");
				}
			}
			sw.Write("</w:numbering>");
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x060020FC RID: 8444 RVA: 0x00052524 File Offset: 0x00050724
		// (set) Token: 0x060020FD RID: 8445 RVA: 0x0005252C File Offset: 0x0005072C
		[XmlElement("numPicBullet", Order = 0)]
		public List<CT_NumPicBullet> numPicBullet
		{
			get
			{
				return this.numPicBulletField;
			}
			set
			{
				this.numPicBulletField = value;
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x00052535 File Offset: 0x00050735
		// (set) Token: 0x060020FF RID: 8447 RVA: 0x0005253D File Offset: 0x0005073D
		[XmlElement("abstractNum", Order = 1)]
		public List<CT_AbstractNum> abstractNum
		{
			get
			{
				return this.abstractNumField;
			}
			set
			{
				this.abstractNumField = value;
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06002100 RID: 8448 RVA: 0x00052546 File Offset: 0x00050746
		// (set) Token: 0x06002101 RID: 8449 RVA: 0x0005254E File Offset: 0x0005074E
		[XmlElement("num", Order = 2)]
		public List<CT_Num> num
		{
			get
			{
				return this.numField;
			}
			set
			{
				this.numField = value;
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x00052557 File Offset: 0x00050757
		// (set) Token: 0x06002103 RID: 8451 RVA: 0x0005255F File Offset: 0x0005075F
		[XmlElement(Order = 3)]
		public CT_DecimalNumber numIdMacAtCleanup
		{
			get
			{
				return this.numIdMacAtCleanupField;
			}
			set
			{
				this.numIdMacAtCleanupField = value;
			}
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x00052568 File Offset: 0x00050768
		public IList<CT_Num> GetNumList()
		{
			return this.numField;
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x00052570 File Offset: 0x00050770
		public IList<CT_AbstractNum> GetAbstractNumList()
		{
			return this.abstractNumField;
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x00052578 File Offset: 0x00050778
		public CT_Num AddNewNum()
		{
			CT_Num ct_Num = new CT_Num();
			if (this.numField == null)
			{
				this.numField = new List<CT_Num>();
			}
			this.numField.Add(ct_Num);
			return ct_Num;
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x000525AB File Offset: 0x000507AB
		public void SetNumArray(int pos, CT_Num ct_Num)
		{
			if (this.numField == null)
			{
				this.numField = new List<CT_Num>();
			}
			if (pos < 0 || pos >= this.numField.Count)
			{
				this.numField.Add(ct_Num);
			}
			this.numField[pos] = ct_Num;
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x000525EC File Offset: 0x000507EC
		public CT_AbstractNum AddNewAbstractNum()
		{
			CT_AbstractNum ct_AbstractNum = new CT_AbstractNum();
			if (this.abstractNumField == null)
			{
				this.abstractNumField = new List<CT_AbstractNum>();
			}
			this.abstractNumField.Add(ct_AbstractNum);
			return ct_AbstractNum;
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x0005261F File Offset: 0x0005081F
		public void SetAbstractNumArray(int pos, CT_AbstractNum cT_AbstractNum)
		{
			if (this.abstractNumField == null)
			{
				this.abstractNumField = new List<CT_AbstractNum>();
			}
			if (pos < 0 || pos >= this.abstractNumField.Count)
			{
				this.abstractNumField.Add(cT_AbstractNum);
			}
			this.abstractNumField[pos] = cT_AbstractNum;
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x0005265F File Offset: 0x0005085F
		public void RemoveAbstractNum(int p)
		{
			if (this.abstractNumField == null)
			{
				return;
			}
			this.abstractNumField.RemoveAt(p);
		}

		// Token: 0x0400120D RID: 4621
		private List<CT_NumPicBullet> numPicBulletField;

		// Token: 0x0400120E RID: 4622
		private List<CT_AbstractNum> abstractNumField;

		// Token: 0x0400120F RID: 4623
		private List<CT_Num> numField;

		// Token: 0x04001210 RID: 4624
		private CT_DecimalNumber numIdMacAtCleanupField;
	}
}
