using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x020000DB RID: 219
	[__DynamicallyInvokable]
	public class CredentialCache : ICredentials, ICredentialsByHost, IEnumerable
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x00029793 File Offset: 0x00027993
		internal bool IsDefaultInCache
		{
			get
			{
				return this.m_NumbDefaultCredInCache != 0;
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0002979E File Offset: 0x0002799E
		[__DynamicallyInvokable]
		public CredentialCache()
		{
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000297BC File Offset: 0x000279BC
		[__DynamicallyInvokable]
		public void Add(Uri uriPrefix, string authType, NetworkCredential cred)
		{
			if (uriPrefix == null)
			{
				throw new ArgumentNullException("uriPrefix");
			}
			if (authType == null)
			{
				throw new ArgumentNullException("authType");
			}
			if (cred is SystemNetworkCredential && string.Compare(authType, "NTLM", StringComparison.OrdinalIgnoreCase) != 0 && (!DigestClient.WDigestAvailable || string.Compare(authType, "Digest", StringComparison.OrdinalIgnoreCase) != 0) && string.Compare(authType, "Kerberos", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(authType, "Negotiate", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new ArgumentException(SR.GetString("net_nodefaultcreds", new object[]
				{
					authType
				}), "authType");
			}
			this.m_version++;
			CredentialKey key = new CredentialKey(uriPrefix, authType);
			this.cache.Add(key, cred);
			if (cred is SystemNetworkCredential)
			{
				this.m_NumbDefaultCredInCache++;
			}
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0002988C File Offset: 0x00027A8C
		[__DynamicallyInvokable]
		public void Add(string host, int port, string authenticationType, NetworkCredential credential)
		{
			if (host == null)
			{
				throw new ArgumentNullException("host");
			}
			if (authenticationType == null)
			{
				throw new ArgumentNullException("authenticationType");
			}
			if (host.Length == 0)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"host"
				}));
			}
			if (port < 0)
			{
				throw new ArgumentOutOfRangeException("port");
			}
			if (credential is SystemNetworkCredential && string.Compare(authenticationType, "NTLM", StringComparison.OrdinalIgnoreCase) != 0 && (!DigestClient.WDigestAvailable || string.Compare(authenticationType, "Digest", StringComparison.OrdinalIgnoreCase) != 0) && string.Compare(authenticationType, "Kerberos", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(authenticationType, "Negotiate", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new ArgumentException(SR.GetString("net_nodefaultcreds", new object[]
				{
					authenticationType
				}), "authenticationType");
			}
			this.m_version++;
			CredentialHostKey key = new CredentialHostKey(host, port, authenticationType);
			this.cacheForHosts.Add(key, credential);
			if (credential is SystemNetworkCredential)
			{
				this.m_NumbDefaultCredInCache++;
			}
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00029990 File Offset: 0x00027B90
		[__DynamicallyInvokable]
		public void Remove(Uri uriPrefix, string authType)
		{
			if (uriPrefix == null || authType == null)
			{
				return;
			}
			this.m_version++;
			CredentialKey key = new CredentialKey(uriPrefix, authType);
			if (this.cache[key] is SystemNetworkCredential)
			{
				this.m_NumbDefaultCredInCache--;
			}
			this.cache.Remove(key);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000299F0 File Offset: 0x00027BF0
		[__DynamicallyInvokable]
		public void Remove(string host, int port, string authenticationType)
		{
			if (host == null || authenticationType == null)
			{
				return;
			}
			if (port < 0)
			{
				return;
			}
			this.m_version++;
			CredentialHostKey key = new CredentialHostKey(host, port, authenticationType);
			if (this.cacheForHosts[key] is SystemNetworkCredential)
			{
				this.m_NumbDefaultCredInCache--;
			}
			this.cacheForHosts.Remove(key);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00029A50 File Offset: 0x00027C50
		[__DynamicallyInvokable]
		public NetworkCredential GetCredential(Uri uriPrefix, string authType)
		{
			if (uriPrefix == null)
			{
				throw new ArgumentNullException("uriPrefix");
			}
			if (authType == null)
			{
				throw new ArgumentNullException("authType");
			}
			int num = -1;
			NetworkCredential result = null;
			IDictionaryEnumerator enumerator = this.cache.GetEnumerator();
			while (enumerator.MoveNext())
			{
				CredentialKey credentialKey = (CredentialKey)enumerator.Key;
				if (credentialKey.Match(uriPrefix, authType))
				{
					int uriPrefixLength = credentialKey.UriPrefixLength;
					if (uriPrefixLength > num)
					{
						num = uriPrefixLength;
						result = (NetworkCredential)enumerator.Value;
					}
				}
			}
			return result;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00029ACC File Offset: 0x00027CCC
		[__DynamicallyInvokable]
		public NetworkCredential GetCredential(string host, int port, string authenticationType)
		{
			if (host == null)
			{
				throw new ArgumentNullException("host");
			}
			if (authenticationType == null)
			{
				throw new ArgumentNullException("authenticationType");
			}
			if (host.Length == 0)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"host"
				}));
			}
			if (port < 0)
			{
				throw new ArgumentOutOfRangeException("port");
			}
			NetworkCredential result = null;
			IDictionaryEnumerator enumerator = this.cacheForHosts.GetEnumerator();
			while (enumerator.MoveNext())
			{
				CredentialHostKey credentialHostKey = (CredentialHostKey)enumerator.Key;
				if (credentialHostKey.Match(host, port, authenticationType))
				{
					result = (NetworkCredential)enumerator.Value;
				}
			}
			return result;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00029B66 File Offset: 0x00027D66
		[__DynamicallyInvokable]
		public IEnumerator GetEnumerator()
		{
			return new CredentialCache.CredentialEnumerator(this, this.cache, this.cacheForHosts, this.m_version);
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00029B80 File Offset: 0x00027D80
		[__DynamicallyInvokable]
		public static ICredentials DefaultCredentials
		{
			[__DynamicallyInvokable]
			get
			{
				new EnvironmentPermission(EnvironmentPermissionAccess.Read, "USERNAME").Demand();
				return SystemNetworkCredential.defaultCredential;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00029B97 File Offset: 0x00027D97
		[__DynamicallyInvokable]
		public static NetworkCredential DefaultNetworkCredentials
		{
			[__DynamicallyInvokable]
			get
			{
				new EnvironmentPermission(EnvironmentPermissionAccess.Read, "USERNAME").Demand();
				return SystemNetworkCredential.defaultCredential;
			}
		}

		// Token: 0x04000D14 RID: 3348
		private Hashtable cache = new Hashtable();

		// Token: 0x04000D15 RID: 3349
		private Hashtable cacheForHosts = new Hashtable();

		// Token: 0x04000D16 RID: 3350
		internal int m_version;

		// Token: 0x04000D17 RID: 3351
		private int m_NumbDefaultCredInCache;

		// Token: 0x020006F4 RID: 1780
		private class CredentialEnumerator : IEnumerator
		{
			// Token: 0x0600405C RID: 16476 RVA: 0x0010D978 File Offset: 0x0010BB78
			internal CredentialEnumerator(CredentialCache cache, Hashtable table, Hashtable hostTable, int version)
			{
				this.m_cache = cache;
				this.m_array = new ICredentials[table.Count + hostTable.Count];
				table.Values.CopyTo(this.m_array, 0);
				hostTable.Values.CopyTo(this.m_array, table.Count);
				this.m_version = version;
			}

			// Token: 0x17000EDF RID: 3807
			// (get) Token: 0x0600405D RID: 16477 RVA: 0x0010D9E4 File Offset: 0x0010BBE4
			object IEnumerator.Current
			{
				get
				{
					if (this.m_index < 0 || this.m_index >= this.m_array.Length)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
					}
					if (this.m_version != this.m_cache.m_version)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
					}
					return this.m_array[this.m_index];
				}
			}

			// Token: 0x0600405E RID: 16478 RVA: 0x0010DA4C File Offset: 0x0010BC4C
			bool IEnumerator.MoveNext()
			{
				if (this.m_version != this.m_cache.m_version)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
				}
				int num = this.m_index + 1;
				this.m_index = num;
				if (num < this.m_array.Length)
				{
					return true;
				}
				this.m_index = this.m_array.Length;
				return false;
			}

			// Token: 0x0600405F RID: 16479 RVA: 0x0010DAA8 File Offset: 0x0010BCA8
			void IEnumerator.Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x04003079 RID: 12409
			private CredentialCache m_cache;

			// Token: 0x0400307A RID: 12410
			private ICredentials[] m_array;

			// Token: 0x0400307B RID: 12411
			private int m_index = -1;

			// Token: 0x0400307C RID: 12412
			private int m_version;
		}
	}
}
