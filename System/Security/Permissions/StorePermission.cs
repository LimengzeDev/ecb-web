using System;
using System.Globalization;

namespace System.Security.Permissions
{
	// Token: 0x02000482 RID: 1154
	[Serializable]
	public sealed class StorePermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x06002ACA RID: 10954 RVA: 0x000C2CA8 File Offset: 0x000C0EA8
		public StorePermission(PermissionState state)
		{
			if (state == PermissionState.Unrestricted)
			{
				this.m_flags = StorePermissionFlags.AllFlags;
				return;
			}
			if (state == PermissionState.None)
			{
				this.m_flags = StorePermissionFlags.NoFlags;
				return;
			}
			throw new ArgumentException(SR.GetString("Argument_InvalidPermissionState"));
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000C2CDA File Offset: 0x000C0EDA
		public StorePermission(StorePermissionFlags flag)
		{
			StorePermission.VerifyFlags(flag);
			this.m_flags = flag;
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06002ACD RID: 10957 RVA: 0x000C2CFE File Offset: 0x000C0EFE
		// (set) Token: 0x06002ACC RID: 10956 RVA: 0x000C2CEF File Offset: 0x000C0EEF
		public StorePermissionFlags Flags
		{
			get
			{
				return this.m_flags;
			}
			set
			{
				StorePermission.VerifyFlags(value);
				this.m_flags = value;
			}
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000C2D06 File Offset: 0x000C0F06
		public bool IsUnrestricted()
		{
			return this.m_flags == StorePermissionFlags.AllFlags;
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000C2D18 File Offset: 0x000C0F18
		public override IPermission Union(IPermission target)
		{
			if (target == null)
			{
				return this.Copy();
			}
			IPermission result;
			try
			{
				StorePermission storePermission = (StorePermission)target;
				StorePermissionFlags storePermissionFlags = this.m_flags | storePermission.m_flags;
				if (storePermissionFlags == StorePermissionFlags.NoFlags)
				{
					result = null;
				}
				else
				{
					result = new StorePermission(storePermissionFlags);
				}
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Argument_WrongType"), new object[]
				{
					base.GetType().FullName
				}));
			}
			return result;
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000C2D98 File Offset: 0x000C0F98
		public override bool IsSubsetOf(IPermission target)
		{
			if (target == null)
			{
				return this.m_flags == StorePermissionFlags.NoFlags;
			}
			bool result;
			try
			{
				StorePermission storePermission = (StorePermission)target;
				StorePermissionFlags flags = this.m_flags;
				StorePermissionFlags flags2 = storePermission.m_flags;
				result = ((flags & flags2) == flags);
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Argument_WrongType"), new object[]
				{
					base.GetType().FullName
				}));
			}
			return result;
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000C2E14 File Offset: 0x000C1014
		public override IPermission Intersect(IPermission target)
		{
			if (target == null)
			{
				return null;
			}
			IPermission result;
			try
			{
				StorePermission storePermission = (StorePermission)target;
				StorePermissionFlags storePermissionFlags = storePermission.m_flags & this.m_flags;
				if (storePermissionFlags == StorePermissionFlags.NoFlags)
				{
					result = null;
				}
				else
				{
					result = new StorePermission(storePermissionFlags);
				}
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Argument_WrongType"), new object[]
				{
					base.GetType().FullName
				}));
			}
			return result;
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000C2E8C File Offset: 0x000C108C
		public override IPermission Copy()
		{
			return new StorePermission(this.m_flags);
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x000C2E9C File Offset: 0x000C109C
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("IPermission");
			securityElement.AddAttribute("class", base.GetType().FullName + ", " + base.GetType().Module.Assembly.FullName.Replace('"', '\''));
			securityElement.AddAttribute("version", "1");
			if (!this.IsUnrestricted())
			{
				securityElement.AddAttribute("Flags", this.m_flags.ToString());
			}
			else
			{
				securityElement.AddAttribute("Unrestricted", "true");
			}
			return securityElement;
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x000C2F3C File Offset: 0x000C113C
		public override void FromXml(SecurityElement securityElement)
		{
			if (securityElement == null)
			{
				throw new ArgumentNullException("securityElement");
			}
			string text = securityElement.Attribute("class");
			if (text == null || text.IndexOf(base.GetType().FullName, StringComparison.Ordinal) == -1)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidClassAttribute"), "securityElement");
			}
			string text2 = securityElement.Attribute("Unrestricted");
			if (text2 != null && string.Compare(text2, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				this.m_flags = StorePermissionFlags.AllFlags;
				return;
			}
			this.m_flags = StorePermissionFlags.NoFlags;
			string text3 = securityElement.Attribute("Flags");
			if (text3 != null)
			{
				StorePermissionFlags flags = (StorePermissionFlags)Enum.Parse(typeof(StorePermissionFlags), text3);
				StorePermission.VerifyFlags(flags);
				this.m_flags = flags;
			}
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x000C2FF2 File Offset: 0x000C11F2
		internal static void VerifyFlags(StorePermissionFlags flags)
		{
			if ((flags & ~(StorePermissionFlags.CreateStore | StorePermissionFlags.DeleteStore | StorePermissionFlags.EnumerateStores | StorePermissionFlags.OpenStore | StorePermissionFlags.AddToStore | StorePermissionFlags.RemoveFromStore | StorePermissionFlags.EnumerateCertificates)) != StorePermissionFlags.NoFlags)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
				{
					(int)flags
				}));
			}
		}

		// Token: 0x0400263C RID: 9788
		private StorePermissionFlags m_flags;
	}
}
