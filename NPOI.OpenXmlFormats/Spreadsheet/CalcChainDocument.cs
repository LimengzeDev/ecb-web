using System;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004AE RID: 1198
	public class CalcChainDocument
	{
		// Token: 0x06002EAB RID: 11947 RVA: 0x000786AB File Offset: 0x000768AB
		public CalcChainDocument()
		{
			this.calcChain = new CT_CalcChain();
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x000786BE File Offset: 0x000768BE
		internal CalcChainDocument(CT_CalcChain calcChain)
		{
			this.calcChain = calcChain;
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000786CD File Offset: 0x000768CD
		public CT_CalcChain GetCalcChain()
		{
			return this.calcChain;
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x000786D5 File Offset: 0x000768D5
		public void SetCalcChain(CT_CalcChain calcchain)
		{
			this.calcChain = calcchain;
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x000786E0 File Offset: 0x000768E0
		public static CalcChainDocument Parse(XmlDocument xmlDoc, XmlNamespaceManager NameSpaceManager)
		{
			CalcChainDocument calcChainDocument = new CalcChainDocument();
			foreach (object obj in xmlDoc.SelectNodes("//d:c", NameSpaceManager))
			{
				XmlElement xmlElement = (XmlElement)obj;
				CT_CalcCell ct_CalcCell = new CT_CalcCell();
				if (xmlElement.GetAttributeNode("i") != null)
				{
					ct_CalcCell.i = XmlHelper.ReadInt(xmlElement.GetAttributeNode("i"));
					ct_CalcCell.iSpecified = true;
				}
				ct_CalcCell.r = xmlElement.GetAttribute("r");
				ct_CalcCell.t = XmlHelper.ReadBool(xmlElement.GetAttributeNode("t"));
				ct_CalcCell.s = XmlHelper.ReadBool(xmlElement.GetAttributeNode("s"));
				ct_CalcCell.l = XmlHelper.ReadBool(xmlElement.GetAttributeNode("l"));
				calcChainDocument.calcChain.AddC(ct_CalcCell);
			}
			return calcChainDocument;
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x000787D8 File Offset: 0x000769D8
		public void Save(Stream stream)
		{
			StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\" ?>");
			streamWriter.Write("<calcChain xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
			foreach (CT_CalcCell ct_CalcCell in this.calcChain.c)
			{
				streamWriter.Write("<c");
				streamWriter.Write(" r=\"" + ct_CalcCell.r + "\"");
				if (ct_CalcCell.i > 0)
				{
					streamWriter.Write(" i=\"" + ct_CalcCell.i + "\"");
				}
				if (ct_CalcCell.s)
				{
					streamWriter.Write(" s=\"" + (ct_CalcCell.s ? 1 : 0) + "\"");
				}
				if (ct_CalcCell.t)
				{
					streamWriter.Write(" t=\"" + (ct_CalcCell.t ? 1 : 0) + "\"");
				}
				if (ct_CalcCell.l)
				{
					streamWriter.Write(" l=\"" + (ct_CalcCell.l ? 1 : 0) + "\"");
				}
				streamWriter.Write("/>");
			}
			streamWriter.Write("</calcChain>");
			streamWriter.Flush();
		}

		// Token: 0x04001E21 RID: 7713
		private CT_CalcChain calcChain;
	}
}
