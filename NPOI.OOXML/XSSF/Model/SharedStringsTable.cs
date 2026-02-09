using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;

namespace NPOI.XSSF.Model
{
	// Token: 0x0200001E RID: 30
	public class SharedStringsTable : POIXMLDocumentPart
	{
		// Token: 0x06000143 RID: 323 RVA: 0x000081E7 File Offset: 0x000063E7
		public SharedStringsTable()
		{
			this._sstDoc = new SstDocument();
			this._sstDoc.AddNewSst();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000821C File Offset: 0x0000641C
		internal SharedStringsTable(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			XmlDocument xml = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			this.ReadFrom(xml);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000825C File Offset: 0x0000645C
		public void ReadFrom(XmlDocument xml)
		{
			int num = 0;
			this._sstDoc = SstDocument.Parse(xml, POIXMLDocumentPart.NamespaceManager);
			CT_Sst sst = this._sstDoc.GetSst();
			this.count = sst.count;
			this.uniqueCount = sst.uniqueCount;
			foreach (CT_Rst ct_Rst in sst.si)
			{
				string key = this.GetKey(ct_Rst);
				if (key != null && !this.stmap.ContainsKey(key))
				{
					this.stmap.Add(key, num);
				}
				this.strings.Add(ct_Rst);
				num++;
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00008318 File Offset: 0x00006518
		private string GetKey(CT_Rst st)
		{
			return st.XmlText;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00008320 File Offset: 0x00006520
		public CT_Rst GetEntryAt(int idx)
		{
			return this.strings[idx];
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000832E File Offset: 0x0000652E
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00008336 File Offset: 0x00006536
		public int UniqueCount
		{
			get
			{
				return this.uniqueCount;
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00008340 File Offset: 0x00006540
		public int AddEntry(CT_Rst st)
		{
			string key = this.GetKey(st);
			this.count++;
			if (this.stmap.ContainsKey(key))
			{
				return this.stmap[key];
			}
			this.uniqueCount++;
			CT_Rst ct_Rst = new CT_Rst();
			this._sstDoc.GetSst().si.Add(ct_Rst);
			ct_Rst.Set(st);
			int num = this.strings.Count;
			this.stmap[key] = num;
			this.strings.Add(ct_Rst);
			return num;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000083D5 File Offset: 0x000065D5
		public List<CT_Rst> Items
		{
			get
			{
				return this.strings;
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000083E0 File Offset: 0x000065E0
		public void WriteTo(Stream out1)
		{
			CT_Sst sst = this._sstDoc.GetSst();
			sst.count = this.count;
			sst.uniqueCount = this.uniqueCount;
			this._sstDoc.Save(out1);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00008420 File Offset: 0x00006620
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.WriteTo(outputStream);
			outputStream.Close();
		}

		// Token: 0x04000080 RID: 128
		private List<CT_Rst> strings = new List<CT_Rst>();

		// Token: 0x04000081 RID: 129
		private Dictionary<string, int> stmap = new Dictionary<string, int>();

		// Token: 0x04000082 RID: 130
		private int count;

		// Token: 0x04000083 RID: 131
		private int uniqueCount;

		// Token: 0x04000084 RID: 132
		private SstDocument _sstDoc;
	}
}
