using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200006F RID: 111
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class Pkcs9AttributeObject : AsnEncodedData
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x0001653F File Offset: 0x0001473F
		internal Pkcs9AttributeObject(Oid oid)
		{
			base.Oid = oid;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001654E File Offset: 0x0001474E
		public Pkcs9AttributeObject()
		{
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00016556 File Offset: 0x00014756
		public Pkcs9AttributeObject(string oid, byte[] encodedData) : this(new AsnEncodedData(oid, encodedData))
		{
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00016565 File Offset: 0x00014765
		public Pkcs9AttributeObject(Oid oid, byte[] encodedData) : this(new AsnEncodedData(oid, encodedData))
		{
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00016574 File Offset: 0x00014774
		public Pkcs9AttributeObject(AsnEncodedData asnEncodedData) : base(asnEncodedData)
		{
			if (asnEncodedData.Oid == null)
			{
				throw new ArgumentNullException("asnEncodedData.Oid");
			}
			string value = base.Oid.Value;
			if (value == null)
			{
				throw new ArgumentNullException("oid.Value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Arg_EmptyOrNullString"), "oid.Value");
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x000165D2 File Offset: 0x000147D2
		public new Oid Oid
		{
			get
			{
				return base.Oid;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000165DC File Offset: 0x000147DC
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			if (!(asnEncodedData is Pkcs9AttributeObject))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Pkcs9_AttributeMismatch"));
			}
			base.CopyFrom(asnEncodedData);
		}
	}
}
