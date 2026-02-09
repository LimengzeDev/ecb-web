using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Claims;

namespace System.Web.Security
{
	// Token: 0x020005E2 RID: 1506
	[ComVisible(false)]
	[Serializable]
	public class FormsIdentity : ClaimsIdentity
	{
		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06004C14 RID: 19476 RVA: 0x00103ED8 File Offset: 0x001020D8
		public override string Name
		{
			get
			{
				return this._Ticket.Name;
			}
		}

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x06004C15 RID: 19477 RVA: 0x00103EE5 File Offset: 0x001020E5
		public override string AuthenticationType
		{
			get
			{
				return "Forms";
			}
		}

		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x06004C16 RID: 19478 RVA: 0x000098C3 File Offset: 0x00007AC3
		public override bool IsAuthenticated
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x06004C17 RID: 19479 RVA: 0x00103EEC File Offset: 0x001020EC
		public FormsAuthenticationTicket Ticket
		{
			get
			{
				return this._Ticket;
			}
		}

		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x06004C18 RID: 19480 RVA: 0x00103EF4 File Offset: 0x001020F4
		public override IEnumerable<Claim> Claims
		{
			get
			{
				return base.Claims;
			}
		}

		// Token: 0x06004C19 RID: 19481 RVA: 0x00103EFC File Offset: 0x001020FC
		public FormsIdentity(FormsAuthenticationTicket ticket)
		{
			if (ticket == null)
			{
				throw new ArgumentNullException("ticket");
			}
			this._Ticket = ticket;
			this.AddNameClaim();
		}

		// Token: 0x06004C1A RID: 19482 RVA: 0x00103F1F File Offset: 0x0010211F
		protected FormsIdentity(FormsIdentity identity) : base(identity)
		{
			this._Ticket = identity._Ticket;
		}

		// Token: 0x06004C1B RID: 19483 RVA: 0x00103F34 File Offset: 0x00102134
		public override ClaimsIdentity Clone()
		{
			return new FormsIdentity(this);
		}

		// Token: 0x06004C1C RID: 19484 RVA: 0x00103F3C File Offset: 0x0010213C
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			bool flag = false;
			using (IEnumerator<Claim> enumerator = base.Claims.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Claim claim = enumerator.Current;
					flag = true;
				}
			}
			if (!flag)
			{
				this.AddNameClaim();
			}
		}

		// Token: 0x06004C1D RID: 19485 RVA: 0x00103F94 File Offset: 0x00102194
		[SecuritySafeCritical]
		private void AddNameClaim()
		{
			if (this._Ticket != null && this._Ticket.Name != null)
			{
				base.AddClaim(new Claim(base.NameClaimType, this._Ticket.Name, "http://www.w3.org/2001/XMLSchema#string", "Forms", "Forms", this));
			}
		}

		// Token: 0x040028F2 RID: 10482
		private FormsAuthenticationTicket _Ticket;
	}
}
