using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002A9 RID: 681
	public enum IPStatus
	{
		// Token: 0x040018D7 RID: 6359
		Success,
		// Token: 0x040018D8 RID: 6360
		DestinationNetworkUnreachable = 11002,
		// Token: 0x040018D9 RID: 6361
		DestinationHostUnreachable,
		// Token: 0x040018DA RID: 6362
		DestinationProtocolUnreachable,
		// Token: 0x040018DB RID: 6363
		DestinationPortUnreachable,
		// Token: 0x040018DC RID: 6364
		DestinationProhibited = 11004,
		// Token: 0x040018DD RID: 6365
		NoResources = 11006,
		// Token: 0x040018DE RID: 6366
		BadOption,
		// Token: 0x040018DF RID: 6367
		HardwareError,
		// Token: 0x040018E0 RID: 6368
		PacketTooBig,
		// Token: 0x040018E1 RID: 6369
		TimedOut,
		// Token: 0x040018E2 RID: 6370
		BadRoute = 11012,
		// Token: 0x040018E3 RID: 6371
		TtlExpired,
		// Token: 0x040018E4 RID: 6372
		TtlReassemblyTimeExceeded,
		// Token: 0x040018E5 RID: 6373
		ParameterProblem,
		// Token: 0x040018E6 RID: 6374
		SourceQuench,
		// Token: 0x040018E7 RID: 6375
		BadDestination = 11018,
		// Token: 0x040018E8 RID: 6376
		DestinationUnreachable = 11040,
		// Token: 0x040018E9 RID: 6377
		TimeExceeded,
		// Token: 0x040018EA RID: 6378
		BadHeader,
		// Token: 0x040018EB RID: 6379
		UnrecognizedNextHeader,
		// Token: 0x040018EC RID: 6380
		IcmpError,
		// Token: 0x040018ED RID: 6381
		DestinationScopeMismatch,
		// Token: 0x040018EE RID: 6382
		Unknown = -1
	}
}
