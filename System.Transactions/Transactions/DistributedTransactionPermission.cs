using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;

namespace System.Transactions
{
	// Token: 0x0200007A RID: 122
	[Serializable]
	public sealed class DistributedTransactionPermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x060003A1 RID: 929 RVA: 0x00013250 File Offset: 0x00012650
		public DistributedTransactionPermission(PermissionState state)
		{
			if (state == PermissionState.Unrestricted)
			{
				this.unrestricted = true;
				return;
			}
			this.unrestricted = false;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00013278 File Offset: 0x00012678
		public bool IsUnrestricted()
		{
			return this.unrestricted;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001328C File Offset: 0x0001268C
		public override IPermission Copy()
		{
			DistributedTransactionPermission distributedTransactionPermission = new DistributedTransactionPermission(PermissionState.None);
			if (this.IsUnrestricted())
			{
				distributedTransactionPermission.unrestricted = true;
			}
			else
			{
				distributedTransactionPermission.unrestricted = false;
			}
			return distributedTransactionPermission;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000132BC File Offset: 0x000126BC
		public override IPermission Intersect(IPermission target)
		{
			IPermission result;
			try
			{
				if (target == null)
				{
					result = null;
				}
				else
				{
					DistributedTransactionPermission distributedTransactionPermission = (DistributedTransactionPermission)target;
					if (!distributedTransactionPermission.IsUnrestricted())
					{
						result = distributedTransactionPermission;
					}
					else
					{
						result = this.Copy();
					}
				}
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(SR.GetString("ArgumentWrongType"), "target");
			}
			return result;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00013324 File Offset: 0x00012724
		public override IPermission Union(IPermission target)
		{
			IPermission result;
			try
			{
				if (target == null)
				{
					result = this.Copy();
				}
				else
				{
					DistributedTransactionPermission distributedTransactionPermission = (DistributedTransactionPermission)target;
					if (distributedTransactionPermission.IsUnrestricted())
					{
						result = distributedTransactionPermission;
					}
					else
					{
						result = this.Copy();
					}
				}
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(SR.GetString("ArgumentWrongType"), "target");
			}
			return result;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00013390 File Offset: 0x00012790
		public override bool IsSubsetOf(IPermission target)
		{
			if (target == null)
			{
				return !this.unrestricted;
			}
			bool result;
			try
			{
				DistributedTransactionPermission distributedTransactionPermission = (DistributedTransactionPermission)target;
				if (!this.unrestricted)
				{
					result = true;
				}
				else if (distributedTransactionPermission.unrestricted)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (InvalidCastException)
			{
				throw new ArgumentException(SR.GetString("ArgumentWrongType"), "target");
			}
			return result;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00013404 File Offset: 0x00012804
		public override SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("IPermission");
			Type type = base.GetType();
			StringBuilder stringBuilder = new StringBuilder(type.Assembly.ToString());
			stringBuilder.Replace('"', '\'');
			securityElement.AddAttribute("class", type.FullName + ", " + stringBuilder);
			securityElement.AddAttribute("version", "1");
			securityElement.AddAttribute("Unrestricted", this.unrestricted.ToString());
			return securityElement;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00013484 File Offset: 0x00012884
		public override void FromXml(SecurityElement securityElement)
		{
			if (securityElement == null)
			{
				throw new ArgumentNullException("securityElement");
			}
			if (!securityElement.Tag.Equals("IPermission"))
			{
				throw new ArgumentException(SR.GetString("ArgumentWrongType"), "securityElement");
			}
			string text = securityElement.Attribute("Unrestricted");
			if (text != null)
			{
				this.unrestricted = Convert.ToBoolean(text, CultureInfo.InvariantCulture);
				return;
			}
			this.unrestricted = false;
		}

		// Token: 0x040000F7 RID: 247
		private bool unrestricted;
	}
}
