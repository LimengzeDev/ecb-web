using System;

namespace System.Security.Authentication.ExtendedProtection
{
	// Token: 0x02000447 RID: 1095
	public class TokenBinding
	{
		// Token: 0x06002890 RID: 10384 RVA: 0x000BA290 File Offset: 0x000B8490
		internal TokenBinding(TokenBindingType bindingType, byte[] rawData)
		{
			this.BindingType = bindingType;
			this._rawTokenBindingId = rawData;
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x000BA2A6 File Offset: 0x000B84A6
		public byte[] GetRawTokenBindingId()
		{
			if (this._rawTokenBindingId == null)
			{
				return null;
			}
			return (byte[])this._rawTokenBindingId.Clone();
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x000BA2C2 File Offset: 0x000B84C2
		// (set) Token: 0x06002893 RID: 10387 RVA: 0x000BA2CA File Offset: 0x000B84CA
		public TokenBindingType BindingType { get; private set; }

		// Token: 0x04002253 RID: 8787
		private byte[] _rawTokenBindingId;
	}
}
