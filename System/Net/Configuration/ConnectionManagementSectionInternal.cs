using System;
using System.Collections;
using System.Configuration;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x0200032E RID: 814
	internal sealed class ConnectionManagementSectionInternal
	{
		// Token: 0x06001D1F RID: 7455 RVA: 0x0008A9C8 File Offset: 0x00088BC8
		internal ConnectionManagementSectionInternal(ConnectionManagementSection section)
		{
			if (section.ConnectionManagement.Count > 0)
			{
				this.connectionManagement = new Hashtable(section.ConnectionManagement.Count);
				foreach (object obj in section.ConnectionManagement)
				{
					ConnectionManagementElement connectionManagementElement = (ConnectionManagementElement)obj;
					this.connectionManagement[connectionManagementElement.Address] = connectionManagementElement.MaxConnection;
				}
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x0008AA60 File Offset: 0x00088C60
		internal Hashtable ConnectionManagement
		{
			get
			{
				Hashtable hashtable = this.connectionManagement;
				if (hashtable == null)
				{
					hashtable = new Hashtable();
				}
				return hashtable;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x0008AA80 File Offset: 0x00088C80
		internal static object ClassSyncObject
		{
			get
			{
				if (ConnectionManagementSectionInternal.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref ConnectionManagementSectionInternal.classSyncObject, value, null);
				}
				return ConnectionManagementSectionInternal.classSyncObject;
			}
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x0008AAAC File Offset: 0x00088CAC
		internal static ConnectionManagementSectionInternal GetSection()
		{
			object obj = ConnectionManagementSectionInternal.ClassSyncObject;
			ConnectionManagementSectionInternal result;
			lock (obj)
			{
				ConnectionManagementSection connectionManagementSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.ConnectionManagementSectionPath) as ConnectionManagementSection;
				if (connectionManagementSection == null)
				{
					result = null;
				}
				else
				{
					result = new ConnectionManagementSectionInternal(connectionManagementSection);
				}
			}
			return result;
		}

		// Token: 0x04001C0B RID: 7179
		private Hashtable connectionManagement;

		// Token: 0x04001C0C RID: 7180
		private static object classSyncObject;
	}
}
