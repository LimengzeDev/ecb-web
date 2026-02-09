using System;

namespace System.Net.Sockets
{
	// Token: 0x0200039A RID: 922
	internal class SingleSocketMultipleConnectAsync : MultipleConnectAsync
	{
		// Token: 0x06002268 RID: 8808 RVA: 0x000A3F9D File Offset: 0x000A219D
		public SingleSocketMultipleConnectAsync(Socket socket, bool userSocket)
		{
			this.socket = socket;
			this.userSocket = userSocket;
		}

		// Token: 0x06002269 RID: 8809 RVA: 0x000A3FB4 File Offset: 0x000A21B4
		protected override IPAddress GetNextAddress(out Socket attemptSocket)
		{
			attemptSocket = this.socket;
			while (this.nextAddress < this.addressList.Length)
			{
				IPAddress ipaddress = this.addressList[this.nextAddress];
				this.nextAddress++;
				if (this.socket.CanTryAddressFamily(ipaddress.AddressFamily))
				{
					return ipaddress;
				}
			}
			return null;
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x000A400D File Offset: 0x000A220D
		protected override void OnFail(bool abortive)
		{
			if (abortive || !this.userSocket)
			{
				this.socket.Close();
			}
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x000A4025 File Offset: 0x000A2225
		protected override void OnSucceed()
		{
		}

		// Token: 0x04001F62 RID: 8034
		private Socket socket;

		// Token: 0x04001F63 RID: 8035
		private bool userSocket;
	}
}
