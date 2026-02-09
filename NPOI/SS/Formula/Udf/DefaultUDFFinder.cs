using System;
using System.Collections.Generic;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Udf
{
	// Token: 0x02000512 RID: 1298
	public class DefaultUDFFinder : UDFFinder
	{
		// Token: 0x06002C9E RID: 11422 RVA: 0x0008E8F8 File Offset: 0x0008CAF8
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
				dictionary[functionNames[i].ToUpper()] = functionImpls[i];
			}
			this._functionsByName = dictionary;
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x0008E951 File Offset: 0x0008CB51
		public override FreeRefFunction FindFunction(string name)
		{
			if (!this._functionsByName.ContainsKey(name.ToUpper()))
			{
				return null;
			}
			return this._functionsByName[name.ToUpper()];
		}

		// Token: 0x040014D6 RID: 5334
		private Dictionary<string, FreeRefFunction> _functionsByName;
	}
}
