using System;

namespace System.Web.Hosting
{
	// Token: 0x020007EE RID: 2030
	internal sealed class TlsTokenBindingInfo : ITlsTokenBindingInfo
	{
		// Token: 0x060060E8 RID: 24808 RVA: 0x0014E0E7 File Offset: 0x0014C2E7
		internal TlsTokenBindingInfo(byte[] providedTokenBindingId, byte[] referredTokenBindingId)
		{
			this._providedTokenBindingId = providedTokenBindingId;
			this._referredTokenBindingId = referredTokenBindingId;
		}

		// Token: 0x060060E9 RID: 24809 RVA: 0x0014E0FD File Offset: 0x0014C2FD
		public byte[] GetProvidedTokenBindingId()
		{
			if (this._providedTokenBindingId == null)
			{
				return null;
			}
			return (byte[])this._providedTokenBindingId.Clone();
		}

		// Token: 0x060060EA RID: 24810 RVA: 0x0014E119 File Offset: 0x0014C319
		public byte[] GetReferredTokenBindingId()
		{
			if (this._referredTokenBindingId == null)
			{
				return null;
			}
			return (byte[])this._referredTokenBindingId.Clone();
		}

		// Token: 0x04003267 RID: 12903
		private readonly byte[] _providedTokenBindingId;

		// Token: 0x04003268 RID: 12904
		private readonly byte[] _referredTokenBindingId;
	}
}
