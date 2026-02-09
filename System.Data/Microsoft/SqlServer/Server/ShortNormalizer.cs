using System;
using System.IO;
using System.Reflection;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x02000063 RID: 99
	internal sealed class ShortNormalizer : Normalizer
	{
		// Token: 0x06000508 RID: 1288 RVA: 0x00048250 File Offset: 0x00047650
		internal override void Normalize(FieldInfo fi, object obj, Stream s)
		{
			byte[] bytes = BitConverter.GetBytes((short)base.GetValue(fi, obj));
			if (!this.m_skipNormalize)
			{
				Array.Reverse(bytes);
				byte[] array = bytes;
				int num = 0;
				array[num] ^= 128;
			}
			s.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0004829C File Offset: 0x0004769C
		internal override void DeNormalize(FieldInfo fi, object recvr, Stream s)
		{
			byte[] array = new byte[2];
			s.Read(array, 0, array.Length);
			if (!this.m_skipNormalize)
			{
				byte[] array2 = array;
				int num = 0;
				array2[num] ^= 128;
				Array.Reverse(array);
			}
			base.SetValue(fi, recvr, BitConverter.ToInt16(array, 0));
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x000482F0 File Offset: 0x000476F0
		internal override int Size
		{
			get
			{
				return 2;
			}
		}
	}
}
