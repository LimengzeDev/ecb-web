using System;

namespace System.Net.Sockets
{
	// Token: 0x0200039F RID: 927
	public struct IPPacketInformation
	{
		// Token: 0x06002291 RID: 8849 RVA: 0x000A49D5 File Offset: 0x000A2BD5
		internal IPPacketInformation(IPAddress address, int networkInterface)
		{
			this.address = address;
			this.networkInterface = networkInterface;
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002292 RID: 8850 RVA: 0x000A49E5 File Offset: 0x000A2BE5
		public IPAddress Address
		{
			get
			{
				return this.address;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002293 RID: 8851 RVA: 0x000A49ED File Offset: 0x000A2BED
		public int Interface
		{
			get
			{
				return this.networkInterface;
			}
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x000A49F5 File Offset: 0x000A2BF5
		public static bool operator ==(IPPacketInformation packetInformation1, IPPacketInformation packetInformation2)
		{
			return packetInformation1.Equals(packetInformation2);
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x000A4A0A File Offset: 0x000A2C0A
		public static bool operator !=(IPPacketInformation packetInformation1, IPPacketInformation packetInformation2)
		{
			return !packetInformation1.Equals(packetInformation2);
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x000A4A24 File Offset: 0x000A2C24
		public override bool Equals(object comparand)
		{
			if (comparand == null)
			{
				return false;
			}
			if (!(comparand is IPPacketInformation))
			{
				return false;
			}
			IPPacketInformation ippacketInformation = (IPPacketInformation)comparand;
			return this.address.Equals(ippacketInformation.address) && this.networkInterface == ippacketInformation.networkInterface;
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x000A4A6B File Offset: 0x000A2C6B
		public override int GetHashCode()
		{
			return this.address.GetHashCode() + this.networkInterface.GetHashCode();
		}

		// Token: 0x04001F7A RID: 8058
		private IPAddress address;

		// Token: 0x04001F7B RID: 8059
		private int networkInterface;
	}
}
