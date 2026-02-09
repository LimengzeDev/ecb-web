using System;

namespace ITaxTemoting
{
	// Token: 0x02000002 RID: 2
	public interface ITax
	{
		// Token: 0x06000001 RID: 1
		double GetTax(int salary);

		// Token: 0x06000002 RID: 2
		string ConvertAnyToSwf(string sourcePath, string ProgramPath);
	}
}
