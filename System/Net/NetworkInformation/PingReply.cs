using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002ED RID: 749
	public class PingReply
	{
		// Token: 0x06001A4A RID: 6730 RVA: 0x0007F89E File Offset: 0x0007DA9E
		internal PingReply()
		{
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x0007F8A6 File Offset: 0x0007DAA6
		internal PingReply(IPStatus ipStatus)
		{
			this.ipStatus = ipStatus;
			this.buffer = new byte[0];
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x0007F8C4 File Offset: 0x0007DAC4
		internal PingReply(byte[] data, int dataLength, IPAddress address, int time)
		{
			this.address = address;
			this.rtt = (long)time;
			this.ipStatus = this.GetIPStatus((IcmpV4Type)data[20], (IcmpV4Code)data[21]);
			if (this.ipStatus == IPStatus.Success)
			{
				this.buffer = new byte[dataLength - 28];
				Array.Copy(data, 28, this.buffer, 0, dataLength - 28);
				return;
			}
			this.buffer = new byte[0];
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x0007F934 File Offset: 0x0007DB34
		internal PingReply(IcmpEchoReply reply)
		{
			this.address = new IPAddress((long)((ulong)reply.address));
			this.ipStatus = (IPStatus)reply.status;
			if (this.ipStatus == IPStatus.Success)
			{
				this.rtt = (long)((ulong)reply.roundTripTime);
				this.buffer = new byte[(int)reply.dataSize];
				Marshal.Copy(reply.data, this.buffer, 0, (int)reply.dataSize);
				this.options = new PingOptions(reply.options);
				return;
			}
			this.buffer = new byte[0];
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x0007F9C4 File Offset: 0x0007DBC4
		internal PingReply(Icmp6EchoReply reply, IntPtr dataPtr, int sendSize)
		{
			this.address = new IPAddress(reply.Address.Address, (long)((ulong)reply.Address.ScopeID));
			this.ipStatus = (IPStatus)reply.Status;
			if (this.ipStatus == IPStatus.Success)
			{
				this.rtt = (long)((ulong)reply.RoundTripTime);
				this.buffer = new byte[sendSize];
				Marshal.Copy(IntPtrHelper.Add(dataPtr, 36), this.buffer, 0, sendSize);
				return;
			}
			this.buffer = new byte[0];
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x0007FA48 File Offset: 0x0007DC48
		private IPStatus GetIPStatus(IcmpV4Type type, IcmpV4Code code)
		{
			switch (type)
			{
			case IcmpV4Type.ICMP4_ECHO_REPLY:
				return IPStatus.Success;
			case (IcmpV4Type)1:
			case (IcmpV4Type)2:
				break;
			case IcmpV4Type.ICMP4_DST_UNREACH:
				switch (code)
				{
				case IcmpV4Code.ICMP4_UNREACH_NET:
					return IPStatus.DestinationNetworkUnreachable;
				case IcmpV4Code.ICMP4_UNREACH_HOST:
					return IPStatus.DestinationHostUnreachable;
				case IcmpV4Code.ICMP4_UNREACH_PROTOCOL:
					return IPStatus.DestinationProtocolUnreachable;
				case IcmpV4Code.ICMP4_UNREACH_PORT:
					return IPStatus.DestinationPortUnreachable;
				case IcmpV4Code.ICMP4_UNREACH_FRAG_NEEDED:
					return IPStatus.PacketTooBig;
				default:
					return IPStatus.DestinationUnreachable;
				}
				break;
			case IcmpV4Type.ICMP4_SOURCE_QUENCH:
				return IPStatus.SourceQuench;
			default:
				if (type == IcmpV4Type.ICMP4_TIME_EXCEEDED)
				{
					return IPStatus.TtlExpired;
				}
				if (type == IcmpV4Type.ICMP4_PARAM_PROB)
				{
					return IPStatus.ParameterProblem;
				}
				break;
			}
			return IPStatus.Unknown;
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001A50 RID: 6736 RVA: 0x0007FAD0 File Offset: 0x0007DCD0
		public IPStatus Status
		{
			get
			{
				return this.ipStatus;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x0007FAD8 File Offset: 0x0007DCD8
		public IPAddress Address
		{
			get
			{
				return this.address;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001A52 RID: 6738 RVA: 0x0007FAE0 File Offset: 0x0007DCE0
		public long RoundtripTime
		{
			get
			{
				return this.rtt;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001A53 RID: 6739 RVA: 0x0007FAE8 File Offset: 0x0007DCE8
		public PingOptions Options
		{
			get
			{
				return this.options;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001A54 RID: 6740 RVA: 0x0007FAF0 File Offset: 0x0007DCF0
		public byte[] Buffer
		{
			get
			{
				return this.buffer;
			}
		}

		// Token: 0x04001A6D RID: 6765
		private IPAddress address;

		// Token: 0x04001A6E RID: 6766
		private PingOptions options;

		// Token: 0x04001A6F RID: 6767
		private IPStatus ipStatus;

		// Token: 0x04001A70 RID: 6768
		private long rtt;

		// Token: 0x04001A71 RID: 6769
		private byte[] buffer;
	}
}
