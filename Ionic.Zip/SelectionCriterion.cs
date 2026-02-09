using System;
using System.Diagnostics;
using Ionic.Zip;

namespace Ionic
{
	// Token: 0x0200000F RID: 15
	internal abstract class SelectionCriterion
	{
		// Token: 0x0600008B RID: 139
		internal abstract bool Evaluate(string filename);

		// Token: 0x0600008C RID: 140 RVA: 0x000035A4 File Offset: 0x000017A4
		[Conditional("TRACE")]
		protected void CriterionTrace(string format, params object[] args)
		{
			Console.WriteLine("  " + format, args);
		}

		// Token: 0x0600008D RID: 141
		internal abstract bool Evaluate(ZipEntry entry);
	}
}
