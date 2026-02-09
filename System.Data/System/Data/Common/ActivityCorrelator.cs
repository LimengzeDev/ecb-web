using System;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x02000333 RID: 819
	internal static class ActivityCorrelator
	{
		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x0600337F RID: 13183 RVA: 0x0013EB48 File Offset: 0x0013DF48
		internal static ActivityCorrelator.ActivityId Current
		{
			get
			{
				if (ActivityCorrelator.tlsActivity == null)
				{
					ActivityCorrelator.tlsActivity = new ActivityCorrelator.ActivityId();
				}
				return new ActivityCorrelator.ActivityId(ActivityCorrelator.tlsActivity);
			}
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x0013EB70 File Offset: 0x0013DF70
		internal static ActivityCorrelator.ActivityId Next()
		{
			if (ActivityCorrelator.tlsActivity == null)
			{
				ActivityCorrelator.tlsActivity = new ActivityCorrelator.ActivityId();
			}
			ActivityCorrelator.tlsActivity.Increment();
			return new ActivityCorrelator.ActivityId(ActivityCorrelator.tlsActivity);
		}

		// Token: 0x04001E09 RID: 7689
		internal const Bid.ApiGroup CorrelationTracePoints = Bid.ApiGroup.Correlation;

		// Token: 0x04001E0A RID: 7690
		[ThreadStatic]
		private static ActivityCorrelator.ActivityId tlsActivity;

		// Token: 0x0200046B RID: 1131
		internal class ActivityId
		{
			// Token: 0x1700087C RID: 2172
			// (get) Token: 0x060036F2 RID: 14066 RVA: 0x0014AF20 File Offset: 0x0014A320
			// (set) Token: 0x060036F3 RID: 14067 RVA: 0x0014AF34 File Offset: 0x0014A334
			internal Guid Id { get; private set; }

			// Token: 0x1700087D RID: 2173
			// (get) Token: 0x060036F4 RID: 14068 RVA: 0x0014AF48 File Offset: 0x0014A348
			// (set) Token: 0x060036F5 RID: 14069 RVA: 0x0014AF5C File Offset: 0x0014A35C
			internal uint Sequence { get; private set; }

			// Token: 0x060036F6 RID: 14070 RVA: 0x0014AF70 File Offset: 0x0014A370
			internal ActivityId()
			{
				this.Id = Guid.NewGuid();
				this.Sequence = 0U;
			}

			// Token: 0x060036F7 RID: 14071 RVA: 0x0014AF98 File Offset: 0x0014A398
			internal ActivityId(ActivityCorrelator.ActivityId activity)
			{
				this.Id = activity.Id;
				this.Sequence = activity.Sequence;
			}

			// Token: 0x060036F8 RID: 14072 RVA: 0x0014AFC4 File Offset: 0x0014A3C4
			internal void Increment()
			{
				uint sequence = this.Sequence + 1U;
				this.Sequence = sequence;
			}

			// Token: 0x060036F9 RID: 14073 RVA: 0x0014AFE4 File Offset: 0x0014A3E4
			public override string ToString()
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					this.Id,
					this.Sequence
				});
			}
		}
	}
}
