using System;
using System.Net.Sockets;

namespace System.Net
{
	// Token: 0x020000E3 RID: 227
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class EndPoint
	{
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0002B42B File Offset: 0x0002962B
		[__DynamicallyInvokable]
		public virtual AddressFamily AddressFamily
		{
			[__DynamicallyInvokable]
			get
			{
				throw ExceptionHelper.PropertyNotImplementedException;
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0002B432 File Offset: 0x00029632
		[__DynamicallyInvokable]
		public virtual SocketAddress Serialize()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0002B439 File Offset: 0x00029639
		[__DynamicallyInvokable]
		public virtual EndPoint Create(SocketAddress socketAddress)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0002B440 File Offset: 0x00029640
		[__DynamicallyInvokable]
		protected EndPoint()
		{
		}
	}
}
