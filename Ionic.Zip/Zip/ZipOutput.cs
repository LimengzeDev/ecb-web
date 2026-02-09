using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Ionic.Zip
{
	// Token: 0x02000037 RID: 55
	internal class ZipOutput
	{
		// Token: 0x060002EF RID: 751 RVA: 0x00011B8C File Offset: 0x0000FD8C
		public static bool WriteCentralDirectoryStructure(Stream s, ICollection<ZipEntry> entries, uint numSegments, Zip64Option zip64, string comment, Encoding encoding)
		{
			ZipSegmentedStream zipSegmentedStream = s as ZipSegmentedStream;
			if (zipSegmentedStream != null)
			{
				zipSegmentedStream.ContiguousWrite = true;
			}
			MemoryStream memoryStream = new MemoryStream();
			foreach (ZipEntry zipEntry in entries)
			{
				if (zipEntry.IncludedInMostRecentSave)
				{
					zipEntry.WriteCentralDirectoryEntry(memoryStream);
				}
			}
			byte[] array = memoryStream.ToArray();
			s.Write(array, 0, array.Length);
			CountingStream countingStream = s as CountingStream;
			long num = (countingStream != null) ? countingStream.ComputedPosition : s.Position;
			long num2 = num - (long)array.Length;
			uint num3 = (zipSegmentedStream != null) ? zipSegmentedStream.CurrentSegment : 0U;
			long num4 = num - num2;
			int num5 = ZipOutput.CountEntries(entries);
			bool flag = zip64 == Zip64Option.Always || num5 >= 65535 || num4 > (long)((ulong)-1) || num2 > (long)((ulong)-1);
			byte[] array2;
			if (flag)
			{
				if (zip64 == Zip64Option.Default)
				{
					StackFrame stackFrame = new StackFrame(1);
					if (stackFrame.GetMethod().DeclaringType == typeof(ZipFile))
					{
						throw new ZipException("The archive requires a ZIP64 Central Directory. Consider setting the ZipFile.UseZip64WhenSaving property.");
					}
					throw new ZipException("The archive requires a ZIP64 Central Directory. Consider setting the ZipOutputStream.EnableZip64 property.");
				}
				else
				{
					array = ZipOutput.GenZip64EndOfCentralDirectory(num2, num, num5, numSegments);
					array2 = ZipOutput.GenCentralDirectoryFooter(num2, num, zip64, num5, comment, encoding);
					if (num3 != 0U)
					{
						uint value = zipSegmentedStream.ComputeSegment(array.Length + array2.Length);
						int num6 = 16;
						Array.Copy(BitConverter.GetBytes(value), 0, array, num6, 4);
						num6 += 4;
						Array.Copy(BitConverter.GetBytes(value), 0, array, num6, 4);
						num6 = 60;
						Array.Copy(BitConverter.GetBytes(value), 0, array, num6, 4);
						num6 += 4;
						num6 += 8;
						Array.Copy(BitConverter.GetBytes(value), 0, array, num6, 4);
					}
					s.Write(array, 0, array.Length);
				}
			}
			else
			{
				array2 = ZipOutput.GenCentralDirectoryFooter(num2, num, zip64, num5, comment, encoding);
			}
			if (num3 != 0U)
			{
				ushort value2 = (ushort)zipSegmentedStream.ComputeSegment(array2.Length);
				int num7 = 4;
				Array.Copy(BitConverter.GetBytes(value2), 0, array2, num7, 2);
				num7 += 2;
				Array.Copy(BitConverter.GetBytes(value2), 0, array2, num7, 2);
				num7 += 2;
			}
			s.Write(array2, 0, array2.Length);
			if (zipSegmentedStream != null)
			{
				zipSegmentedStream.ContiguousWrite = false;
			}
			return flag;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00011DFC File Offset: 0x0000FFFC
		private static byte[] GenCentralDirectoryFooter(long StartOfCentralDirectory, long EndOfCentralDirectory, Zip64Option zip64, int entryCount, string comment, Encoding encoding)
		{
			int num = 22;
			byte[] array = null;
			short num2 = 0;
			if (comment != null && comment.Length != 0)
			{
				array = encoding.GetBytes(comment);
				num2 = (short)array.Length;
			}
			num += (int)num2;
			byte[] array2 = new byte[num];
			int num3 = 0;
			byte[] bytes = BitConverter.GetBytes(101010256U);
			Array.Copy(bytes, 0, array2, num3, 4);
			num3 += 4;
			array2[num3++] = 0;
			array2[num3++] = 0;
			array2[num3++] = 0;
			array2[num3++] = 0;
			if (entryCount >= 65535 || zip64 == Zip64Option.Always)
			{
				for (int i = 0; i < 4; i++)
				{
					array2[num3++] = byte.MaxValue;
				}
			}
			else
			{
				array2[num3++] = (byte)(entryCount & 255);
				array2[num3++] = (byte)((entryCount & 65280) >> 8);
				array2[num3++] = (byte)(entryCount & 255);
				array2[num3++] = (byte)((entryCount & 65280) >> 8);
			}
			long num4 = EndOfCentralDirectory - StartOfCentralDirectory;
			if (num4 >= (long)((ulong)-1) || StartOfCentralDirectory >= (long)((ulong)-1))
			{
				for (int i = 0; i < 8; i++)
				{
					array2[num3++] = byte.MaxValue;
				}
			}
			else
			{
				array2[num3++] = (byte)(num4 & 255L);
				array2[num3++] = (byte)((num4 & 65280L) >> 8);
				array2[num3++] = (byte)((num4 & 16711680L) >> 16);
				array2[num3++] = (byte)((num4 & (long)((ulong)-16777216)) >> 24);
				array2[num3++] = (byte)(StartOfCentralDirectory & 255L);
				array2[num3++] = (byte)((StartOfCentralDirectory & 65280L) >> 8);
				array2[num3++] = (byte)((StartOfCentralDirectory & 16711680L) >> 16);
				array2[num3++] = (byte)((StartOfCentralDirectory & (long)((ulong)-16777216)) >> 24);
			}
			if (comment == null || comment.Length == 0)
			{
				array2[num3++] = 0;
				array2[num3++] = 0;
			}
			else
			{
				if ((int)num2 + num3 + 2 > array2.Length)
				{
					num2 = (short)(array2.Length - num3 - 2);
				}
				array2[num3++] = (byte)(num2 & 255);
				array2[num3++] = (byte)(((int)num2 & 65280) >> 8);
				if (num2 != 0)
				{
					int i = 0;
					while (i < (int)num2 && num3 + i < array2.Length)
					{
						array2[num3 + i] = array[i];
						i++;
					}
					num3 += i;
				}
			}
			return array2;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0001209C File Offset: 0x0001029C
		private static byte[] GenZip64EndOfCentralDirectory(long StartOfCentralDirectory, long EndOfCentralDirectory, int entryCount, uint numSegments)
		{
			byte[] array = new byte[76];
			int num = 0;
			byte[] bytes = BitConverter.GetBytes(101075792U);
			Array.Copy(bytes, 0, array, num, 4);
			num += 4;
			long value = 44L;
			Array.Copy(BitConverter.GetBytes(value), 0, array, num, 8);
			num += 8;
			array[num++] = 45;
			array[num++] = 0;
			array[num++] = 45;
			array[num++] = 0;
			for (int i = 0; i < 8; i++)
			{
				array[num++] = 0;
			}
			long value2 = (long)entryCount;
			Array.Copy(BitConverter.GetBytes(value2), 0, array, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(value2), 0, array, num, 8);
			num += 8;
			long value3 = EndOfCentralDirectory - StartOfCentralDirectory;
			Array.Copy(BitConverter.GetBytes(value3), 0, array, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(StartOfCentralDirectory), 0, array, num, 8);
			num += 8;
			bytes = BitConverter.GetBytes(117853008U);
			Array.Copy(bytes, 0, array, num, 4);
			num += 4;
			uint value4 = (numSegments == 0U) ? 0U : (numSegments - 1U);
			Array.Copy(BitConverter.GetBytes(value4), 0, array, num, 4);
			num += 4;
			Array.Copy(BitConverter.GetBytes(EndOfCentralDirectory), 0, array, num, 8);
			num += 8;
			Array.Copy(BitConverter.GetBytes(numSegments - 1U), 0, array, num, 4);
			num += 4;
			return array;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000121E4 File Offset: 0x000103E4
		private static int CountEntries(ICollection<ZipEntry> _entries)
		{
			int num = 0;
			foreach (ZipEntry zipEntry in _entries)
			{
				if (zipEntry.IncludedInMostRecentSave)
				{
					num++;
				}
			}
			return num;
		}
	}
}
