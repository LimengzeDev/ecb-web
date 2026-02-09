using System;
using System.IO;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200027C RID: 636
	public class TypeWriter
	{
		// Token: 0x06001704 RID: 5892 RVA: 0x0003EB64 File Offset: 0x0003CD64
		public static int WriteToStream(Stream out1, short n)
		{
			int num = 2;
			byte[] array = new byte[num];
			LittleEndian.PutShort(array, 0, n);
			out1.Write(array, 0, num);
			return num;
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x0003EB8C File Offset: 0x0003CD8C
		public static int WriteToStream(Stream out1, int n)
		{
			int num = 4;
			byte[] array = new byte[num];
			LittleEndian.PutInt(array, 0, n);
			out1.Write(array, 0, num);
			return num;
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x0003EBB4 File Offset: 0x0003CDB4
		public static int WriteToStream(Stream out1, uint n)
		{
			int num = 4;
			byte[] array = new byte[num];
			LittleEndian.PutUInt(array, 0, n);
			out1.Write(array, 0, num);
			return num;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x0003EBDC File Offset: 0x0003CDDC
		public static int WriteToStream(Stream out1, long n)
		{
			int num = 8;
			byte[] array = new byte[num];
			LittleEndian.PutLong(array, 0, n);
			out1.Write(array, 0, num);
			return num;
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x0003EC04 File Offset: 0x0003CE04
		public static void WriteUShortToStream(Stream out1, int n)
		{
			int num = n & -65536;
			if (num != 0)
			{
				throw new IllegalPropertySetDataException("Value " + n + " cannot be represented by 2 bytes.");
			}
			TypeWriter.WriteToStream(out1, (short)n);
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x0003EC40 File Offset: 0x0003CE40
		public static int WriteUIntToStream(Stream out1, uint n)
		{
			ulong num = (ulong)n & 18446744069414584320UL;
			if (num != 0UL && num != 18446744069414584320UL)
			{
				throw new IllegalPropertySetDataException("Value " + n + " cannot be represented by 4 bytes.");
			}
			return TypeWriter.WriteToStream(out1, (int)n);
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0003EC90 File Offset: 0x0003CE90
		public static int WriteToStream(Stream out1, ClassID n)
		{
			byte[] array = new byte[16];
			n.Write(array, 0);
			out1.Write(array, 0, array.Length);
			return array.Length;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x0003ECBC File Offset: 0x0003CEBC
		public static void WriteToStream(Stream out1, Property[] properties, int codepage)
		{
			if (properties == null)
			{
				return;
			}
			foreach (Property property in properties)
			{
				TypeWriter.WriteUIntToStream(out1, (uint)property.ID);
				TypeWriter.WriteUIntToStream(out1, (uint)property.Count);
			}
			foreach (Property property2 in properties)
			{
				long type = property2.Type;
				TypeWriter.WriteUIntToStream(out1, (uint)type);
				VariantSupport.Write(out1, (long)((int)type), property2.Value, codepage);
			}
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x0003ED30 File Offset: 0x0003CF30
		public static int WriteToStream(Stream out1, double n)
		{
			int num = 8;
			byte[] array = new byte[num];
			LittleEndian.PutDouble(array, 0, n);
			out1.Write(array, 0, num);
			return num;
		}
	}
}
