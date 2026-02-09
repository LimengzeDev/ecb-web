using System;
using System.IO;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200015E RID: 350
	public class TypeWriter
	{
		// Token: 0x06000A2F RID: 2607 RVA: 0x000279A8 File Offset: 0x00025BA8
		public static int WriteToStream(Stream out1, short n)
		{
			LittleEndian.PutShort(out1, n);
			return 2;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x000279B2 File Offset: 0x00025BB2
		public static int WriteToStream(Stream out1, int n)
		{
			LittleEndian.PutInt(n, out1);
			return 4;
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x000279BC File Offset: 0x00025BBC
		[Obsolete]
		public static int WriteToStream(Stream out1, uint n)
		{
			int num = 4;
			byte[] array = new byte[num];
			LittleEndian.PutUInt(array, 0, n);
			out1.Write(array, 0, num);
			return num;
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x000279E4 File Offset: 0x00025BE4
		public static int WriteToStream(Stream out1, long n)
		{
			LittleEndian.PutLong(n, out1);
			return 8;
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x000279F0 File Offset: 0x00025BF0
		public static void WriteUShortToStream(Stream out1, int n)
		{
			int num = n & -65536;
			if (num != 0)
			{
				throw new IllegalPropertySetDataException("Value " + n + " cannot be represented by 2 bytes.");
			}
			LittleEndian.PutUShort(n, out1);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00027A2C File Offset: 0x00025C2C
		public static int WriteUIntToStream(Stream out1, uint n)
		{
			ulong num = (ulong)n & 18446744069414584320UL;
			if (num != 0UL && num != 18446744069414584320UL)
			{
				throw new IllegalPropertySetDataException("Value " + n + " cannot be represented by 4 bytes.");
			}
			LittleEndian.PutUInt((long)((ulong)n), out1);
			return 4;
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00027A7C File Offset: 0x00025C7C
		public static int WriteToStream(Stream out1, ClassID n)
		{
			byte[] array = new byte[16];
			n.Write(array, 0);
			out1.Write(array, 0, array.Length);
			return array.Length;
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00027AA8 File Offset: 0x00025CA8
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

		// Token: 0x06000A37 RID: 2615 RVA: 0x00027B1C File Offset: 0x00025D1C
		public static int WriteToStream(Stream out1, double n)
		{
			LittleEndian.PutDouble(n, out1);
			return 8;
		}
	}
}
