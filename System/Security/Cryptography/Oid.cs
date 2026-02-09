using System;
using System.Security.Cryptography.X509Certificates;

namespace System.Security.Cryptography
{
	// Token: 0x0200045D RID: 1117
	public sealed class Oid
	{
		// Token: 0x06002977 RID: 10615 RVA: 0x000BC29C File Offset: 0x000BA49C
		public Oid()
		{
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x000BC2A4 File Offset: 0x000BA4A4
		public Oid(string oid) : this(oid, OidGroup.All, true)
		{
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x000BC2B0 File Offset: 0x000BA4B0
		internal Oid(string oid, OidGroup group, bool lookupFriendlyName)
		{
			if (lookupFriendlyName)
			{
				string text = X509Utils.FindOidInfoWithFallback(2U, oid, group);
				if (text == null)
				{
					text = oid;
				}
				this.Value = text;
			}
			else
			{
				this.Value = oid;
			}
			this.m_group = group;
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x000BC2EB File Offset: 0x000BA4EB
		public Oid(string value, string friendlyName)
		{
			this.m_value = value;
			this.m_friendlyName = friendlyName;
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x000BC301 File Offset: 0x000BA501
		public Oid(Oid oid)
		{
			if (oid == null)
			{
				throw new ArgumentNullException("oid");
			}
			this.m_value = oid.m_value;
			this.m_friendlyName = oid.m_friendlyName;
			this.m_group = oid.m_group;
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x000BC33B File Offset: 0x000BA53B
		private Oid(string value, string friendlyName, OidGroup group)
		{
			this.m_value = value;
			this.m_friendlyName = friendlyName;
			this.m_group = group;
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x000BC358 File Offset: 0x000BA558
		public static Oid FromFriendlyName(string friendlyName, OidGroup group)
		{
			if (friendlyName == null)
			{
				throw new ArgumentNullException("friendlyName");
			}
			string text = X509Utils.FindOidInfo(2U, friendlyName, group);
			if (text == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Oid_InvalidValue"));
			}
			return new Oid(text, friendlyName, group);
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x000BC398 File Offset: 0x000BA598
		public static Oid FromOidValue(string oidValue, OidGroup group)
		{
			if (oidValue == null)
			{
				throw new ArgumentNullException("oidValue");
			}
			string text = X509Utils.FindOidInfo(1U, oidValue, group);
			if (text == null)
			{
				throw new CryptographicException(SR.GetString("Cryptography_Oid_InvalidValue"));
			}
			return new Oid(oidValue, text, group);
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600297F RID: 10623 RVA: 0x000BC3D7 File Offset: 0x000BA5D7
		// (set) Token: 0x06002980 RID: 10624 RVA: 0x000BC3DF File Offset: 0x000BA5DF
		public string Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x000BC3E8 File Offset: 0x000BA5E8
		// (set) Token: 0x06002982 RID: 10626 RVA: 0x000BC418 File Offset: 0x000BA618
		public string FriendlyName
		{
			get
			{
				if (this.m_friendlyName == null && this.m_value != null)
				{
					this.m_friendlyName = X509Utils.FindOidInfoWithFallback(1U, this.m_value, this.m_group);
				}
				return this.m_friendlyName;
			}
			set
			{
				this.m_friendlyName = value;
				if (this.m_friendlyName != null)
				{
					string text = X509Utils.FindOidInfoWithFallback(2U, this.m_friendlyName, this.m_group);
					if (text != null)
					{
						this.m_value = text;
					}
				}
			}
		}

		// Token: 0x0400257C RID: 9596
		private string m_value;

		// Token: 0x0400257D RID: 9597
		private string m_friendlyName;

		// Token: 0x0400257E RID: 9598
		private OidGroup m_group;
	}
}
