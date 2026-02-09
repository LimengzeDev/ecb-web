using System;
using System.Collections;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200006C RID: 108
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CmsRecipientCollection : ICollection, IEnumerable
	{
		// Token: 0x06000426 RID: 1062 RVA: 0x000160A6 File Offset: 0x000142A6
		public CmsRecipientCollection()
		{
			this.m_recipients = new ArrayList();
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000160B9 File Offset: 0x000142B9
		public CmsRecipientCollection(CmsRecipient recipient)
		{
			this.m_recipients = new ArrayList(1);
			this.m_recipients.Add(recipient);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x000160DC File Offset: 0x000142DC
		public CmsRecipientCollection(SubjectIdentifierType recipientIdentifierType, X509Certificate2Collection certificates)
		{
			this.m_recipients = new ArrayList(certificates.Count);
			for (int i = 0; i < certificates.Count; i++)
			{
				this.m_recipients.Add(new CmsRecipient(recipientIdentifierType, certificates[i]));
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0001612C File Offset: 0x0001432C
		private CmsRecipientCollection(CmsRecipientCollection other)
		{
			this.m_recipients = new ArrayList(other.m_recipients.Count);
			foreach (object obj in other.m_recipients)
			{
				CmsRecipient cmsRecipient = (CmsRecipient)obj;
				this.m_recipients.Add(new CmsRecipient(cmsRecipient.RecipientIdentifierType, new X509Certificate2(cmsRecipient.Certificate)));
			}
		}

		// Token: 0x170000CE RID: 206
		public CmsRecipient this[int index]
		{
			get
			{
				if (index < 0 || index >= this.m_recipients.Count)
				{
					throw new ArgumentOutOfRangeException("index", SecurityResources.GetResourceString("ArgumentOutOfRange_Index"));
				}
				return (CmsRecipient)this.m_recipients[index];
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x000161F6 File Offset: 0x000143F6
		public int Count
		{
			get
			{
				return this.m_recipients.Count;
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00016203 File Offset: 0x00014403
		public int Add(CmsRecipient recipient)
		{
			if (recipient == null)
			{
				throw new ArgumentNullException("recipient");
			}
			return this.m_recipients.Add(recipient);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001621F File Offset: 0x0001441F
		public void Remove(CmsRecipient recipient)
		{
			if (recipient == null)
			{
				throw new ArgumentNullException("recipient");
			}
			this.m_recipients.Remove(recipient);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0001623B File Offset: 0x0001443B
		public CmsRecipientEnumerator GetEnumerator()
		{
			return new CmsRecipientEnumerator(this);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001623B File Offset: 0x0001443B
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new CmsRecipientEnumerator(this);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00016244 File Offset: 0x00014444
		public void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Arg_RankMultiDimNotSupported"));
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", SecurityResources.GetResourceString("ArgumentOutOfRange_Index"));
			}
			if (index + this.Count > array.Length)
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Argument_InvalidOffLen"));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
				index++;
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000497A File Offset: 0x00002B7A
		public void CopyTo(CmsRecipient[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00004984 File Offset: 0x00002B84
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00004987 File Offset: 0x00002B87
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x000162DE File Offset: 0x000144DE
		internal CmsRecipientCollection DeepCopy()
		{
			return new CmsRecipientCollection(this);
		}

		// Token: 0x040004B1 RID: 1201
		private ArrayList m_recipients;
	}
}
