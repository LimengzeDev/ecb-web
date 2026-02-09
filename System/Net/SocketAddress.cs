using System;
using System.Globalization;
using System.Net.Sockets;
using System.Text;

namespace System.Net
{
	// Token: 0x02000161 RID: 353
	[__DynamicallyInvokable]
	public class SocketAddress
	{
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x000439C8 File Offset: 0x00041BC8
		[__DynamicallyInvokable]
		public AddressFamily Family
		{
			[__DynamicallyInvokable]
			get
			{
				return (AddressFamily)((int)this.m_Buffer[0] | (int)this.m_Buffer[1] << 8);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x000439EA File Offset: 0x00041BEA
		[__DynamicallyInvokable]
		public int Size
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Size;
			}
		}

		// Token: 0x170002EC RID: 748
		[__DynamicallyInvokable]
		public byte this[int offset]
		{
			[__DynamicallyInvokable]
			get
			{
				if (offset < 0 || offset >= this.Size)
				{
					throw new IndexOutOfRangeException();
				}
				return this.m_Buffer[offset];
			}
			[__DynamicallyInvokable]
			set
			{
				if (offset < 0 || offset >= this.Size)
				{
					throw new IndexOutOfRangeException();
				}
				if (this.m_Buffer[offset] != value)
				{
					this.m_changed = true;
				}
				this.m_Buffer[offset] = value;
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00043A3F File Offset: 0x00041C3F
		[__DynamicallyInvokable]
		public SocketAddress(AddressFamily family) : this(family, 32)
		{
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00043A4C File Offset: 0x00041C4C
		[__DynamicallyInvokable]
		public SocketAddress(AddressFamily family, int size)
		{
			if (size < 2)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			this.m_Size = size;
			this.m_Buffer = new byte[(size / IntPtr.Size + 2) * IntPtr.Size];
			this.m_Buffer[0] = (byte)family;
			this.m_Buffer[1] = (byte)(family >> 8);
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00043AAC File Offset: 0x00041CAC
		internal SocketAddress(IPAddress ipAddress) : this(ipAddress.AddressFamily, (ipAddress.AddressFamily == AddressFamily.InterNetwork) ? 16 : 28)
		{
			this.m_Buffer[2] = 0;
			this.m_Buffer[3] = 0;
			if (ipAddress.AddressFamily == AddressFamily.InterNetworkV6)
			{
				this.m_Buffer[4] = 0;
				this.m_Buffer[5] = 0;
				this.m_Buffer[6] = 0;
				this.m_Buffer[7] = 0;
				long scopeId = ipAddress.ScopeId;
				this.m_Buffer[24] = (byte)scopeId;
				this.m_Buffer[25] = (byte)(scopeId >> 8);
				this.m_Buffer[26] = (byte)(scopeId >> 16);
				this.m_Buffer[27] = (byte)(scopeId >> 24);
				byte[] addressBytes = ipAddress.GetAddressBytes();
				for (int i = 0; i < addressBytes.Length; i++)
				{
					this.m_Buffer[8 + i] = addressBytes[i];
				}
				return;
			}
			this.m_Buffer[4] = (byte)ipAddress.m_Address;
			this.m_Buffer[5] = (byte)(ipAddress.m_Address >> 8);
			this.m_Buffer[6] = (byte)(ipAddress.m_Address >> 16);
			this.m_Buffer[7] = (byte)(ipAddress.m_Address >> 24);
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00043BB9 File Offset: 0x00041DB9
		internal SocketAddress(IPAddress ipaddress, int port) : this(ipaddress)
		{
			this.m_Buffer[2] = (byte)(port >> 8);
			this.m_Buffer[3] = (byte)port;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00043BD8 File Offset: 0x00041DD8
		internal IPAddress GetIPAddress()
		{
			if (this.Family == AddressFamily.InterNetworkV6)
			{
				byte[] array = new byte[16];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.m_Buffer[i + 8];
				}
				long scopeid = (long)(((int)this.m_Buffer[27] << 24) + ((int)this.m_Buffer[26] << 16) + ((int)this.m_Buffer[25] << 8) + (int)this.m_Buffer[24]);
				return new IPAddress(array, scopeid);
			}
			if (this.Family == AddressFamily.InterNetwork)
			{
				long newAddress = (long)((int)(this.m_Buffer[4] & byte.MaxValue) | ((int)this.m_Buffer[5] << 8 & 65280) | ((int)this.m_Buffer[6] << 16 & 16711680) | (int)this.m_Buffer[7] << 24) & (long)((ulong)-1);
				return new IPAddress(newAddress);
			}
			throw new SocketException(SocketError.AddressFamilyNotSupported);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00043CA8 File Offset: 0x00041EA8
		internal IPEndPoint GetIPEndPoint()
		{
			IPAddress ipaddress = this.GetIPAddress();
			int port = ((int)this.m_Buffer[2] << 8 & 65280) | (int)this.m_Buffer[3];
			return new IPEndPoint(ipaddress, port);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x00043CE0 File Offset: 0x00041EE0
		internal void CopyAddressSizeIntoBuffer()
		{
			this.m_Buffer[this.m_Buffer.Length - IntPtr.Size] = (byte)this.m_Size;
			this.m_Buffer[this.m_Buffer.Length - IntPtr.Size + 1] = (byte)(this.m_Size >> 8);
			this.m_Buffer[this.m_Buffer.Length - IntPtr.Size + 2] = (byte)(this.m_Size >> 16);
			this.m_Buffer[this.m_Buffer.Length - IntPtr.Size + 3] = (byte)(this.m_Size >> 24);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00043D6B File Offset: 0x00041F6B
		internal int GetAddressSizeOffset()
		{
			return this.m_Buffer.Length - IntPtr.Size;
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00043D7B File Offset: 0x00041F7B
		internal unsafe void SetSize(IntPtr ptr)
		{
			this.m_Size = *(int*)((void*)ptr);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00043D8C File Offset: 0x00041F8C
		[__DynamicallyInvokable]
		public override bool Equals(object comparand)
		{
			SocketAddress socketAddress = comparand as SocketAddress;
			if (socketAddress == null || this.Size != socketAddress.Size)
			{
				return false;
			}
			for (int i = 0; i < this.Size; i++)
			{
				if (this[i] != socketAddress[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00043DD8 File Offset: 0x00041FD8
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			if (this.m_changed)
			{
				this.m_changed = false;
				this.m_hash = 0;
				int num = this.Size & -4;
				int i;
				for (i = 0; i < num; i += 4)
				{
					this.m_hash ^= ((int)this.m_Buffer[i] | (int)this.m_Buffer[i + 1] << 8 | (int)this.m_Buffer[i + 2] << 16 | (int)this.m_Buffer[i + 3] << 24);
				}
				if ((this.Size & 3) != 0)
				{
					int num2 = 0;
					int num3 = 0;
					while (i < this.Size)
					{
						num2 |= (int)this.m_Buffer[i] << num3;
						num3 += 8;
						i++;
					}
					this.m_hash ^= num2;
				}
			}
			return this.m_hash;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00043E98 File Offset: 0x00042098
		[__DynamicallyInvokable]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 2; i < this.Size; i++)
			{
				if (i > 2)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(this[i].ToString(NumberFormatInfo.InvariantInfo));
			}
			return string.Concat(new string[]
			{
				this.Family.ToString(),
				":",
				this.Size.ToString(NumberFormatInfo.InvariantInfo),
				":{",
				stringBuilder.ToString(),
				"}"
			});
		}

		// Token: 0x0400119E RID: 4510
		internal const int IPv6AddressSize = 28;

		// Token: 0x0400119F RID: 4511
		internal const int IPv4AddressSize = 16;

		// Token: 0x040011A0 RID: 4512
		internal int m_Size;

		// Token: 0x040011A1 RID: 4513
		internal byte[] m_Buffer;

		// Token: 0x040011A2 RID: 4514
		private const int WriteableOffset = 2;

		// Token: 0x040011A3 RID: 4515
		private const int MaxSize = 32;

		// Token: 0x040011A4 RID: 4516
		private bool m_changed = true;

		// Token: 0x040011A5 RID: 4517
		private int m_hash;
	}
}
