using System;
using System.Collections.Generic;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Udf
{
	// Token: 0x020000DC RID: 220
	public class AggregatingUDFFinder : UDFFinder
	{
		// Token: 0x06000502 RID: 1282 RVA: 0x00012B1F File Offset: 0x00010D1F
		public AggregatingUDFFinder(params UDFFinder[] usedToolPacks)
		{
			this._usedToolPacks = new List<UDFFinder>(usedToolPacks.Length);
			this._usedToolPacks.AddRange(usedToolPacks);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00012B4C File Offset: 0x00010D4C
		public override FreeRefFunction FindFunction(string name)
		{
			foreach (UDFFinder udffinder in this._usedToolPacks)
			{
				FreeRefFunction freeRefFunction = udffinder.FindFunction(name);
				if (freeRefFunction != null)
				{
					return freeRefFunction;
				}
			}
			return null;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00012BAC File Offset: 0x00010DAC
		public void Add(UDFFinder toolPack)
		{
			this._usedToolPacks.Add(toolPack);
		}

		// Token: 0x040003A3 RID: 931
		private List<UDFFinder> _usedToolPacks = new List<UDFFinder>();
	}
}
