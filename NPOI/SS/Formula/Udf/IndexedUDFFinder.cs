using System;
using System.Collections.Generic;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Udf
{
	// Token: 0x020000DD RID: 221
	public class IndexedUDFFinder : AggregatingUDFFinder
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00012BBA File Offset: 0x00010DBA
		public IndexedUDFFinder(params UDFFinder[] usedToolPacks) : base(usedToolPacks)
		{
			this._funcMap = new Dictionary<int, string>();
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00012BD0 File Offset: 0x00010DD0
		public override FreeRefFunction FindFunction(string name)
		{
			FreeRefFunction freeRefFunction = base.FindFunction(name);
			if (freeRefFunction != null)
			{
				int functionIndex = this.GetFunctionIndex(name);
				this._funcMap[functionIndex] = name;
			}
			return freeRefFunction;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00012BFE File Offset: 0x00010DFE
		public string GetFunctionName(int idx)
		{
			return this._funcMap[idx];
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00012C0C File Offset: 0x00010E0C
		public int GetFunctionIndex(string name)
		{
			return name.GetHashCode();
		}

		// Token: 0x040003A4 RID: 932
		private Dictionary<int, string> _funcMap;
	}
}
