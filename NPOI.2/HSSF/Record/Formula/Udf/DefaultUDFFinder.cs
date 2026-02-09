using System;
using System.Collections.Generic;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Udf
{
	// Token: 0x02000354 RID: 852
	public class DefaultUDFFinder : UDFFinder
	{
		// Token: 0x06001FE9 RID: 8169 RVA: 0x0005C98C File Offset: 0x0005AB8C
		public DefaultUDFFinder(string[] functionNames, FreeRefFunction[] functionImpls)
		{
			int num = functionNames.Length;
			if (functionImpls.Length != num)
			{
				throw new ArgumentException("Mismatch in number of function names and implementations");
			}
			Dictionary<string, FreeRefFunction> dictionary = new Dictionary<string, FreeRefFunction>(num * 3 / 2);
			for (int i = 0; i < functionImpls.Length; i++)
			{
				dictionary[functionNames[i]] = functionImpls[i];
			}
			this._functionsByName = dictionary;
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x0005C9E0 File Offset: 0x0005ABE0
		public override FreeRefFunction FindFunction(string name)
		{
			return this._functionsByName[name];
		}

		// Token: 0x04000F74 RID: 3956
		private Dictionary<string, FreeRefFunction> _functionsByName;
	}
}
