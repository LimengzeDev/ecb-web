using System;
using System.Collections.Generic;

namespace System.Data.SqlClient
{
	// Token: 0x0200022B RID: 555
	internal sealed class WritePacketCache : IDisposable
	{
		// Token: 0x06002255 RID: 8789 RVA: 0x000EEB5C File Offset: 0x000EDF5C
		public WritePacketCache()
		{
			this._disposed = false;
			this._packets = new Stack<SNIPacket>();
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x000EEB84 File Offset: 0x000EDF84
		public SNIPacket Take(SNIHandle sniHandle)
		{
			SNIPacket snipacket;
			if (this._packets.Count > 0)
			{
				snipacket = this._packets.Pop();
				SNINativeMethodWrapper.SNIPacketReset(sniHandle, SNINativeMethodWrapper.IOType.WRITE, snipacket, SNINativeMethodWrapper.ConsumerNumber.SNI_Consumer_SNI);
			}
			else
			{
				snipacket = new SNIPacket(sniHandle);
			}
			return snipacket;
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x000EEBC0 File Offset: 0x000EDFC0
		public void Add(SNIPacket packet)
		{
			if (!this._disposed)
			{
				this._packets.Push(packet);
				return;
			}
			packet.Dispose();
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x000EEBE8 File Offset: 0x000EDFE8
		public void Clear()
		{
			while (this._packets.Count > 0)
			{
				this._packets.Pop().Dispose();
			}
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000EEC18 File Offset: 0x000EE018
		public void Dispose()
		{
			if (!this._disposed)
			{
				this._disposed = true;
				this.Clear();
			}
		}

		// Token: 0x040014B5 RID: 5301
		private bool _disposed;

		// Token: 0x040014B6 RID: 5302
		private Stack<SNIPacket> _packets;
	}
}
