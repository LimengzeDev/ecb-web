using System;
using System.ComponentModel;

namespace System.Net.Security
{
	// Token: 0x02000351 RID: 849
	internal class ProtocolToken
	{
		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x0008F593 File Offset: 0x0008D793
		internal bool Failed
		{
			get
			{
				return this.Status != SecurityStatus.OK && this.Status != SecurityStatus.ContinueNeeded;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001E79 RID: 7801 RVA: 0x0008F5AF File Offset: 0x0008D7AF
		internal bool Done
		{
			get
			{
				return this.Status == SecurityStatus.OK;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x0008F5BA File Offset: 0x0008D7BA
		internal bool Renegotiate
		{
			get
			{
				return this.Status == SecurityStatus.Renegotiate;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001E7B RID: 7803 RVA: 0x0008F5C9 File Offset: 0x0008D7C9
		internal bool CloseConnection
		{
			get
			{
				return this.Status == SecurityStatus.ContextExpired;
			}
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x0008F5D8 File Offset: 0x0008D7D8
		internal ProtocolToken(byte[] data, SecurityStatus errorCode)
		{
			this.Status = errorCode;
			this.Payload = data;
			this.Size = ((data != null) ? data.Length : 0);
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x0008F5FD File Offset: 0x0008D7FD
		internal Win32Exception GetException()
		{
			if (!this.Done)
			{
				return new Win32Exception((int)this.Status);
			}
			return null;
		}

		// Token: 0x04001CC8 RID: 7368
		internal SecurityStatus Status;

		// Token: 0x04001CC9 RID: 7369
		internal byte[] Payload;

		// Token: 0x04001CCA RID: 7370
		internal int Size;
	}
}
