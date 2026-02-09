using System;
using System.IO;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000055 RID: 85
	public class ZipEntryFactory : IEntryFactory
	{
		// Token: 0x06000359 RID: 857 RVA: 0x00013478 File Offset: 0x00012478
		public ZipEntryFactory()
		{
			this.nameTransform_ = new ZipNameTransform();
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000134A8 File Offset: 0x000124A8
		public ZipEntryFactory(ZipEntryFactory.TimeSetting timeSetting)
		{
			this.timeSetting_ = timeSetting;
			this.nameTransform_ = new ZipNameTransform();
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000134E0 File Offset: 0x000124E0
		public ZipEntryFactory(DateTime time)
		{
			this.timeSetting_ = ZipEntryFactory.TimeSetting.Fixed;
			this.FixedDateTime = time;
			this.nameTransform_ = new ZipNameTransform();
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00013520 File Offset: 0x00012520
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00013534 File Offset: 0x00012534
		public INameTransform NameTransform
		{
			get
			{
				return this.nameTransform_;
			}
			set
			{
				if (value == null)
				{
					this.nameTransform_ = new ZipNameTransform();
					return;
				}
				this.nameTransform_ = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00013558 File Offset: 0x00012558
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0001356C File Offset: 0x0001256C
		public ZipEntryFactory.TimeSetting Setting
		{
			get
			{
				return this.timeSetting_;
			}
			set
			{
				this.timeSetting_ = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00013580 File Offset: 0x00012580
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00013594 File Offset: 0x00012594
		public DateTime FixedDateTime
		{
			get
			{
				return this.fixedDateTime_;
			}
			set
			{
				if (value.Year < 1970)
				{
					throw new ArgumentException("Value is too old to be valid", "value");
				}
				this.fixedDateTime_ = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000362 RID: 866 RVA: 0x000135C8 File Offset: 0x000125C8
		// (set) Token: 0x06000363 RID: 867 RVA: 0x000135DC File Offset: 0x000125DC
		public int GetAttributes
		{
			get
			{
				return this.getAttributes_;
			}
			set
			{
				this.getAttributes_ = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000364 RID: 868 RVA: 0x000135F0 File Offset: 0x000125F0
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00013604 File Offset: 0x00012604
		public int SetAttributes
		{
			get
			{
				return this.setAttributes_;
			}
			set
			{
				this.setAttributes_ = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00013618 File Offset: 0x00012618
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0001362C File Offset: 0x0001262C
		public bool IsUnicodeText
		{
			get
			{
				return this.isUnicodeText_;
			}
			set
			{
				this.isUnicodeText_ = value;
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00013640 File Offset: 0x00012640
		public ZipEntry MakeFileEntry(string fileName)
		{
			return this.MakeFileEntry(fileName, true);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00013658 File Offset: 0x00012658
		public ZipEntry MakeFileEntry(string fileName, bool useFileSystem)
		{
			ZipEntry zipEntry = new ZipEntry(this.nameTransform_.TransformFile(fileName));
			zipEntry.IsUnicodeText = this.isUnicodeText_;
			int num = 0;
			bool flag = this.setAttributes_ != 0;
			FileInfo fileInfo = null;
			if (useFileSystem)
			{
				fileInfo = new FileInfo(fileName);
			}
			if (fileInfo != null && fileInfo.Exists)
			{
				switch (this.timeSetting_)
				{
				case ZipEntryFactory.TimeSetting.LastWriteTime:
					zipEntry.DateTime = fileInfo.LastWriteTime;
					break;
				case ZipEntryFactory.TimeSetting.LastWriteTimeUtc:
					zipEntry.DateTime = fileInfo.LastWriteTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.CreateTime:
					zipEntry.DateTime = fileInfo.CreationTime;
					break;
				case ZipEntryFactory.TimeSetting.CreateTimeUtc:
					zipEntry.DateTime = fileInfo.CreationTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.LastAccessTime:
					zipEntry.DateTime = fileInfo.LastAccessTime;
					break;
				case ZipEntryFactory.TimeSetting.LastAccessTimeUtc:
					zipEntry.DateTime = fileInfo.LastAccessTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.Fixed:
					zipEntry.DateTime = this.fixedDateTime_;
					break;
				default:
					throw new ZipException("Unhandled time setting in MakeFileEntry");
				}
				zipEntry.Size = fileInfo.Length;
				flag = true;
				num = (int)(fileInfo.Attributes & (FileAttributes)this.getAttributes_);
			}
			else if (this.timeSetting_ == ZipEntryFactory.TimeSetting.Fixed)
			{
				zipEntry.DateTime = this.fixedDateTime_;
			}
			if (flag)
			{
				num |= this.setAttributes_;
				zipEntry.ExternalFileAttributes = num;
			}
			return zipEntry;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00013790 File Offset: 0x00012790
		public ZipEntry MakeDirectoryEntry(string directoryName)
		{
			return this.MakeDirectoryEntry(directoryName, true);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x000137A8 File Offset: 0x000127A8
		public ZipEntry MakeDirectoryEntry(string directoryName, bool useFileSystem)
		{
			ZipEntry zipEntry = new ZipEntry(this.nameTransform_.TransformDirectory(directoryName));
			zipEntry.IsUnicodeText = this.isUnicodeText_;
			zipEntry.Size = 0L;
			int num = 0;
			DirectoryInfo directoryInfo = null;
			if (useFileSystem)
			{
				directoryInfo = new DirectoryInfo(directoryName);
			}
			if (directoryInfo != null && directoryInfo.Exists)
			{
				switch (this.timeSetting_)
				{
				case ZipEntryFactory.TimeSetting.LastWriteTime:
					zipEntry.DateTime = directoryInfo.LastWriteTime;
					break;
				case ZipEntryFactory.TimeSetting.LastWriteTimeUtc:
					zipEntry.DateTime = directoryInfo.LastWriteTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.CreateTime:
					zipEntry.DateTime = directoryInfo.CreationTime;
					break;
				case ZipEntryFactory.TimeSetting.CreateTimeUtc:
					zipEntry.DateTime = directoryInfo.CreationTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.LastAccessTime:
					zipEntry.DateTime = directoryInfo.LastAccessTime;
					break;
				case ZipEntryFactory.TimeSetting.LastAccessTimeUtc:
					zipEntry.DateTime = directoryInfo.LastAccessTimeUtc;
					break;
				case ZipEntryFactory.TimeSetting.Fixed:
					zipEntry.DateTime = this.fixedDateTime_;
					break;
				default:
					throw new ZipException("Unhandled time setting in MakeDirectoryEntry");
				}
				num = (int)(directoryInfo.Attributes & (FileAttributes)this.getAttributes_);
			}
			else if (this.timeSetting_ == ZipEntryFactory.TimeSetting.Fixed)
			{
				zipEntry.DateTime = this.fixedDateTime_;
			}
			num |= (this.setAttributes_ | 16);
			zipEntry.ExternalFileAttributes = num;
			return zipEntry;
		}

		// Token: 0x0400028A RID: 650
		private INameTransform nameTransform_;

		// Token: 0x0400028B RID: 651
		private DateTime fixedDateTime_ = DateTime.Now;

		// Token: 0x0400028C RID: 652
		private ZipEntryFactory.TimeSetting timeSetting_;

		// Token: 0x0400028D RID: 653
		private bool isUnicodeText_;

		// Token: 0x0400028E RID: 654
		private int getAttributes_ = -1;

		// Token: 0x0400028F RID: 655
		private int setAttributes_;

		// Token: 0x02000056 RID: 86
		public enum TimeSetting
		{
			// Token: 0x04000291 RID: 657
			LastWriteTime,
			// Token: 0x04000292 RID: 658
			LastWriteTimeUtc,
			// Token: 0x04000293 RID: 659
			CreateTime,
			// Token: 0x04000294 RID: 660
			CreateTimeUtc,
			// Token: 0x04000295 RID: 661
			LastAccessTime,
			// Token: 0x04000296 RID: 662
			LastAccessTimeUtc,
			// Token: 0x04000297 RID: 663
			Fixed
		}
	}
}
