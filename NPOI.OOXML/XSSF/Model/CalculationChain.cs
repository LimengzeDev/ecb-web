using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;

namespace NPOI.XSSF.Model
{
	// Token: 0x02000017 RID: 23
	public class CalculationChain : POIXMLDocumentPart
	{
		// Token: 0x06000101 RID: 257 RVA: 0x000075CC File Offset: 0x000057CC
		public CalculationChain()
		{
			this.chain = new CT_CalcChain();
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000075E0 File Offset: 0x000057E0
		internal CalculationChain(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			XmlDocument xml = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			this.ReadFrom(xml);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00007608 File Offset: 0x00005808
		public void ReadFrom(XmlDocument xml)
		{
			CalcChainDocument calcChainDocument = CalcChainDocument.Parse(xml, POIXMLDocumentPart.NamespaceManager);
			this.chain = calcChainDocument.GetCalcChain();
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00007630 File Offset: 0x00005830
		public void WriteTo(Stream out1)
		{
			CalcChainDocument calcChainDocument = new CalcChainDocument();
			calcChainDocument.SetCalcChain(this.chain);
			calcChainDocument.Save(out1);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00007658 File Offset: 0x00005858
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.WriteTo(outputStream);
			outputStream.Close();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00007680 File Offset: 0x00005880
		public CT_CalcChain GetCTCalcChain()
		{
			return this.chain;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00007688 File Offset: 0x00005888
		public void RemoveItem(int sheetId, string ref1)
		{
			int num = -1;
			List<CT_CalcCell> c = this.chain.c;
			for (int i = 0; i < c.Count; i++)
			{
				if (c[i].iSpecified)
				{
					num = c[i].i;
				}
				if (num == sheetId && c[i].r.Equals(ref1))
				{
					if (c[i].iSpecified && i < c.Count - 1 && !c[i + 1].iSpecified)
					{
						c[i + 1].i = num;
					}
					this.chain.RemoveC(i);
					return;
				}
			}
		}

		// Token: 0x04000075 RID: 117
		private CT_CalcChain chain;
	}
}
