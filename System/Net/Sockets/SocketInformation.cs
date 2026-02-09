using System;
using System.Runtime.Serialization;

namespace System.Net.Sockets
{
	// Token: 0x02000375 RID: 885
	[Serializable]
	public struct SocketInformation
	{
		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x00095BCE File Offset: 0x00093DCE
		// (set) Token: 0x0600200D RID: 8205 RVA: 0x00095BD6 File Offset: 0x00093DD6
		public byte[] ProtocolInformation
		{
			get
			{
				return this.protocolInformation;
			}
			set
			{
				this.protocolInformation = value;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x0600200E RID: 8206 RVA: 0x00095BDF File Offset: 0x00093DDF
		// (set) Token: 0x0600200F RID: 8207 RVA: 0x00095BE7 File Offset: 0x00093DE7
		public SocketInformationOptions Options
		{
			get
			{
				return this.options;
			}
			set
			{
				this.options = value;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06002010 RID: 8208 RVA: 0x00095BF0 File Offset: 0x00093DF0
		// (set) Token: 0x06002011 RID: 8209 RVA: 0x00095BFD File Offset: 0x00093DFD
		internal bool IsNonBlocking
		{
			get
			{
				return (this.options & SocketInformationOptions.NonBlocking) > (SocketInformationOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= SocketInformationOptions.NonBlocking;
					return;
				}
				this.options &= ~SocketInformationOptions.NonBlocking;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06002012 RID: 8210 RVA: 0x00095C20 File Offset: 0x00093E20
		// (set) Token: 0x06002013 RID: 8211 RVA: 0x00095C2D File Offset: 0x00093E2D
		internal bool IsConnected
		{
			get
			{
				return (this.options & SocketInformationOptions.Connected) > (SocketInformationOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= SocketInformationOptions.Connected;
					return;
				}
				this.options &= ~SocketInformationOptions.Connected;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06002014 RID: 8212 RVA: 0x00095C50 File Offset: 0x00093E50
		// (set) Token: 0x06002015 RID: 8213 RVA: 0x00095C5D File Offset: 0x00093E5D
		internal bool IsListening
		{
			get
			{
				return (this.options & SocketInformationOptions.Listening) > (SocketInformationOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= SocketInformationOptions.Listening;
					return;
				}
				this.options &= ~SocketInformationOptions.Listening;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x00095C80 File Offset: 0x00093E80
		// (set) Token: 0x06002017 RID: 8215 RVA: 0x00095C8D File Offset: 0x00093E8D
		internal bool UseOnlyOverlappedIO
		{
			get
			{
				return (this.options & SocketInformationOptions.UseOnlyOverlappedIO) > (SocketInformationOptions)0;
			}
			set
			{
				if (value)
				{
					this.options |= SocketInformationOptions.UseOnlyOverlappedIO;
					return;
				}
				this.options &= ~SocketInformationOptions.UseOnlyOverlappedIO;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x00095CB0 File Offset: 0x00093EB0
		// (set) Token: 0x06002019 RID: 8217 RVA: 0x00095CB8 File Offset: 0x00093EB8
		internal EndPoint RemoteEndPoint
		{
			get
			{
				return this.remoteEndPoint;
			}
			set
			{
				this.remoteEndPoint = value;
			}
		}

		// Token: 0x04001E16 RID: 7702
		private byte[] protocolInformation;

		// Token: 0x04001E17 RID: 7703
		private SocketInformationOptions options;

		// Token: 0x04001E18 RID: 7704
		[OptionalField]
		private EndPoint remoteEndPoint;
	}
}
