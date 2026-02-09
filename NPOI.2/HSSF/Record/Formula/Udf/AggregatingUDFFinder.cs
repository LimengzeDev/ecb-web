using System;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Udf
{
	// Token: 0x020003C6 RID: 966
	public class AggregatingUDFFinder : UDFFinder
	{
		// Token: 0x06002315 RID: 8981 RVA: 0x00067B24 File Offset: 0x00065D24
		public AggregatingUDFFinder(params UDFFinder[] usedToolPacks)
		{
			Array.Copy(usedToolPacks, this._usedToolPacks, usedToolPacks.Length);
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x00067B48 File Offset: 0x00065D48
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

		// Token: 0x04001089 RID: 4233
		private UDFFinder[] _usedToolPacks = new UDFFinder[20];
	}
}
