using System;

namespace System.Net.Sockets
{
	// Token: 0x0200037D RID: 893
	[__DynamicallyInvokable]
	public enum SocketError
	{
		// Token: 0x04001EA3 RID: 7843
		[__DynamicallyInvokable]
		Success,
		// Token: 0x04001EA4 RID: 7844
		[__DynamicallyInvokable]
		SocketError = -1,
		// Token: 0x04001EA5 RID: 7845
		[__DynamicallyInvokable]
		Interrupted = 10004,
		// Token: 0x04001EA6 RID: 7846
		[__DynamicallyInvokable]
		AccessDenied = 10013,
		// Token: 0x04001EA7 RID: 7847
		[__DynamicallyInvokable]
		Fault,
		// Token: 0x04001EA8 RID: 7848
		[__DynamicallyInvokable]
		InvalidArgument = 10022,
		// Token: 0x04001EA9 RID: 7849
		[__DynamicallyInvokable]
		TooManyOpenSockets = 10024,
		// Token: 0x04001EAA RID: 7850
		[__DynamicallyInvokable]
		WouldBlock = 10035,
		// Token: 0x04001EAB RID: 7851
		[__DynamicallyInvokable]
		InProgress,
		// Token: 0x04001EAC RID: 7852
		[__DynamicallyInvokable]
		AlreadyInProgress,
		// Token: 0x04001EAD RID: 7853
		[__DynamicallyInvokable]
		NotSocket,
		// Token: 0x04001EAE RID: 7854
		[__DynamicallyInvokable]
		DestinationAddressRequired,
		// Token: 0x04001EAF RID: 7855
		[__DynamicallyInvokable]
		MessageSize,
		// Token: 0x04001EB0 RID: 7856
		[__DynamicallyInvokable]
		ProtocolType,
		// Token: 0x04001EB1 RID: 7857
		[__DynamicallyInvokable]
		ProtocolOption,
		// Token: 0x04001EB2 RID: 7858
		[__DynamicallyInvokable]
		ProtocolNotSupported,
		// Token: 0x04001EB3 RID: 7859
		[__DynamicallyInvokable]
		SocketNotSupported,
		// Token: 0x04001EB4 RID: 7860
		[__DynamicallyInvokable]
		OperationNotSupported,
		// Token: 0x04001EB5 RID: 7861
		[__DynamicallyInvokable]
		ProtocolFamilyNotSupported,
		// Token: 0x04001EB6 RID: 7862
		[__DynamicallyInvokable]
		AddressFamilyNotSupported,
		// Token: 0x04001EB7 RID: 7863
		[__DynamicallyInvokable]
		AddressAlreadyInUse,
		// Token: 0x04001EB8 RID: 7864
		[__DynamicallyInvokable]
		AddressNotAvailable,
		// Token: 0x04001EB9 RID: 7865
		[__DynamicallyInvokable]
		NetworkDown,
		// Token: 0x04001EBA RID: 7866
		[__DynamicallyInvokable]
		NetworkUnreachable,
		// Token: 0x04001EBB RID: 7867
		[__DynamicallyInvokable]
		NetworkReset,
		// Token: 0x04001EBC RID: 7868
		[__DynamicallyInvokable]
		ConnectionAborted,
		// Token: 0x04001EBD RID: 7869
		[__DynamicallyInvokable]
		ConnectionReset,
		// Token: 0x04001EBE RID: 7870
		[__DynamicallyInvokable]
		NoBufferSpaceAvailable,
		// Token: 0x04001EBF RID: 7871
		[__DynamicallyInvokable]
		IsConnected,
		// Token: 0x04001EC0 RID: 7872
		[__DynamicallyInvokable]
		NotConnected,
		// Token: 0x04001EC1 RID: 7873
		[__DynamicallyInvokable]
		Shutdown,
		// Token: 0x04001EC2 RID: 7874
		[__DynamicallyInvokable]
		TimedOut = 10060,
		// Token: 0x04001EC3 RID: 7875
		[__DynamicallyInvokable]
		ConnectionRefused,
		// Token: 0x04001EC4 RID: 7876
		[__DynamicallyInvokable]
		HostDown = 10064,
		// Token: 0x04001EC5 RID: 7877
		[__DynamicallyInvokable]
		HostUnreachable,
		// Token: 0x04001EC6 RID: 7878
		[__DynamicallyInvokable]
		ProcessLimit = 10067,
		// Token: 0x04001EC7 RID: 7879
		[__DynamicallyInvokable]
		SystemNotReady = 10091,
		// Token: 0x04001EC8 RID: 7880
		[__DynamicallyInvokable]
		VersionNotSupported,
		// Token: 0x04001EC9 RID: 7881
		[__DynamicallyInvokable]
		NotInitialized,
		// Token: 0x04001ECA RID: 7882
		[__DynamicallyInvokable]
		Disconnecting = 10101,
		// Token: 0x04001ECB RID: 7883
		[__DynamicallyInvokable]
		TypeNotFound = 10109,
		// Token: 0x04001ECC RID: 7884
		[__DynamicallyInvokable]
		HostNotFound = 11001,
		// Token: 0x04001ECD RID: 7885
		[__DynamicallyInvokable]
		TryAgain,
		// Token: 0x04001ECE RID: 7886
		[__DynamicallyInvokable]
		NoRecovery,
		// Token: 0x04001ECF RID: 7887
		[__DynamicallyInvokable]
		NoData,
		// Token: 0x04001ED0 RID: 7888
		[__DynamicallyInvokable]
		IOPending = 997,
		// Token: 0x04001ED1 RID: 7889
		[__DynamicallyInvokable]
		OperationAborted = 995
	}
}
