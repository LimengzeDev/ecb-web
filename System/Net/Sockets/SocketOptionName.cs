using System;

namespace System.Net.Sockets
{
	// Token: 0x02000380 RID: 896
	public enum SocketOptionName
	{
		// Token: 0x04001EE4 RID: 7908
		Debug = 1,
		// Token: 0x04001EE5 RID: 7909
		AcceptConnection,
		// Token: 0x04001EE6 RID: 7910
		ReuseAddress = 4,
		// Token: 0x04001EE7 RID: 7911
		KeepAlive = 8,
		// Token: 0x04001EE8 RID: 7912
		DontRoute = 16,
		// Token: 0x04001EE9 RID: 7913
		Broadcast = 32,
		// Token: 0x04001EEA RID: 7914
		UseLoopback = 64,
		// Token: 0x04001EEB RID: 7915
		Linger = 128,
		// Token: 0x04001EEC RID: 7916
		OutOfBandInline = 256,
		// Token: 0x04001EED RID: 7917
		DontLinger = -129,
		// Token: 0x04001EEE RID: 7918
		ExclusiveAddressUse = -5,
		// Token: 0x04001EEF RID: 7919
		SendBuffer = 4097,
		// Token: 0x04001EF0 RID: 7920
		ReceiveBuffer,
		// Token: 0x04001EF1 RID: 7921
		SendLowWater,
		// Token: 0x04001EF2 RID: 7922
		ReceiveLowWater,
		// Token: 0x04001EF3 RID: 7923
		SendTimeout,
		// Token: 0x04001EF4 RID: 7924
		ReceiveTimeout,
		// Token: 0x04001EF5 RID: 7925
		Error,
		// Token: 0x04001EF6 RID: 7926
		Type,
		// Token: 0x04001EF7 RID: 7927
		ReuseUnicastPort = 12295,
		// Token: 0x04001EF8 RID: 7928
		MaxConnections = 2147483647,
		// Token: 0x04001EF9 RID: 7929
		IPOptions = 1,
		// Token: 0x04001EFA RID: 7930
		HeaderIncluded,
		// Token: 0x04001EFB RID: 7931
		TypeOfService,
		// Token: 0x04001EFC RID: 7932
		IpTimeToLive,
		// Token: 0x04001EFD RID: 7933
		MulticastInterface = 9,
		// Token: 0x04001EFE RID: 7934
		MulticastTimeToLive,
		// Token: 0x04001EFF RID: 7935
		MulticastLoopback,
		// Token: 0x04001F00 RID: 7936
		AddMembership,
		// Token: 0x04001F01 RID: 7937
		DropMembership,
		// Token: 0x04001F02 RID: 7938
		DontFragment,
		// Token: 0x04001F03 RID: 7939
		AddSourceMembership,
		// Token: 0x04001F04 RID: 7940
		DropSourceMembership,
		// Token: 0x04001F05 RID: 7941
		BlockSource,
		// Token: 0x04001F06 RID: 7942
		UnblockSource,
		// Token: 0x04001F07 RID: 7943
		PacketInformation,
		// Token: 0x04001F08 RID: 7944
		HopLimit = 21,
		// Token: 0x04001F09 RID: 7945
		IPProtectionLevel = 23,
		// Token: 0x04001F0A RID: 7946
		IPv6Only = 27,
		// Token: 0x04001F0B RID: 7947
		NoDelay = 1,
		// Token: 0x04001F0C RID: 7948
		BsdUrgent,
		// Token: 0x04001F0D RID: 7949
		Expedited = 2,
		// Token: 0x04001F0E RID: 7950
		NoChecksum = 1,
		// Token: 0x04001F0F RID: 7951
		ChecksumCoverage = 20,
		// Token: 0x04001F10 RID: 7952
		UpdateAcceptContext = 28683,
		// Token: 0x04001F11 RID: 7953
		UpdateConnectContext = 28688
	}
}
