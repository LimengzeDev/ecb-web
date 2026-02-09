using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004EC RID: 1260
	[TypeConverter(typeof(AlphabeticalEnumConverter))]
	public enum PerformanceCounterType
	{
		// Token: 0x040027F3 RID: 10227
		NumberOfItems32 = 65536,
		// Token: 0x040027F4 RID: 10228
		NumberOfItems64 = 65792,
		// Token: 0x040027F5 RID: 10229
		NumberOfItemsHEX32 = 0,
		// Token: 0x040027F6 RID: 10230
		NumberOfItemsHEX64 = 256,
		// Token: 0x040027F7 RID: 10231
		RateOfCountsPerSecond32 = 272696320,
		// Token: 0x040027F8 RID: 10232
		RateOfCountsPerSecond64 = 272696576,
		// Token: 0x040027F9 RID: 10233
		CountPerTimeInterval32 = 4523008,
		// Token: 0x040027FA RID: 10234
		CountPerTimeInterval64 = 4523264,
		// Token: 0x040027FB RID: 10235
		RawFraction = 537003008,
		// Token: 0x040027FC RID: 10236
		RawBase = 1073939459,
		// Token: 0x040027FD RID: 10237
		AverageTimer32 = 805438464,
		// Token: 0x040027FE RID: 10238
		AverageBase = 1073939458,
		// Token: 0x040027FF RID: 10239
		AverageCount64 = 1073874176,
		// Token: 0x04002800 RID: 10240
		SampleFraction = 549585920,
		// Token: 0x04002801 RID: 10241
		SampleCounter = 4260864,
		// Token: 0x04002802 RID: 10242
		SampleBase = 1073939457,
		// Token: 0x04002803 RID: 10243
		CounterTimer = 541132032,
		// Token: 0x04002804 RID: 10244
		CounterTimerInverse = 557909248,
		// Token: 0x04002805 RID: 10245
		Timer100Ns = 542180608,
		// Token: 0x04002806 RID: 10246
		Timer100NsInverse = 558957824,
		// Token: 0x04002807 RID: 10247
		ElapsedTime = 807666944,
		// Token: 0x04002808 RID: 10248
		CounterMultiTimer = 574686464,
		// Token: 0x04002809 RID: 10249
		CounterMultiTimerInverse = 591463680,
		// Token: 0x0400280A RID: 10250
		CounterMultiTimer100Ns = 575735040,
		// Token: 0x0400280B RID: 10251
		CounterMultiTimer100NsInverse = 592512256,
		// Token: 0x0400280C RID: 10252
		CounterMultiBase = 1107494144,
		// Token: 0x0400280D RID: 10253
		CounterDelta32 = 4195328,
		// Token: 0x0400280E RID: 10254
		CounterDelta64 = 4195584
	}
}
