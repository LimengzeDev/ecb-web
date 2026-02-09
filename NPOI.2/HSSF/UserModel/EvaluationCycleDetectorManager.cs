using System;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000205 RID: 517
	internal class EvaluationCycleDetectorManager
	{
		// Token: 0x0600128C RID: 4748 RVA: 0x00030013 File Offset: 0x0002E213
		public static EvaluationCycleDetector GetTracker()
		{
			return EvaluationCycleDetectorManager.ecd;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x0003001A File Offset: 0x0002E21A
		private EvaluationCycleDetectorManager()
		{
		}

		// Token: 0x0400082F RID: 2095
		[ThreadStatic]
		private static EvaluationCycleDetector ecd = new EvaluationCycleDetector();
	}
}
