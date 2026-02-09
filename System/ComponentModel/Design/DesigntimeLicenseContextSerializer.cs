using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005DA RID: 1498
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesigntimeLicenseContextSerializer
	{
		// Token: 0x060037AE RID: 14254 RVA: 0x000F0286 File Offset: 0x000EE486
		private DesigntimeLicenseContextSerializer()
		{
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x000F0290 File Offset: 0x000EE490
		public static void Serialize(Stream o, string cryptoKey, DesigntimeLicenseContext context)
		{
			IFormatter formatter = new BinaryFormatter();
			formatter.Serialize(o, new object[]
			{
				cryptoKey,
				context.savedLicenseKeys
			});
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x000F02C0 File Offset: 0x000EE4C0
		internal static void Deserialize(Stream o, string cryptoKey, RuntimeLicenseContext context)
		{
			IFormatter formatter = new BinaryFormatter();
			object obj = formatter.Deserialize(o);
			if (obj is object[])
			{
				object[] array = (object[])obj;
				if (array[0] is string && (string)array[0] == cryptoKey)
				{
					context.savedLicenseKeys = (Hashtable)array[1];
				}
			}
		}
	}
}
