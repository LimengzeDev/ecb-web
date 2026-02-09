using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000053 RID: 83
	public class ZipEntry : ICloneable
	{
		// Token: 0x0600031E RID: 798 RVA: 0x000127A4 File Offset: 0x000117A4
		public ZipEntry(string name) : this(name, 0, 51, CompressionMethod.Deflated)
		{
		}

		// Token: 0x0600031F RID: 799 RVA: 0x000127BC File Offset: 0x000117BC
		internal ZipEntry(string name, int versionRequiredToExtract) : this(name, versionRequiredToExtract, 51, CompressionMethod.Deflated)
		{
		}

		// Token: 0x06000320 RID: 800 RVA: 0x000127D4 File Offset: 0x000117D4
		internal ZipEntry(string name, int versionRequiredToExtract, int madeByInfo, CompressionMethod method)
		{
			this.externalFileAttributes = -1;
			this.method = CompressionMethod.Deflated;
			this.zipFileIndex = -1L;
			base..ctor();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length > 65535)
			{
				throw new ArgumentException("Name is too long", "name");
			}
			if (versionRequiredToExtract != 0 && versionRequiredToExtract < 10)
			{
				throw new ArgumentOutOfRangeException("versionRequiredToExtract");
			}
			this.DateTime = DateTime.Now;
			this.name = name;
			this.versionMadeBy = (ushort)madeByInfo;
			this.versionToExtract = (ushort)versionRequiredToExtract;
			this.method = method;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00012868 File Offset: 0x00011868
		[Obsolete("Use Clone instead")]
		public ZipEntry(ZipEntry entry)
		{
			this.externalFileAttributes = -1;
			this.method = CompressionMethod.Deflated;
			this.zipFileIndex = -1L;
			base..ctor();
			if (entry == null)
			{
				throw new ArgumentNullException("entry");
			}
			this.known = entry.known;
			this.name = entry.name;
			this.size = entry.size;
			this.compressedSize = entry.compressedSize;
			this.crc = entry.crc;
			this.dosTime = entry.dosTime;
			this.method = entry.method;
			this.comment = entry.comment;
			this.versionToExtract = entry.versionToExtract;
			this.versionMadeBy = entry.versionMadeBy;
			this.externalFileAttributes = entry.externalFileAttributes;
			this.flags = entry.flags;
			this.zipFileIndex = entry.zipFileIndex;
			this.offset = entry.offset;
			this.forceZip64_ = entry.forceZip64_;
			if (entry.extra != null)
			{
				this.extra = new byte[entry.extra.Length];
				Array.Copy(entry.extra, 0, this.extra, 0, entry.extra.Length);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0001298C File Offset: 0x0001198C
		public bool HasCrc
		{
			get
			{
				return (this.known & ZipEntry.Known.Crc) != (ZipEntry.Known)0;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000323 RID: 803 RVA: 0x000129A8 File Offset: 0x000119A8
		// (set) Token: 0x06000324 RID: 804 RVA: 0x000129C4 File Offset: 0x000119C4
		public bool IsCrypted
		{
			get
			{
				return (this.flags & 1) != 0;
			}
			set
			{
				if (value)
				{
					this.flags |= 1;
					return;
				}
				this.flags &= -2;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000325 RID: 805 RVA: 0x000129F4 File Offset: 0x000119F4
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00012A14 File Offset: 0x00011A14
		public bool IsUnicodeText
		{
			get
			{
				return (this.flags & 2048) != 0;
			}
			set
			{
				if (value)
				{
					this.flags |= 2048;
					return;
				}
				this.flags &= -2049;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00012A4C File Offset: 0x00011A4C
		// (set) Token: 0x06000328 RID: 808 RVA: 0x00012A60 File Offset: 0x00011A60
		internal byte CryptoCheckValue
		{
			get
			{
				return this.cryptoCheckValue_;
			}
			set
			{
				this.cryptoCheckValue_ = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00012A74 File Offset: 0x00011A74
		// (set) Token: 0x0600032A RID: 810 RVA: 0x00012A88 File Offset: 0x00011A88
		public int Flags
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00012A9C File Offset: 0x00011A9C
		// (set) Token: 0x0600032C RID: 812 RVA: 0x00012AB0 File Offset: 0x00011AB0
		public long ZipFileIndex
		{
			get
			{
				return this.zipFileIndex;
			}
			set
			{
				this.zipFileIndex = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600032D RID: 813 RVA: 0x00012AC4 File Offset: 0x00011AC4
		// (set) Token: 0x0600032E RID: 814 RVA: 0x00012AD8 File Offset: 0x00011AD8
		public long Offset
		{
			get
			{
				return this.offset;
			}
			set
			{
				this.offset = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00012AEC File Offset: 0x00011AEC
		// (set) Token: 0x06000330 RID: 816 RVA: 0x00012B10 File Offset: 0x00011B10
		public int ExternalFileAttributes
		{
			get
			{
				if ((this.known & ZipEntry.Known.ExternalAttributes) == (ZipEntry.Known)0)
				{
					return -1;
				}
				return this.externalFileAttributes;
			}
			set
			{
				this.externalFileAttributes = value;
				this.known |= ZipEntry.Known.ExternalAttributes;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00012B34 File Offset: 0x00011B34
		public int VersionMadeBy
		{
			get
			{
				return (int)(this.versionMadeBy & 255);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00012B50 File Offset: 0x00011B50
		public bool IsDOSEntry
		{
			get
			{
				return this.HostSystem == 0 || this.HostSystem == 10;
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00012B74 File Offset: 0x00011B74
		private bool HasDosAttributes(int attributes)
		{
			bool result = false;
			if ((this.known & ZipEntry.Known.ExternalAttributes) != (ZipEntry.Known)0 && (this.HostSystem == 0 || this.HostSystem == 10) && (this.ExternalFileAttributes & attributes) == attributes)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00012BB0 File Offset: 0x00011BB0
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00012BCC File Offset: 0x00011BCC
		public int HostSystem
		{
			get
			{
				return this.versionMadeBy >> 8 & 255;
			}
			set
			{
				this.versionMadeBy &= 255;
				this.versionMadeBy |= (ushort)((value & 255) << 8);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00012C04 File Offset: 0x00011C04
		public int Version
		{
			get
			{
				if (this.versionToExtract != 0)
				{
					return (int)this.versionToExtract;
				}
				int result = 10;
				if (this.AESKeySize > 0)
				{
					result = 51;
				}
				else if (this.CentralHeaderRequiresZip64)
				{
					result = 45;
				}
				else if (CompressionMethod.Deflated == this.method)
				{
					result = 20;
				}
				else if (this.IsDirectory)
				{
					result = 20;
				}
				else if (this.IsCrypted)
				{
					result = 20;
				}
				else if (this.HasDosAttributes(8))
				{
					result = 11;
				}
				return result;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00012C74 File Offset: 0x00011C74
		public bool CanDecompress
		{
			get
			{
				return this.Version <= 51 && (this.Version == 10 || this.Version == 11 || this.Version == 20 || this.Version == 45 || this.Version == 51) && this.IsCompressionMethodSupported();
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00012CC8 File Offset: 0x00011CC8
		public void ForceZip64()
		{
			this.forceZip64_ = true;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00012CDC File Offset: 0x00011CDC
		public bool IsZip64Forced()
		{
			return this.forceZip64_;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00012CF0 File Offset: 0x00011CF0
		public bool LocalHeaderRequiresZip64
		{
			get
			{
				bool flag = this.forceZip64_;
				if (!flag)
				{
					ulong num = this.compressedSize;
					if (this.versionToExtract == 0 && this.IsCrypted)
					{
						num += 12UL;
					}
					flag = ((this.size >= (ulong)-1 || num >= (ulong)-1) && (this.versionToExtract == 0 || this.versionToExtract >= 45));
				}
				return flag;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00012D50 File Offset: 0x00011D50
		public bool CentralHeaderRequiresZip64
		{
			get
			{
				return this.LocalHeaderRequiresZip64 || this.offset >= (long)((ulong)-1);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00012D74 File Offset: 0x00011D74
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00012D98 File Offset: 0x00011D98
		public long DosTime
		{
			get
			{
				if ((this.known & ZipEntry.Known.Time) == (ZipEntry.Known)0)
				{
					return 0L;
				}
				return (long)((ulong)this.dosTime);
			}
			set
			{
				this.dosTime = (uint)value;
				this.known |= ZipEntry.Known.Time;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00012DBC File Offset: 0x00011DBC
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00012E60 File Offset: 0x00011E60
		public DateTime DateTime
		{
			get
			{
				uint second = Math.Min(59U, 2U * (this.dosTime & 31U));
				uint minute = Math.Min(59U, this.dosTime >> 5 & 63U);
				uint hour = Math.Min(23U, this.dosTime >> 11 & 31U);
				uint month = Math.Max(1U, Math.Min(12U, this.dosTime >> 21 & 15U));
				uint year = (this.dosTime >> 25 & 127U) + 1980U;
				int day = Math.Max(1, Math.Min(DateTime.DaysInMonth((int)year, (int)month), (int)(this.dosTime >> 16 & 31U)));
				return new DateTime((int)year, (int)month, day, (int)hour, (int)minute, (int)second);
			}
			set
			{
				uint num = (uint)value.Year;
				uint num2 = (uint)value.Month;
				uint num3 = (uint)value.Day;
				uint num4 = (uint)value.Hour;
				uint num5 = (uint)value.Minute;
				uint num6 = (uint)value.Second;
				if (num < 1980U)
				{
					num = 1980U;
					num2 = 1U;
					num3 = 1U;
					num4 = 0U;
					num5 = 0U;
					num6 = 0U;
				}
				else if (num > 2107U)
				{
					num = 2107U;
					num2 = 12U;
					num3 = 31U;
					num4 = 23U;
					num5 = 59U;
					num6 = 59U;
				}
				this.DosTime = (long)((ulong)((num - 1980U & 127U) << 25 | num2 << 21 | num3 << 16 | num4 << 11 | num5 << 5 | num6 >> 1));
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00012F08 File Offset: 0x00011F08
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00012F1C File Offset: 0x00011F1C
		// (set) Token: 0x06000342 RID: 834 RVA: 0x00012F40 File Offset: 0x00011F40
		public long Size
		{
			get
			{
				if ((this.known & ZipEntry.Known.Size) == (ZipEntry.Known)0)
				{
					return -1L;
				}
				return (long)this.size;
			}
			set
			{
				this.size = (ulong)value;
				this.known |= ZipEntry.Known.Size;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000343 RID: 835 RVA: 0x00012F64 File Offset: 0x00011F64
		// (set) Token: 0x06000344 RID: 836 RVA: 0x00012F88 File Offset: 0x00011F88
		public long CompressedSize
		{
			get
			{
				if ((this.known & ZipEntry.Known.CompressedSize) == (ZipEntry.Known)0)
				{
					return -1L;
				}
				return (long)this.compressedSize;
			}
			set
			{
				this.compressedSize = (ulong)value;
				this.known |= ZipEntry.Known.CompressedSize;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000345 RID: 837 RVA: 0x00012FAC File Offset: 0x00011FAC
		// (set) Token: 0x06000346 RID: 838 RVA: 0x00012FD4 File Offset: 0x00011FD4
		public long Crc
		{
			get
			{
				if ((this.known & ZipEntry.Known.Crc) == (ZipEntry.Known)0)
				{
					return -1L;
				}
				return (long)((ulong)this.crc & (ulong)-1);
			}
			set
			{
				if (((ulong)this.crc & 18446744069414584320UL) != 0UL)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.crc = (uint)value;
				this.known |= ZipEntry.Known.Crc;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000347 RID: 839 RVA: 0x00013018 File Offset: 0x00012018
		// (set) Token: 0x06000348 RID: 840 RVA: 0x0001302C File Offset: 0x0001202C
		public CompressionMethod CompressionMethod
		{
			get
			{
				return this.method;
			}
			set
			{
				if (!ZipEntry.IsCompressionMethodSupported(value))
				{
					throw new NotSupportedException("Compression method not supported");
				}
				this.method = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00013054 File Offset: 0x00012054
		internal CompressionMethod CompressionMethodForHeader
		{
			get
			{
				if (this.AESKeySize <= 0)
				{
					return this.method;
				}
				return CompressionMethod.WinZipAES;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00013074 File Offset: 0x00012074
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00013088 File Offset: 0x00012088
		public byte[] ExtraData
		{
			get
			{
				return this.extra;
			}
			set
			{
				if (value == null)
				{
					this.extra = null;
					return;
				}
				if (value.Length > 65535)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.extra = new byte[value.Length];
				Array.Copy(value, 0, this.extra, 0, value.Length);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600034C RID: 844 RVA: 0x000130D4 File Offset: 0x000120D4
		internal int AESSaltLen
		{
			get
			{
				return this.AESKeySize / 16;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600034D RID: 845 RVA: 0x000130EC File Offset: 0x000120EC
		internal int AESOverheadSize
		{
			get
			{
				return 12 + this.AESSaltLen;
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00013104 File Offset: 0x00012104
		internal void ProcessExtraData(bool localHeader)
		{
			ZipExtraData zipExtraData = new ZipExtraData(this.extra);
			if (zipExtraData.Find(1))
			{
				this.forceZip64_ = true;
				if (zipExtraData.ValueLength < 4)
				{
					throw new ZipException("Extra data extended Zip64 information length is invalid");
				}
				if (localHeader || this.size == (ulong)-1)
				{
					this.size = (ulong)zipExtraData.ReadLong();
				}
				if (localHeader || this.compressedSize == (ulong)-1)
				{
					this.compressedSize = (ulong)zipExtraData.ReadLong();
				}
				if (!localHeader && this.offset == (long)((ulong)-1))
				{
					this.offset = zipExtraData.ReadLong();
				}
			}
			else if ((this.versionToExtract & 255) >= 45 && (this.size == (ulong)-1 || this.compressedSize == (ulong)-1))
			{
				throw new ZipException("Zip64 Extended information required but is missing.");
			}
			if (zipExtraData.Find(10))
			{
				if (zipExtraData.ValueLength < 4)
				{
					throw new ZipException("NTFS Extra data invalid");
				}
				zipExtraData.ReadInt();
				while (zipExtraData.UnreadCount >= 4)
				{
					int num = zipExtraData.ReadShort();
					int num2 = zipExtraData.ReadShort();
					if (num == 1)
					{
						if (num2 >= 24)
						{
							long fileTime = zipExtraData.ReadLong();
							zipExtraData.ReadLong();
							zipExtraData.ReadLong();
							this.DateTime = DateTime.FromFileTime(fileTime);
							break;
						}
						break;
					}
					else
					{
						zipExtraData.Skip(num2);
					}
				}
			}
			else if (zipExtraData.Find(21589))
			{
				int valueLength = zipExtraData.ValueLength;
				int num3 = zipExtraData.ReadByte();
				if ((num3 & 1) != 0 && valueLength >= 5)
				{
					int seconds = zipExtraData.ReadInt();
					this.DateTime = (new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds, 0)).ToLocalTime();
				}
			}
			if (this.method == CompressionMethod.WinZipAES)
			{
				this.ProcessAESExtraData(zipExtraData);
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000132AC File Offset: 0x000122AC
		private void ProcessAESExtraData(ZipExtraData extraData)
		{
			throw new ZipException("AES unsupported");
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000132C4 File Offset: 0x000122C4
		// (set) Token: 0x06000351 RID: 849 RVA: 0x000132D8 File Offset: 0x000122D8
		public string Comment
		{
			get
			{
				return this.comment;
			}
			set
			{
				if (value != null && value.Length > 65535)
				{
					throw new ArgumentOutOfRangeException("value", "cannot exceed 65535");
				}
				this.comment = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0001330C File Offset: 0x0001230C
		public bool IsDirectory
		{
			get
			{
				int length = this.name.Length;
				return (length > 0 && (this.name[length - 1] == '/' || this.name[length - 1] == '\\')) || this.HasDosAttributes(16);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0001335C File Offset: 0x0001235C
		public bool IsFile
		{
			get
			{
				return !this.IsDirectory && !this.HasDosAttributes(8);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00013380 File Offset: 0x00012380
		public bool IsCompressionMethodSupported()
		{
			return ZipEntry.IsCompressionMethodSupported(this.CompressionMethod);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00013398 File Offset: 0x00012398
		public object Clone()
		{
			ZipEntry zipEntry = (ZipEntry)base.MemberwiseClone();
			if (this.extra != null)
			{
				zipEntry.extra = new byte[this.extra.Length];
				Array.Copy(this.extra, 0, zipEntry.extra, 0, this.extra.Length);
			}
			return zipEntry;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000133E8 File Offset: 0x000123E8
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000133FC File Offset: 0x000123FC
		public static bool IsCompressionMethodSupported(CompressionMethod method)
		{
			return method == CompressionMethod.Deflated || method == CompressionMethod.Stored;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00013414 File Offset: 0x00012414
		public static string CleanName(string name)
		{
			if (name == null)
			{
				return string.Empty;
			}
			if (Path.IsPathRooted(name))
			{
				name = name.Substring(Path.GetPathRoot(name).Length);
			}
			name = name.Replace("\\", "/");
			while (name.Length > 0 && name[0] == '/')
			{
				name = name.Remove(0, 1);
			}
			return name;
		}

		// Token: 0x04000271 RID: 625
		internal int AESKeySize;

		// Token: 0x04000272 RID: 626
		private ZipEntry.Known known;

		// Token: 0x04000273 RID: 627
		private int externalFileAttributes;

		// Token: 0x04000274 RID: 628
		private ushort versionMadeBy;

		// Token: 0x04000275 RID: 629
		private string name;

		// Token: 0x04000276 RID: 630
		private ulong size;

		// Token: 0x04000277 RID: 631
		private ulong compressedSize;

		// Token: 0x04000278 RID: 632
		private ushort versionToExtract;

		// Token: 0x04000279 RID: 633
		private uint crc;

		// Token: 0x0400027A RID: 634
		private uint dosTime;

		// Token: 0x0400027B RID: 635
		private CompressionMethod method;

		// Token: 0x0400027C RID: 636
		private byte[] extra;

		// Token: 0x0400027D RID: 637
		private string comment;

		// Token: 0x0400027E RID: 638
		private int flags;

		// Token: 0x0400027F RID: 639
		private long zipFileIndex;

		// Token: 0x04000280 RID: 640
		private long offset;

		// Token: 0x04000281 RID: 641
		private bool forceZip64_;

		// Token: 0x04000282 RID: 642
		private byte cryptoCheckValue_;

		// Token: 0x02000054 RID: 84
		[Flags]
		private enum Known : byte
		{
			// Token: 0x04000284 RID: 644
			None = 0,
			// Token: 0x04000285 RID: 645
			Size = 1,
			// Token: 0x04000286 RID: 646
			CompressedSize = 2,
			// Token: 0x04000287 RID: 647
			Crc = 4,
			// Token: 0x04000288 RID: 648
			Time = 8,
			// Token: 0x04000289 RID: 649
			ExternalAttributes = 16
		}
	}
}
