using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C9 RID: 201
	public class XWPFNumbering : POIXMLDocumentPart
	{
		// Token: 0x06000A84 RID: 2692 RVA: 0x00028A32 File Offset: 0x00026C32
		public XWPFNumbering(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.isNew = true;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00028A59 File Offset: 0x00026C59
		public XWPFNumbering()
		{
			this.abstractNums = new List<XWPFAbstractNum>();
			this.nums = new List<XWPFNum>();
			this.isNew = true;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00028A94 File Offset: 0x00026C94
		internal override void OnDocumentRead()
		{
			XmlDocument doc = POIXMLDocumentPart.ConvertStreamToXml(base.GetPackagePart().GetInputStream());
			try
			{
				NumberingDocument numberingDocument = NumberingDocument.Parse(doc, POIXMLDocumentPart.NamespaceManager);
				this.ctNumbering = numberingDocument.Numbering;
				foreach (CT_Num ctNum in this.ctNumbering.GetNumList())
				{
					this.nums.Add(new XWPFNum(ctNum, this));
				}
				foreach (CT_AbstractNum ctAbstractNum in this.ctNumbering.GetAbstractNumList())
				{
					this.abstractNums.Add(new XWPFAbstractNum(ctAbstractNum, this));
				}
				this.isNew = false;
			}
			catch (Exception ex)
			{
				throw new POIXMLException(ex);
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00028B94 File Offset: 0x00026D94
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			NumberingDocument numberingDocument = new NumberingDocument(this.ctNumbering);
			numberingDocument.Save(outputStream);
			outputStream.Close();
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00028BC8 File Offset: 0x00026DC8
		public void SetNumbering(CT_Numbering numbering)
		{
			this.ctNumbering = numbering;
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00028BD4 File Offset: 0x00026DD4
		public bool NumExist(string numID)
		{
			foreach (XWPFNum xwpfnum in this.nums)
			{
				if (xwpfnum.GetCTNum().numId.Equals(numID))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00028C3C File Offset: 0x00026E3C
		public string AddNum(XWPFNum num)
		{
			this.ctNumbering.AddNewNum();
			int pos = this.ctNumbering.GetNumList().Count - 1;
			this.ctNumbering.SetNumArray(pos, num.GetCTNum());
			this.nums.Add(num);
			return num.GetCTNum().numId;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00028C94 File Offset: 0x00026E94
		public string AddNum(string abstractNumID)
		{
			CT_Num ct_Num = this.ctNumbering.AddNewNum();
			ct_Num.AddNewAbstractNumId();
			ct_Num.abstractNumId.val = abstractNumID;
			ct_Num.numId = (this.nums.Count + 1).ToString();
			XWPFNum item = new XWPFNum(ct_Num, this);
			this.nums.Add(item);
			return ct_Num.numId;
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00028CF8 File Offset: 0x00026EF8
		public void AddNum(string abstractNumID, string numID)
		{
			CT_Num ct_Num = this.ctNumbering.AddNewNum();
			ct_Num.AddNewAbstractNumId();
			ct_Num.abstractNumId.val = abstractNumID;
			ct_Num.numId = numID;
			XWPFNum item = new XWPFNum(ct_Num, this);
			this.nums.Add(item);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00028D40 File Offset: 0x00026F40
		public XWPFNum GetNum(string numID)
		{
			foreach (XWPFNum xwpfnum in this.nums)
			{
				if (xwpfnum.GetCTNum().numId.Equals(numID))
				{
					return xwpfnum;
				}
			}
			return null;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00028DA8 File Offset: 0x00026FA8
		public XWPFAbstractNum GetAbstractNum(string abstractNumID)
		{
			foreach (XWPFAbstractNum xwpfabstractNum in this.abstractNums)
			{
				if (xwpfabstractNum.GetAbstractNum().abstractNumId.Equals(abstractNumID))
				{
					return xwpfabstractNum;
				}
			}
			return null;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00028E10 File Offset: 0x00027010
		public string GetIdOfAbstractNum(XWPFAbstractNum abstractNum)
		{
			CT_AbstractNum ctAbstractNum = abstractNum.GetCTAbstractNum().Copy();
			XWPFAbstractNum xwpfabstractNum = new XWPFAbstractNum(ctAbstractNum, this);
			for (int i = 0; i < this.abstractNums.Count; i++)
			{
				xwpfabstractNum.GetCTAbstractNum().abstractNumId = i.ToString();
				xwpfabstractNum.SetNumbering(this);
				if (xwpfabstractNum.GetCTAbstractNum().ValueEquals(this.abstractNums[i].GetCTAbstractNum()))
				{
					return xwpfabstractNum.GetCTAbstractNum().abstractNumId;
				}
			}
			return null;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00028E8C File Offset: 0x0002708C
		public string AddAbstractNum(XWPFAbstractNum abstractNum)
		{
			int count = this.abstractNums.Count;
			if (abstractNum.GetAbstractNum() != null)
			{
				this.ctNumbering.AddNewAbstractNum().Set(abstractNum.GetAbstractNum());
			}
			else
			{
				this.ctNumbering.AddNewAbstractNum();
				abstractNum.GetAbstractNum().abstractNumId = count.ToString();
				this.ctNumbering.SetAbstractNumArray(count, abstractNum.GetAbstractNum());
			}
			this.abstractNums.Add(abstractNum);
			return abstractNum.GetAbstractNum().abstractNumId;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00028F0C File Offset: 0x0002710C
		public string AddAbstractNum()
		{
			CT_AbstractNum ctAbstractNum = this.ctNumbering.AddNewAbstractNum();
			XWPFAbstractNum xwpfabstractNum = new XWPFAbstractNum(ctAbstractNum, this);
			xwpfabstractNum.AbstractNumId = this.abstractNums.Count.ToString();
			xwpfabstractNum.MultiLevelType = MultiLevelType.HybridMultilevel;
			xwpfabstractNum.InitLvl();
			this.abstractNums.Add(xwpfabstractNum);
			return xwpfabstractNum.GetAbstractNum().abstractNumId;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00028F6A File Offset: 0x0002716A
		public bool RemoveAbstractNum(string abstractNumID)
		{
			if (int.Parse(abstractNumID) < this.abstractNums.Count)
			{
				this.ctNumbering.RemoveAbstractNum(int.Parse(abstractNumID));
				this.abstractNums.RemoveAt(int.Parse(abstractNumID));
				return true;
			}
			return false;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00028FA4 File Offset: 0x000271A4
		public string GetAbstractNumID(string numID)
		{
			XWPFNum num = this.GetNum(numID);
			if (num == null)
			{
				return null;
			}
			if (num.GetCTNum() == null)
			{
				return null;
			}
			if (num.GetCTNum().abstractNumId == null)
			{
				return null;
			}
			return num.GetCTNum().abstractNumId.val;
		}

		// Token: 0x040003A6 RID: 934
		protected List<XWPFAbstractNum> abstractNums = new List<XWPFAbstractNum>();

		// Token: 0x040003A7 RID: 935
		protected List<XWPFNum> nums = new List<XWPFNum>();

		// Token: 0x040003A8 RID: 936
		private CT_Numbering ctNumbering;

		// Token: 0x040003A9 RID: 937
		private bool isNew;
	}
}
