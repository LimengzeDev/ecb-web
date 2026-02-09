using System;

namespace System.Net.Sockets
{
	// Token: 0x0200038A RID: 906
	public struct UdpReceiveResult : IEquatable<UdpReceiveResult>
	{
		// Token: 0x060021FF RID: 8703 RVA: 0x000A2A38 File Offset: 0x000A0C38
		public UdpReceiveResult(byte[] buffer, IPEndPoint remoteEndPoint)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (remoteEndPoint == null)
			{
				throw new ArgumentNullException("remoteEndPoint");
			}
			this.m_buffer = buffer;
			this.m_remoteEndPoint = remoteEndPoint;
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000A2A64 File Offset: 0x000A0C64
		public byte[] Buffer
		{
			get
			{
				return this.m_buffer;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06002201 RID: 8705 RVA: 0x000A2A6C File Offset: 0x000A0C6C
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.m_remoteEndPoint;
			}
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x000A2A74 File Offset: 0x000A0C74
		public override int GetHashCode()
		{
			if (this.m_buffer == null)
			{
				return 0;
			}
			return this.m_buffer.GetHashCode() ^ this.m_remoteEndPoint.GetHashCode();
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x000A2A97 File Offset: 0x000A0C97
		public override bool Equals(object obj)
		{
			return obj is UdpReceiveResult && this.Equals((UdpReceiveResult)obj);
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x000A2AAF File Offset: 0x000A0CAF
		public bool Equals(UdpReceiveResult other)
		{
			return object.Equals(this.m_buffer, other.m_buffer) && object.Equals(this.m_remoteEndPoint, other.m_remoteEndPoint);
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x000A2AD7 File Offset: 0x000A0CD7
		public static bool operator ==(UdpReceiveResult left, UdpReceiveResult right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x000A2AE1 File Offset: 0x000A0CE1
		public static bool operator !=(UdpReceiveResult left, UdpReceiveResult right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001F3A RID: 7994
		private byte[] m_buffer;

		// Token: 0x04001F3B RID: 7995
		private IPEndPoint m_remoteEndPoint;
	}
}
