using System;

namespace System.Net.Sockets
{
	// Token: 0x0200036B RID: 875
	public enum IOControlCode : long
	{
		// Token: 0x04001D9D RID: 7581
		AsyncIO = 2147772029L,
		// Token: 0x04001D9E RID: 7582
		NonBlockingIO,
		// Token: 0x04001D9F RID: 7583
		DataToRead = 1074030207L,
		// Token: 0x04001DA0 RID: 7584
		OobDataRead = 1074033415L,
		// Token: 0x04001DA1 RID: 7585
		AssociateHandle = 2281701377L,
		// Token: 0x04001DA2 RID: 7586
		EnableCircularQueuing = 671088642L,
		// Token: 0x04001DA3 RID: 7587
		Flush = 671088644L,
		// Token: 0x04001DA4 RID: 7588
		GetBroadcastAddress = 1207959557L,
		// Token: 0x04001DA5 RID: 7589
		GetExtensionFunctionPointer = 3355443206L,
		// Token: 0x04001DA6 RID: 7590
		GetQos,
		// Token: 0x04001DA7 RID: 7591
		GetGroupQos,
		// Token: 0x04001DA8 RID: 7592
		MultipointLoopback = 2281701385L,
		// Token: 0x04001DA9 RID: 7593
		MulticastScope,
		// Token: 0x04001DAA RID: 7594
		SetQos,
		// Token: 0x04001DAB RID: 7595
		SetGroupQos,
		// Token: 0x04001DAC RID: 7596
		TranslateHandle = 3355443213L,
		// Token: 0x04001DAD RID: 7597
		RoutingInterfaceQuery = 3355443220L,
		// Token: 0x04001DAE RID: 7598
		RoutingInterfaceChange = 2281701397L,
		// Token: 0x04001DAF RID: 7599
		AddressListQuery = 1207959574L,
		// Token: 0x04001DB0 RID: 7600
		AddressListChange = 671088663L,
		// Token: 0x04001DB1 RID: 7601
		QueryTargetPnpHandle = 1207959576L,
		// Token: 0x04001DB2 RID: 7602
		NamespaceChange = 2281701401L,
		// Token: 0x04001DB3 RID: 7603
		AddressListSort = 3355443225L,
		// Token: 0x04001DB4 RID: 7604
		ReceiveAll = 2550136833L,
		// Token: 0x04001DB5 RID: 7605
		ReceiveAllMulticast,
		// Token: 0x04001DB6 RID: 7606
		ReceiveAllIgmpMulticast,
		// Token: 0x04001DB7 RID: 7607
		KeepAliveValues,
		// Token: 0x04001DB8 RID: 7608
		AbsorbRouterAlert,
		// Token: 0x04001DB9 RID: 7609
		UnicastInterface,
		// Token: 0x04001DBA RID: 7610
		LimitBroadcasts,
		// Token: 0x04001DBB RID: 7611
		BindToInterface,
		// Token: 0x04001DBC RID: 7612
		MulticastInterface,
		// Token: 0x04001DBD RID: 7613
		AddMulticastGroupOnInterface,
		// Token: 0x04001DBE RID: 7614
		DeleteMulticastGroupFromInterface
	}
}
