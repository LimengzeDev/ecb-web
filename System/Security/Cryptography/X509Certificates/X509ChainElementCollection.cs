using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200046D RID: 1133
	public sealed class X509ChainElementCollection : ICollection, IEnumerable
	{
		// Token: 0x06002A2A RID: 10794 RVA: 0x000C086A File Offset: 0x000BEA6A
		internal X509ChainElementCollection()
		{
			this.m_elements = new X509ChainElement[0];
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x000C0880 File Offset: 0x000BEA80
		internal unsafe X509ChainElementCollection(IntPtr pSimpleChain)
		{
			CAPIBase.CERT_SIMPLE_CHAIN cert_SIMPLE_CHAIN = new CAPIBase.CERT_SIMPLE_CHAIN(Marshal.SizeOf(typeof(CAPIBase.CERT_SIMPLE_CHAIN)));
			uint num = (uint)Marshal.ReadInt32(pSimpleChain);
			if ((ulong)num > (ulong)((long)Marshal.SizeOf(cert_SIMPLE_CHAIN)))
			{
				num = (uint)Marshal.SizeOf(cert_SIMPLE_CHAIN);
			}
			X509Utils.memcpy(pSimpleChain, new IntPtr((void*)(&cert_SIMPLE_CHAIN)), num);
			this.m_elements = new X509ChainElement[cert_SIMPLE_CHAIN.cElement];
			for (int i = 0; i < this.m_elements.Length; i++)
			{
				this.m_elements[i] = new X509ChainElement(Marshal.ReadIntPtr(new IntPtr((long)cert_SIMPLE_CHAIN.rgpElement + (long)(i * Marshal.SizeOf(typeof(IntPtr))))));
			}
		}

		// Token: 0x17000A37 RID: 2615
		public X509ChainElement this[int index]
		{
			get
			{
				if (index < 0)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumNotStarted"));
				}
				if (index >= this.m_elements.Length)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("ArgumentOutOfRange_Index"));
				}
				return this.m_elements[index];
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002A2D RID: 10797 RVA: 0x000C0972 File Offset: 0x000BEB72
		public int Count
		{
			get
			{
				return this.m_elements.Length;
			}
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x000C097C File Offset: 0x000BEB7C
		public X509ChainElementEnumerator GetEnumerator()
		{
			return new X509ChainElementEnumerator(this);
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x000C0984 File Offset: 0x000BEB84
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new X509ChainElementEnumerator(this);
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x000C098C File Offset: 0x000BEB8C
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.GetString("Arg_RankMultiDimNotSupported"));
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("ArgumentOutOfRange_Index"));
			}
			if (index + this.Count > array.Length)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidOffLen"));
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
				index++;
			}
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x000C0A26 File Offset: 0x000BEC26
		public void CopyTo(X509ChainElement[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002A32 RID: 10802 RVA: 0x000C0A30 File Offset: 0x000BEC30
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x000C0A33 File Offset: 0x000BEC33
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x040025E7 RID: 9703
		private X509ChainElement[] m_elements;
	}
}
