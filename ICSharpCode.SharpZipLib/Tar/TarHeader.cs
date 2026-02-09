using System;
using System.Text;

namespace ICSharpCode.SharpZipLib.Tar
{
	// Token: 0x02000034 RID: 52
	public class TarHeader : ICloneable
	{
		// Token: 0x060001CE RID: 462 RVA: 0x0000B678 File Offset: 0x0000A678
		public TarHeader()
		{
			this.Magic = "ustar ";
			this.Version = " ";
			this.Name = "";
			this.LinkName = "";
			this.UserId = TarHeader.defaultUserId;
			this.GroupId = TarHeader.defaultGroupId;
			this.UserName = TarHeader.defaultUser;
			this.GroupName = TarHeader.defaultGroupName;
			this.Size = 0L;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000B6EC File Offset: 0x0000A6EC
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000B700 File Offset: 0x0000A700
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.name = value;
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000B724 File Offset: 0x0000A724
		[Obsolete("Use the Name property instead", true)]
		public string GetName()
		{
			return this.name;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000B738 File Offset: 0x0000A738
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x0000B74C File Offset: 0x0000A74C
		public int Mode
		{
			get
			{
				return this.mode;
			}
			set
			{
				this.mode = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000B760 File Offset: 0x0000A760
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x0000B774 File Offset: 0x0000A774
		public int UserId
		{
			get
			{
				return this.userId;
			}
			set
			{
				this.userId = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000B788 File Offset: 0x0000A788
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000B79C File Offset: 0x0000A79C
		public int GroupId
		{
			get
			{
				return this.groupId;
			}
			set
			{
				this.groupId = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000B7B0 File Offset: 0x0000A7B0
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000B7C4 File Offset: 0x0000A7C4
		public long Size
		{
			get
			{
				return this.size;
			}
			set
			{
				if (value < 0L)
				{
					throw new ArgumentOutOfRangeException("value", "Cannot be less than zero");
				}
				this.size = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000B7F0 File Offset: 0x0000A7F0
		// (set) Token: 0x060001DB RID: 475 RVA: 0x0000B804 File Offset: 0x0000A804
		public DateTime ModTime
		{
			get
			{
				return this.modTime;
			}
			set
			{
				if (value < TarHeader.dateTime1970)
				{
					throw new ArgumentOutOfRangeException("value", "ModTime cannot be before Jan 1st 1970");
				}
				this.modTime = new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000B864 File Offset: 0x0000A864
		public int Checksum
		{
			get
			{
				return this.checksum;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000B878 File Offset: 0x0000A878
		public bool IsChecksumValid
		{
			get
			{
				return this.isChecksumValid;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000B88C File Offset: 0x0000A88C
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000B8A0 File Offset: 0x0000A8A0
		public byte TypeFlag
		{
			get
			{
				return this.typeFlag;
			}
			set
			{
				this.typeFlag = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000B8B4 File Offset: 0x0000A8B4
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000B8C8 File Offset: 0x0000A8C8
		public string LinkName
		{
			get
			{
				return this.linkName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.linkName = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000B8EC File Offset: 0x0000A8EC
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000B900 File Offset: 0x0000A900
		public string Magic
		{
			get
			{
				return this.magic;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.magic = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000B924 File Offset: 0x0000A924
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000B938 File Offset: 0x0000A938
		public string Version
		{
			get
			{
				return this.version;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.version = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000B95C File Offset: 0x0000A95C
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000B970 File Offset: 0x0000A970
		public string UserName
		{
			get
			{
				return this.userName;
			}
			set
			{
				if (value != null)
				{
					this.userName = value.Substring(0, Math.Min(32, value.Length));
					return;
				}
				string text = Environment.UserName;
				if (text.Length > 32)
				{
					text = text.Substring(0, 32);
				}
				this.userName = text;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000B9BC File Offset: 0x0000A9BC
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000B9D0 File Offset: 0x0000A9D0
		public string GroupName
		{
			get
			{
				return this.groupName;
			}
			set
			{
				if (value == null)
				{
					this.groupName = "None";
					return;
				}
				this.groupName = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B9F4 File Offset: 0x0000A9F4
		// (set) Token: 0x060001EB RID: 491 RVA: 0x0000BA08 File Offset: 0x0000AA08
		public int DevMajor
		{
			get
			{
				return this.devMajor;
			}
			set
			{
				this.devMajor = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000BA1C File Offset: 0x0000AA1C
		// (set) Token: 0x060001ED RID: 493 RVA: 0x0000BA30 File Offset: 0x0000AA30
		public int DevMinor
		{
			get
			{
				return this.devMinor;
			}
			set
			{
				this.devMinor = value;
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000BA44 File Offset: 0x0000AA44
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000BA58 File Offset: 0x0000AA58
		public void ParseBuffer(byte[] header)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			int num = 0;
			this.name = TarHeader.ParseName(header, num, 100).ToString();
			num += 100;
			this.mode = (int)TarHeader.ParseOctal(header, num, 8);
			num += 8;
			this.UserId = (int)TarHeader.ParseOctal(header, num, 8);
			num += 8;
			this.GroupId = (int)TarHeader.ParseOctal(header, num, 8);
			num += 8;
			this.Size = TarHeader.ParseOctal(header, num, 12);
			num += 12;
			this.ModTime = TarHeader.GetDateTimeFromCTime(TarHeader.ParseOctal(header, num, 12));
			num += 12;
			this.checksum = (int)TarHeader.ParseOctal(header, num, 8);
			num += 8;
			this.TypeFlag = header[num++];
			this.LinkName = TarHeader.ParseName(header, num, 100).ToString();
			num += 100;
			this.Magic = TarHeader.ParseName(header, num, 6).ToString();
			num += 6;
			this.Version = TarHeader.ParseName(header, num, 2).ToString();
			num += 2;
			this.UserName = TarHeader.ParseName(header, num, 32).ToString();
			num += 32;
			this.GroupName = TarHeader.ParseName(header, num, 32).ToString();
			num += 32;
			this.DevMajor = (int)TarHeader.ParseOctal(header, num, 8);
			num += 8;
			this.DevMinor = (int)TarHeader.ParseOctal(header, num, 8);
			this.isChecksumValid = (this.Checksum == TarHeader.MakeCheckSum(header));
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000BBC4 File Offset: 0x0000ABC4
		public void WriteHeader(byte[] outBuffer)
		{
			if (outBuffer == null)
			{
				throw new ArgumentNullException("outBuffer");
			}
			int i = 0;
			i = TarHeader.GetNameBytes(this.Name, outBuffer, i, 100);
			i = TarHeader.GetOctalBytes((long)this.mode, outBuffer, i, 8);
			i = TarHeader.GetOctalBytes((long)this.UserId, outBuffer, i, 8);
			i = TarHeader.GetOctalBytes((long)this.GroupId, outBuffer, i, 8);
			i = TarHeader.GetLongOctalBytes(this.Size, outBuffer, i, 12);
			i = TarHeader.GetLongOctalBytes((long)TarHeader.GetCTime(this.ModTime), outBuffer, i, 12);
			int offset = i;
			for (int j = 0; j < 8; j++)
			{
				outBuffer[i++] = 32;
			}
			outBuffer[i++] = this.TypeFlag;
			i = TarHeader.GetNameBytes(this.LinkName, outBuffer, i, 100);
			i = TarHeader.GetAsciiBytes(this.Magic, 0, outBuffer, i, 6);
			i = TarHeader.GetNameBytes(this.Version, outBuffer, i, 2);
			i = TarHeader.GetNameBytes(this.UserName, outBuffer, i, 32);
			i = TarHeader.GetNameBytes(this.GroupName, outBuffer, i, 32);
			if (this.TypeFlag == 51 || this.TypeFlag == 52)
			{
				i = TarHeader.GetOctalBytes((long)this.DevMajor, outBuffer, i, 8);
				i = TarHeader.GetOctalBytes((long)this.DevMinor, outBuffer, i, 8);
			}
			while (i < outBuffer.Length)
			{
				outBuffer[i++] = 0;
			}
			this.checksum = TarHeader.ComputeCheckSum(outBuffer);
			TarHeader.GetCheckSumOctalBytes((long)this.checksum, outBuffer, offset, 8);
			this.isChecksumValid = true;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000BD24 File Offset: 0x0000AD24
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000BD3C File Offset: 0x0000AD3C
		public override bool Equals(object obj)
		{
			TarHeader tarHeader = obj as TarHeader;
			return tarHeader != null && (this.name == tarHeader.name && this.mode == tarHeader.mode && this.UserId == tarHeader.UserId && this.GroupId == tarHeader.GroupId && this.Size == tarHeader.Size && this.ModTime == tarHeader.ModTime && this.Checksum == tarHeader.Checksum && this.TypeFlag == tarHeader.TypeFlag && this.LinkName == tarHeader.LinkName && this.Magic == tarHeader.Magic && this.Version == tarHeader.Version && this.UserName == tarHeader.UserName && this.GroupName == tarHeader.GroupName && this.DevMajor == tarHeader.DevMajor) && this.DevMinor == tarHeader.DevMinor;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000BE6C File Offset: 0x0000AE6C
		internal static void SetValueDefaults(int userId, string userName, int groupId, string groupName)
		{
			TarHeader.userIdAsSet = userId;
			TarHeader.defaultUserId = userId;
			TarHeader.userNameAsSet = userName;
			TarHeader.defaultUser = userName;
			TarHeader.groupIdAsSet = groupId;
			TarHeader.defaultGroupId = groupId;
			TarHeader.groupNameAsSet = groupName;
			TarHeader.defaultGroupName = groupName;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000BEAC File Offset: 0x0000AEAC
		internal static void RestoreSetValues()
		{
			TarHeader.defaultUserId = TarHeader.userIdAsSet;
			TarHeader.defaultUser = TarHeader.userNameAsSet;
			TarHeader.defaultGroupId = TarHeader.groupIdAsSet;
			TarHeader.defaultGroupName = TarHeader.groupNameAsSet;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000BEE4 File Offset: 0x0000AEE4
		public static long ParseOctal(byte[] header, int offset, int length)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			long num = 0L;
			bool flag = true;
			int num2 = offset + length;
			int num3 = offset;
			while (num3 < num2 && header[num3] != 0)
			{
				if (header[num3] != 32 && header[num3] != 48)
				{
					goto IL_38;
				}
				if (!flag)
				{
					if (header[num3] != 32)
					{
						goto IL_38;
					}
					break;
				}
				IL_46:
				num3++;
				continue;
				IL_38:
				flag = false;
				num = (num << 3) + (long)(header[num3] - 48);
				goto IL_46;
			}
			return num;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000BF40 File Offset: 0x0000AF40
		public static StringBuilder ParseName(byte[] header, int offset, int length)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "Cannot be less than zero");
			}
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length", "Cannot be less than zero");
			}
			if (offset + length > header.Length)
			{
				throw new ArgumentException("Exceeds header size", "length");
			}
			StringBuilder stringBuilder = new StringBuilder(length);
			int num = offset;
			while (num < offset + length && header[num] != 0)
			{
				stringBuilder.Append((char)header[num]);
				num++;
			}
			return stringBuilder;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000BFC0 File Offset: 0x0000AFC0
		public static int GetNameBytes(StringBuilder name, int nameOffset, byte[] buffer, int bufferOffset, int length)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			return TarHeader.GetNameBytes(name.ToString(), nameOffset, buffer, bufferOffset, length);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000BFFC File Offset: 0x0000AFFC
		public static int GetNameBytes(string name, int nameOffset, byte[] buffer, int bufferOffset, int length)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int i;
			for (i = 0; i < length - 1; i++)
			{
				if (nameOffset + i >= name.Length)
				{
					break;
				}
				buffer[bufferOffset + i] = (byte)name[nameOffset + i];
			}
			while (i < length)
			{
				buffer[bufferOffset + i] = 0;
				i++;
			}
			return bufferOffset + length;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000C064 File Offset: 0x0000B064
		public static int GetNameBytes(StringBuilder name, byte[] buffer, int offset, int length)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			return TarHeader.GetNameBytes(name.ToString(), 0, buffer, offset, length);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000C09C File Offset: 0x0000B09C
		public static int GetNameBytes(string name, byte[] buffer, int offset, int length)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			return TarHeader.GetNameBytes(name, 0, buffer, offset, length);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000C0D0 File Offset: 0x0000B0D0
		public static int GetAsciiBytes(string toAdd, int nameOffset, byte[] buffer, int bufferOffset, int length)
		{
			if (toAdd == null)
			{
				throw new ArgumentNullException("toAdd");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = 0;
			while (num < length && nameOffset + num < toAdd.Length)
			{
				buffer[bufferOffset + num] = (byte)toAdd[nameOffset + num];
				num++;
			}
			return bufferOffset + length;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000C124 File Offset: 0x0000B124
		public static int GetOctalBytes(long value, byte[] buffer, int offset, int length)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int i = length - 1;
			buffer[offset + i] = 0;
			i--;
			if (value > 0L)
			{
				long num = value;
				while (i >= 0)
				{
					if (num <= 0L)
					{
						break;
					}
					buffer[offset + i] = 48 + (byte)(num & 7L);
					num >>= 3;
					i--;
				}
			}
			while (i >= 0)
			{
				buffer[offset + i] = 48;
				i--;
			}
			return offset + length;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000C18C File Offset: 0x0000B18C
		public static int GetLongOctalBytes(long value, byte[] buffer, int offset, int length)
		{
			return TarHeader.GetOctalBytes(value, buffer, offset, length);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000C1A4 File Offset: 0x0000B1A4
		private static int GetCheckSumOctalBytes(long value, byte[] buffer, int offset, int length)
		{
			TarHeader.GetOctalBytes(value, buffer, offset, length - 1);
			return offset + length;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000C1C0 File Offset: 0x0000B1C0
		private static int ComputeCheckSum(byte[] buffer)
		{
			int num = 0;
			for (int i = 0; i < buffer.Length; i++)
			{
				num += (int)buffer[i];
			}
			return num;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000C1E4 File Offset: 0x0000B1E4
		private static int MakeCheckSum(byte[] buffer)
		{
			int num = 0;
			for (int i = 0; i < 148; i++)
			{
				num += (int)buffer[i];
			}
			for (int j = 0; j < 8; j++)
			{
				num += 32;
			}
			for (int k = 156; k < buffer.Length; k++)
			{
				num += (int)buffer[k];
			}
			return num;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000C234 File Offset: 0x0000B234
		private static int GetCTime(DateTime dateTime)
		{
			return (int)((dateTime.Ticks - TarHeader.dateTime1970.Ticks) / 10000000L);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000C260 File Offset: 0x0000B260
		private static DateTime GetDateTimeFromCTime(long ticks)
		{
			DateTime result;
			try
			{
				result = new DateTime(TarHeader.dateTime1970.Ticks + ticks * 10000000L);
			}
			catch (ArgumentOutOfRangeException)
			{
				result = TarHeader.dateTime1970;
			}
			return result;
		}

		// Token: 0x040000E5 RID: 229
		public const int NAMELEN = 100;

		// Token: 0x040000E6 RID: 230
		public const int MODELEN = 8;

		// Token: 0x040000E7 RID: 231
		public const int UIDLEN = 8;

		// Token: 0x040000E8 RID: 232
		public const int GIDLEN = 8;

		// Token: 0x040000E9 RID: 233
		public const int CHKSUMLEN = 8;

		// Token: 0x040000EA RID: 234
		public const int CHKSUMOFS = 148;

		// Token: 0x040000EB RID: 235
		public const int SIZELEN = 12;

		// Token: 0x040000EC RID: 236
		public const int MAGICLEN = 6;

		// Token: 0x040000ED RID: 237
		public const int VERSIONLEN = 2;

		// Token: 0x040000EE RID: 238
		public const int MODTIMELEN = 12;

		// Token: 0x040000EF RID: 239
		public const int UNAMELEN = 32;

		// Token: 0x040000F0 RID: 240
		public const int GNAMELEN = 32;

		// Token: 0x040000F1 RID: 241
		public const int DEVLEN = 8;

		// Token: 0x040000F2 RID: 242
		public const byte LF_OLDNORM = 0;

		// Token: 0x040000F3 RID: 243
		public const byte LF_NORMAL = 48;

		// Token: 0x040000F4 RID: 244
		public const byte LF_LINK = 49;

		// Token: 0x040000F5 RID: 245
		public const byte LF_SYMLINK = 50;

		// Token: 0x040000F6 RID: 246
		public const byte LF_CHR = 51;

		// Token: 0x040000F7 RID: 247
		public const byte LF_BLK = 52;

		// Token: 0x040000F8 RID: 248
		public const byte LF_DIR = 53;

		// Token: 0x040000F9 RID: 249
		public const byte LF_FIFO = 54;

		// Token: 0x040000FA RID: 250
		public const byte LF_CONTIG = 55;

		// Token: 0x040000FB RID: 251
		public const byte LF_GHDR = 103;

		// Token: 0x040000FC RID: 252
		public const byte LF_XHDR = 120;

		// Token: 0x040000FD RID: 253
		public const byte LF_ACL = 65;

		// Token: 0x040000FE RID: 254
		public const byte LF_GNU_DUMPDIR = 68;

		// Token: 0x040000FF RID: 255
		public const byte LF_EXTATTR = 69;

		// Token: 0x04000100 RID: 256
		public const byte LF_META = 73;

		// Token: 0x04000101 RID: 257
		public const byte LF_GNU_LONGLINK = 75;

		// Token: 0x04000102 RID: 258
		public const byte LF_GNU_LONGNAME = 76;

		// Token: 0x04000103 RID: 259
		public const byte LF_GNU_MULTIVOL = 77;

		// Token: 0x04000104 RID: 260
		public const byte LF_GNU_NAMES = 78;

		// Token: 0x04000105 RID: 261
		public const byte LF_GNU_SPARSE = 83;

		// Token: 0x04000106 RID: 262
		public const byte LF_GNU_VOLHDR = 86;

		// Token: 0x04000107 RID: 263
		public const string TMAGIC = "ustar ";

		// Token: 0x04000108 RID: 264
		public const string GNU_TMAGIC = "ustar  ";

		// Token: 0x04000109 RID: 265
		private const long timeConversionFactor = 10000000L;

		// Token: 0x0400010A RID: 266
		private static readonly DateTime dateTime1970 = new DateTime(1970, 1, 1, 0, 0, 0, 0);

		// Token: 0x0400010B RID: 267
		private string name;

		// Token: 0x0400010C RID: 268
		private int mode;

		// Token: 0x0400010D RID: 269
		private int userId;

		// Token: 0x0400010E RID: 270
		private int groupId;

		// Token: 0x0400010F RID: 271
		private long size;

		// Token: 0x04000110 RID: 272
		private DateTime modTime;

		// Token: 0x04000111 RID: 273
		private int checksum;

		// Token: 0x04000112 RID: 274
		private bool isChecksumValid;

		// Token: 0x04000113 RID: 275
		private byte typeFlag;

		// Token: 0x04000114 RID: 276
		private string linkName;

		// Token: 0x04000115 RID: 277
		private string magic;

		// Token: 0x04000116 RID: 278
		private string version;

		// Token: 0x04000117 RID: 279
		private string userName;

		// Token: 0x04000118 RID: 280
		private string groupName;

		// Token: 0x04000119 RID: 281
		private int devMajor;

		// Token: 0x0400011A RID: 282
		private int devMinor;

		// Token: 0x0400011B RID: 283
		internal static int userIdAsSet;

		// Token: 0x0400011C RID: 284
		internal static int groupIdAsSet;

		// Token: 0x0400011D RID: 285
		internal static string userNameAsSet;

		// Token: 0x0400011E RID: 286
		internal static string groupNameAsSet = "None";

		// Token: 0x0400011F RID: 287
		internal static int defaultUserId;

		// Token: 0x04000120 RID: 288
		internal static int defaultGroupId;

		// Token: 0x04000121 RID: 289
		internal static string defaultGroupName = "None";

		// Token: 0x04000122 RID: 290
		internal static string defaultUser;
	}
}
