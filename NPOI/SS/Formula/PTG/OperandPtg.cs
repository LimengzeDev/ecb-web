using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000CB RID: 203
	[Serializable]
	public abstract class OperandPtg : Ptg
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x000119A2 File Offset: 0x0000FBA2
		public override bool IsBaseToken
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000119A8 File Offset: 0x0000FBA8
		public OperandPtg Copy()
		{
			OperandPtg result;
			try
			{
				result = (OperandPtg)this.Clone();
			}
			catch (NotSupportedException e)
			{
				throw new RuntimeException(e);
			}
			return result;
		}
	}
}
