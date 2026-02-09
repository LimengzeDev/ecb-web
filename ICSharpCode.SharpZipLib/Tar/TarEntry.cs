using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Tar
{
	// Token: 0x02000033 RID: 51
	public class TarEntry : ICloneable
	{
		// Token: 0x060001AD RID: 429 RVA: 0x0000B05C File Offset: 0x0000A05C
		private TarEntry()
		{
			this.header = new TarHeader();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000B07C File Offset: 0x0000A07C
		public TarEntry(byte[] headerBuffer)
		{
			this.header = new TarHeader();
			this.header.ParseBuffer(headerBuffer);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000B0A8 File Offset: 0x0000A0A8
		public TarEntry(TarHeader header)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			this.header = (TarHeader)header.Clone();
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000B0DC File Offset: 0x0000A0DC
		public object Clone()
		{
			return new TarEntry
			{
				file = this.file,
				header = (TarHeader)this.header.Clone(),
				Name = this.Name
			};
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000B120 File Offset: 0x0000A120
		public static TarEntry CreateTarEntry(string name)
		{
			TarEntry tarEntry = new TarEntry();
			TarEntry.NameTarHeader(tarEntry.header, name);
			return tarEntry;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000B140 File Offset: 0x0000A140
		public static TarEntry CreateEntryFromFile(string fileName)
		{
			TarEntry tarEntry = new TarEntry();
			tarEntry.GetFileTarHeader(tarEntry.header, fileName);
			return tarEntry;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000B164 File Offset: 0x0000A164
		public override bool Equals(object obj)
		{
			TarEntry tarEntry = obj as TarEntry;
			return tarEntry != null && this.Name.Equals(tarEntry.Name);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000B190 File Offset: 0x0000A190
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000B1A8 File Offset: 0x0000A1A8
		public bool IsDescendent(TarEntry toTest)
		{
			if (toTest == null)
			{
				throw new ArgumentNullException("toTest");
			}
			return toTest.Name.StartsWith(this.Name);
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000B1D4 File Offset: 0x0000A1D4
		public TarHeader TarHeader
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000B1E8 File Offset: 0x0000A1E8
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000B200 File Offset: 0x0000A200
		public string Name
		{
			get
			{
				return this.header.Name;
			}
			set
			{
				this.header.Name = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000B21C File Offset: 0x0000A21C
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000B234 File Offset: 0x0000A234
		public int UserId
		{
			get
			{
				return this.header.UserId;
			}
			set
			{
				this.header.UserId = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000B250 File Offset: 0x0000A250
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000B268 File Offset: 0x0000A268
		public int GroupId
		{
			get
			{
				return this.header.GroupId;
			}
			set
			{
				this.header.GroupId = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000B284 File Offset: 0x0000A284
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000B29C File Offset: 0x0000A29C
		public string UserName
		{
			get
			{
				return this.header.UserName;
			}
			set
			{
				this.header.UserName = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000B2B8 File Offset: 0x0000A2B8
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000B2D0 File Offset: 0x0000A2D0
		public string GroupName
		{
			get
			{
				return this.header.GroupName;
			}
			set
			{
				this.header.GroupName = value;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000B2EC File Offset: 0x0000A2EC
		public void SetIds(int userId, int groupId)
		{
			this.UserId = userId;
			this.GroupId = groupId;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000B308 File Offset: 0x0000A308
		public void SetNames(string userName, string groupName)
		{
			this.UserName = userName;
			this.GroupName = groupName;
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000B324 File Offset: 0x0000A324
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000B33C File Offset: 0x0000A33C
		public DateTime ModTime
		{
			get
			{
				return this.header.ModTime;
			}
			set
			{
				this.header.ModTime = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000B358 File Offset: 0x0000A358
		public string File
		{
			get
			{
				return this.file;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000B36C File Offset: 0x0000A36C
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000B384 File Offset: 0x0000A384
		public long Size
		{
			get
			{
				return this.header.Size;
			}
			set
			{
				this.header.Size = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000B3A0 File Offset: 0x0000A3A0
		public bool IsDirectory
		{
			get
			{
				if (this.file != null)
				{
					return Directory.Exists(this.file);
				}
				return this.header != null && (this.header.TypeFlag == 53 || this.Name.EndsWith("/"));
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000B3F0 File Offset: 0x0000A3F0
		public void GetFileTarHeader(TarHeader header, string file)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.file = file;
			string text = file;
			if (text.IndexOf(Environment.CurrentDirectory) == 0)
			{
				text = text.Substring(Environment.CurrentDirectory.Length);
			}
			text = text.Replace(Path.DirectorySeparatorChar, '/');
			while (text.StartsWith("/"))
			{
				text = text.Substring(1);
			}
			header.LinkName = string.Empty;
			header.Name = text;
			if (Directory.Exists(file))
			{
				header.Mode = 1003;
				header.TypeFlag = 53;
				if (header.Name.Length == 0 || header.Name[header.Name.Length - 1] != '/')
				{
					header.Name += "/";
				}
				header.Size = 0L;
			}
			else
			{
				header.Mode = 33216;
				header.TypeFlag = 48;
				header.Size = new FileInfo(file.Replace('/', Path.DirectorySeparatorChar)).Length;
			}
			header.ModTime = System.IO.File.GetLastWriteTime(file.Replace('/', Path.DirectorySeparatorChar)).ToUniversalTime();
			header.DevMajor = 0;
			header.DevMinor = 0;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000B53C File Offset: 0x0000A53C
		public TarEntry[] GetDirectoryEntries()
		{
			if (this.file == null || !Directory.Exists(this.file))
			{
				return new TarEntry[0];
			}
			string[] fileSystemEntries = Directory.GetFileSystemEntries(this.file);
			TarEntry[] array = new TarEntry[fileSystemEntries.Length];
			for (int i = 0; i < fileSystemEntries.Length; i++)
			{
				array[i] = TarEntry.CreateEntryFromFile(fileSystemEntries[i]);
			}
			return array;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000B594 File Offset: 0x0000A594
		public void WriteEntryHeader(byte[] outBuffer)
		{
			this.header.WriteHeader(outBuffer);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000B5B0 File Offset: 0x0000A5B0
		public static void AdjustEntryName(byte[] buffer, string newName)
		{
			TarHeader.GetNameBytes(newName, buffer, 0, 100);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000B5C8 File Offset: 0x0000A5C8
		public static void NameTarHeader(TarHeader header, string name)
		{
			if (header == null)
			{
				throw new ArgumentNullException("header");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			bool flag = name.EndsWith("/");
			header.Name = name;
			header.Mode = (flag ? 1003 : 33216);
			header.UserId = 0;
			header.GroupId = 0;
			header.Size = 0L;
			header.ModTime = DateTime.UtcNow;
			header.TypeFlag = (flag ? 53 : 48);
			header.LinkName = string.Empty;
			header.UserName = string.Empty;
			header.GroupName = string.Empty;
			header.DevMajor = 0;
			header.DevMinor = 0;
		}

		// Token: 0x040000E3 RID: 227
		private string file;

		// Token: 0x040000E4 RID: 228
		private TarHeader header;
	}
}
