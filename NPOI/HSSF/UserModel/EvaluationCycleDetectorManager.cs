using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200033C RID: 828
	internal class EvaluationCycleDetectorManager
	{
		// Token: 0x06001F49 RID: 8009 RVA: 0x0006CEDC File Offset: 0x0006B0DC
		public static EvaluationCycleDetector GetTracker()
		{
			return EvaluationCycleDetectorManager.ecd;
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x0006CEE3 File Offset: 0x0006B0E3
		private EvaluationCycleDetectorManager()
		{
		}

		// Token: 0x04001159 RID: 4441
		[ThreadStatic]
		private static EvaluationCycleDetector ecd = new EvaluationCycleDetector();
	}
}
