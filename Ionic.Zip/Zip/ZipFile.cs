using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ionic.Zlib;
using Microsoft.CSharp;

namespace Ionic.Zip
{
	// Token: 0x02000034 RID: 52
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00005")]
	public class ZipFile : IEnumerable<ZipEntry>, IEnumerable, IDisposable
	{
		// Token: 0x06000216 RID: 534 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		public ZipEntry AddItem(string fileOrDirectoryName)
		{
			return this.AddItem(fileOrDirectoryName, null);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		public ZipEntry AddItem(string fileOrDirectoryName, string directoryPathInArchive)
		{
			if (File.Exists(fileOrDirectoryName))
			{
				return this.AddFile(fileOrDirectoryName, directoryPathInArchive);
			}
			if (Directory.Exists(fileOrDirectoryName))
			{
				return this.AddDirectory(fileOrDirectoryName, directoryPathInArchive);
			}
			throw new FileNotFoundException(string.Format("That file or directory ({0}) does not exist!", fileOrDirectoryName));
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000D230 File Offset: 0x0000B430
		public ZipEntry AddFile(string fileName)
		{
			return this.AddFile(fileName, null);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000D23C File Offset: 0x0000B43C
		public ZipEntry AddFile(string fileName, string directoryPathInArchive)
		{
			string nameInArchive = ZipEntry.NameInArchive(fileName, directoryPathInArchive);
			ZipEntry ze = ZipEntry.CreateFromFile(fileName, nameInArchive);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding {0}...", fileName);
			}
			return this._InternalAddEntry(ze);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000D280 File Offset: 0x0000B480
		public void RemoveEntries(ICollection<ZipEntry> entriesToRemove)
		{
			foreach (ZipEntry entry in entriesToRemove)
			{
				this.RemoveEntry(entry);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
		public void RemoveEntries(ICollection<string> entriesToRemove)
		{
			foreach (string fileName in entriesToRemove)
			{
				this.RemoveEntry(fileName);
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000D328 File Offset: 0x0000B528
		public void AddFiles(IEnumerable<string> fileNames)
		{
			this.AddFiles(fileNames, null);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000D334 File Offset: 0x0000B534
		public void UpdateFiles(IEnumerable<string> fileNames)
		{
			this.UpdateFiles(fileNames, null);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000D340 File Offset: 0x0000B540
		public void AddFiles(IEnumerable<string> fileNames, string directoryPathInArchive)
		{
			this.AddFiles(fileNames, false, directoryPathInArchive);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000D34C File Offset: 0x0000B54C
		public void AddFiles(IEnumerable<string> fileNames, bool preserveDirHierarchy, string directoryPathInArchive)
		{
			this.OnAddStarted();
			if (preserveDirHierarchy)
			{
				using (IEnumerator<string> enumerator = fileNames.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						if (directoryPathInArchive != null)
						{
							string fullPath = Path.GetFullPath(Path.Combine(directoryPathInArchive, Path.GetDirectoryName(text)));
							this.AddFile(text, fullPath);
						}
						else
						{
							this.AddFile(text, null);
						}
					}
					goto IL_A0;
				}
			}
			foreach (string fileName in fileNames)
			{
				this.AddFile(fileName, directoryPathInArchive);
			}
			IL_A0:
			this.OnAddCompleted();
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000D41C File Offset: 0x0000B61C
		public void UpdateFiles(IEnumerable<string> fileNames, string directoryPathInArchive)
		{
			this.OnAddStarted();
			foreach (string fileName in fileNames)
			{
				this.UpdateFile(fileName, directoryPathInArchive);
			}
			this.OnAddCompleted();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000D47C File Offset: 0x0000B67C
		public ZipEntry UpdateFile(string fileName)
		{
			return this.UpdateFile(fileName, null);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000D488 File Offset: 0x0000B688
		public ZipEntry UpdateFile(string fileName, string directoryPathInArchive)
		{
			string fileName2 = ZipEntry.NameInArchive(fileName, directoryPathInArchive);
			if (this[fileName2] != null)
			{
				this.RemoveEntry(fileName2);
			}
			return this.AddFile(fileName, directoryPathInArchive);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000D4BC File Offset: 0x0000B6BC
		public ZipEntry UpdateDirectory(string directoryName)
		{
			return this.UpdateDirectory(directoryName, null);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000D4C8 File Offset: 0x0000B6C8
		public ZipEntry UpdateDirectory(string directoryName, string directoryPathInArchive)
		{
			return this.AddOrUpdateDirectoryImpl(directoryName, directoryPathInArchive, AddOrUpdateAction.AddOrUpdate);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000D4D4 File Offset: 0x0000B6D4
		public void UpdateItem(string itemName)
		{
			this.UpdateItem(itemName, null);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
		public void UpdateItem(string itemName, string directoryPathInArchive)
		{
			if (File.Exists(itemName))
			{
				this.UpdateFile(itemName, directoryPathInArchive);
				return;
			}
			if (Directory.Exists(itemName))
			{
				this.UpdateDirectory(itemName, directoryPathInArchive);
				return;
			}
			throw new FileNotFoundException(string.Format("That file or directory ({0}) does not exist!", itemName));
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000D51C File Offset: 0x0000B71C
		public ZipEntry AddEntry(string entryName, string content)
		{
			return this.AddEntry(entryName, content, Encoding.Default);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000D52C File Offset: 0x0000B72C
		public ZipEntry AddEntry(string entryName, string content, Encoding encoding)
		{
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream, encoding);
			streamWriter.Write(content);
			streamWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return this.AddEntry(entryName, memoryStream);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000D56C File Offset: 0x0000B76C
		public ZipEntry AddEntry(string entryName, Stream stream)
		{
			ZipEntry zipEntry = ZipEntry.CreateForStream(entryName, stream);
			zipEntry.SetEntryTimes(DateTime.Now, DateTime.Now, DateTime.Now);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding {0}...", entryName);
			}
			return this._InternalAddEntry(zipEntry);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000D5C0 File Offset: 0x0000B7C0
		public ZipEntry AddEntry(string entryName, WriteDelegate writer)
		{
			ZipEntry ze = ZipEntry.CreateForWriter(entryName, writer);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding {0}...", entryName);
			}
			return this._InternalAddEntry(ze);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000D5FC File Offset: 0x0000B7FC
		public ZipEntry AddEntry(string entryName, OpenDelegate opener, CloseDelegate closer)
		{
			ZipEntry zipEntry = ZipEntry.CreateForJitStreamProvider(entryName, opener, closer);
			zipEntry.SetEntryTimes(DateTime.Now, DateTime.Now, DateTime.Now);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding {0}...", entryName);
			}
			return this._InternalAddEntry(zipEntry);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000D650 File Offset: 0x0000B850
		private ZipEntry _InternalAddEntry(ZipEntry ze)
		{
			ze._container = new ZipContainer(this);
			ze.CompressionLevel = this.CompressionLevel;
			ze.ExtractExistingFile = this.ExtractExistingFile;
			ze.ZipErrorAction = this.ZipErrorAction;
			ze.SetCompression = this.SetCompression;
			ze.ProvisionalAlternateEncoding = this.ProvisionalAlternateEncoding;
			ze.Password = this._Password;
			ze.Encryption = this.Encryption;
			ze.EmitTimesInWindowsFormatWhenSaving = this._emitNtfsTimes;
			ze.EmitTimesInUnixFormatWhenSaving = this._emitUnixTimes;
			this.InternalAddEntry(ze.FileName, ze);
			this.AfterAddEntry(ze);
			return ze;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000D6F0 File Offset: 0x0000B8F0
		public ZipEntry UpdateEntry(string entryName, string content)
		{
			return this.UpdateEntry(entryName, content, Encoding.Default);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000D700 File Offset: 0x0000B900
		public ZipEntry UpdateEntry(string entryName, string content, Encoding encoding)
		{
			string directoryPathInArchive = null;
			if (entryName.IndexOf('\\') != -1)
			{
				directoryPathInArchive = Path.GetDirectoryName(entryName);
				entryName = Path.GetFileName(entryName);
			}
			string fileName = ZipEntry.NameInArchive(entryName, directoryPathInArchive);
			if (this[fileName] != null)
			{
				this.RemoveEntry(fileName);
			}
			return this.AddEntry(entryName, content, encoding);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000D754 File Offset: 0x0000B954
		public ZipEntry UpdateEntry(string entryName, Stream stream)
		{
			string directoryPathInArchive = null;
			if (entryName.IndexOf('\\') != -1)
			{
				directoryPathInArchive = Path.GetDirectoryName(entryName);
				entryName = Path.GetFileName(entryName);
			}
			string fileName = ZipEntry.NameInArchive(entryName, directoryPathInArchive);
			if (this[fileName] != null)
			{
				this.RemoveEntry(fileName);
			}
			return this.AddEntry(entryName, stream);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
		public ZipEntry AddEntry(string entryName, byte[] byteContent)
		{
			if (byteContent == null)
			{
				throw new ArgumentException("bad argument", "byteContent");
			}
			MemoryStream stream = new MemoryStream(byteContent);
			return this.AddEntry(entryName, stream);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000D7E0 File Offset: 0x0000B9E0
		public ZipEntry UpdateEntry(string entryName, byte[] byteContent)
		{
			string directoryPathInArchive = null;
			if (entryName.IndexOf('\\') != -1)
			{
				directoryPathInArchive = Path.GetDirectoryName(entryName);
				entryName = Path.GetFileName(entryName);
			}
			string fileName = ZipEntry.NameInArchive(entryName, directoryPathInArchive);
			if (this[fileName] != null)
			{
				this.RemoveEntry(fileName);
			}
			return this.AddEntry(entryName, byteContent);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000D834 File Offset: 0x0000BA34
		public ZipEntry AddDirectory(string directoryName)
		{
			return this.AddDirectory(directoryName, null);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000D840 File Offset: 0x0000BA40
		public ZipEntry AddDirectory(string directoryName, string directoryPathInArchive)
		{
			return this.AddOrUpdateDirectoryImpl(directoryName, directoryPathInArchive, AddOrUpdateAction.AddOnly);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000D84C File Offset: 0x0000BA4C
		public ZipEntry AddDirectoryByName(string directoryNameInArchive)
		{
			ZipEntry zipEntry = ZipEntry.CreateFromNothing(directoryNameInArchive);
			zipEntry._container = new ZipContainer(this);
			zipEntry.MarkAsDirectory();
			zipEntry.ProvisionalAlternateEncoding = this.ProvisionalAlternateEncoding;
			zipEntry.SetEntryTimes(DateTime.Now, DateTime.Now, DateTime.Now);
			zipEntry.EmitTimesInWindowsFormatWhenSaving = this._emitNtfsTimes;
			zipEntry.EmitTimesInUnixFormatWhenSaving = this._emitUnixTimes;
			zipEntry._Source = ZipEntrySource.Stream;
			this.InternalAddEntry(zipEntry.FileName, zipEntry);
			this.AfterAddEntry(zipEntry);
			return zipEntry;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D8CC File Offset: 0x0000BACC
		private ZipEntry AddOrUpdateDirectoryImpl(string directoryName, string rootDirectoryPathInArchive, AddOrUpdateAction action)
		{
			if (rootDirectoryPathInArchive == null)
			{
				rootDirectoryPathInArchive = "";
			}
			return this.AddOrUpdateDirectoryImpl(directoryName, rootDirectoryPathInArchive, action, true, 0);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
		internal void InternalAddEntry(string name, ZipEntry entry)
		{
			this._entries.Add(name, entry);
			this._zipEntriesAsList = null;
			this._contentsChanged = true;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000D908 File Offset: 0x0000BB08
		private ZipEntry AddOrUpdateDirectoryImpl(string directoryName, string rootDirectoryPathInArchive, AddOrUpdateAction action, bool recurse, int level)
		{
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("{0} {1}...", (action == AddOrUpdateAction.AddOnly) ? "adding" : "Adding or updating", directoryName);
			}
			if (level == 0)
			{
				this.OnAddStarted();
			}
			string text = rootDirectoryPathInArchive;
			ZipEntry zipEntry = null;
			if (level > 0)
			{
				int num = directoryName.Length;
				for (int i = level; i > 0; i--)
				{
					num = directoryName.LastIndexOfAny("/\\".ToCharArray(), num - 1, num - 1);
				}
				text = directoryName.Substring(num + 1);
				text = Path.Combine(rootDirectoryPathInArchive, text);
			}
			if (level > 0 || rootDirectoryPathInArchive != "")
			{
				zipEntry = ZipEntry.CreateFromFile(directoryName, text);
				zipEntry._container = new ZipContainer(this);
				zipEntry.ProvisionalAlternateEncoding = this.ProvisionalAlternateEncoding;
				zipEntry.MarkAsDirectory();
				zipEntry.EmitTimesInWindowsFormatWhenSaving = this._emitNtfsTimes;
				zipEntry.EmitTimesInUnixFormatWhenSaving = this._emitUnixTimes;
				if (!this._entries.ContainsKey(zipEntry.FileName))
				{
					this.InternalAddEntry(zipEntry.FileName, zipEntry);
					this.AfterAddEntry(zipEntry);
				}
				text = zipEntry.FileName;
			}
			string[] files = Directory.GetFiles(directoryName);
			if (recurse)
			{
				foreach (string fileName in files)
				{
					if (action == AddOrUpdateAction.AddOnly)
					{
						this.AddFile(fileName, text);
					}
					else
					{
						this.UpdateFile(fileName, text);
					}
				}
				string[] directories = Directory.GetDirectories(directoryName);
				foreach (string text2 in directories)
				{
					FileAttributes attributes = File.GetAttributes(text2);
					if (this.AddDirectoryWillTraverseReparsePoints || (attributes & FileAttributes.ReparsePoint) == (FileAttributes)0)
					{
						this.AddOrUpdateDirectoryImpl(text2, rootDirectoryPathInArchive, action, recurse, level + 1);
					}
				}
			}
			if (level == 0)
			{
				this.OnAddCompleted();
			}
			return zipEntry;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000DAE4 File Offset: 0x0000BCE4
		public static bool CheckZip(string zipFileName)
		{
			ReadOnlyCollection<string> readOnlyCollection;
			return ZipFile.CheckZip(zipFileName, false, out readOnlyCollection);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000DB00 File Offset: 0x0000BD00
		public static bool CheckZip(string zipFileName, bool fixIfNecessary, out ReadOnlyCollection<string> messages)
		{
			List<string> list = new List<string>();
			ZipFile zipFile = null;
			ZipFile zipFile2 = null;
			bool flag = true;
			try
			{
				zipFile = new ZipFile();
				zipFile.FullScan = true;
				zipFile.Initialize(zipFileName);
				zipFile2 = ZipFile.Read(zipFileName);
				foreach (ZipEntry zipEntry in zipFile)
				{
					foreach (ZipEntry zipEntry2 in zipFile2)
					{
						if (zipEntry.FileName == zipEntry2.FileName)
						{
							if (zipEntry._RelativeOffsetOfLocalHeader != zipEntry2._RelativeOffsetOfLocalHeader)
							{
								flag = false;
								list.Add(string.Format("{0}: mismatch in RelativeOffsetOfLocalHeader  (0x{1:X16} != 0x{2:X16})", zipEntry.FileName, zipEntry._RelativeOffsetOfLocalHeader, zipEntry2._RelativeOffsetOfLocalHeader));
							}
							if (zipEntry._CompressedSize != zipEntry2._CompressedSize)
							{
								flag = false;
								list.Add(string.Format("{0}: mismatch in CompressedSize  (0x{1:X16} != 0x{2:X16})", zipEntry.FileName, zipEntry._CompressedSize, zipEntry2._CompressedSize));
							}
							if (zipEntry._UncompressedSize != zipEntry2._UncompressedSize)
							{
								flag = false;
								list.Add(string.Format("{0}: mismatch in UncompressedSize  (0x{1:X16} != 0x{2:X16})", zipEntry.FileName, zipEntry._UncompressedSize, zipEntry2._UncompressedSize));
							}
							if (zipEntry.CompressionMethod != zipEntry2.CompressionMethod)
							{
								flag = false;
								list.Add(string.Format("{0}: mismatch in CompressionMethod  (0x{1:X4} != 0x{2:X4})", zipEntry.FileName, zipEntry.CompressionMethod, zipEntry2.CompressionMethod));
							}
							if (zipEntry.Crc != zipEntry2.Crc)
							{
								flag = false;
								list.Add(string.Format("{0}: mismatch in Crc32  (0x{1:X4} != 0x{2:X4})", zipEntry.FileName, zipEntry.Crc, zipEntry2.Crc));
								break;
							}
							break;
						}
					}
				}
				zipFile2.Dispose();
				zipFile2 = null;
				if (!flag && fixIfNecessary)
				{
					string text = Path.GetFileNameWithoutExtension(zipFileName);
					text = string.Format("{0}_fixed.zip", text);
					zipFile.Save(text);
				}
			}
			finally
			{
				if (zipFile != null)
				{
					zipFile.Dispose();
				}
				if (zipFile2 != null)
				{
					zipFile2.Dispose();
				}
			}
			messages = list.AsReadOnly();
			return flag;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		public static void FixZipDirectory(string zipFileName)
		{
			using (ZipFile zipFile = new ZipFile())
			{
				zipFile.FullScan = true;
				zipFile.Initialize(zipFileName);
				zipFile.Save(zipFileName);
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000DE04 File Offset: 0x0000C004
		public string Info
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(string.Format("ZipFile: {0}\n", this.Name));
				if (!string.IsNullOrEmpty(this._Comment))
				{
					stringBuilder.Append(string.Format("  Comment: {0}\n", this._Comment));
				}
				if (this._versionMadeBy != 0)
				{
					stringBuilder.Append(string.Format("  version made by: 0x{0:X4}\n", this._versionMadeBy));
				}
				if (this._versionNeededToExtract != 0)
				{
					stringBuilder.Append(string.Format("  version needed to extract: 0x{0:X4}\n", this._versionNeededToExtract));
				}
				stringBuilder.Append(string.Format("  uses ZIP64: {0}\n", this.InputUsesZip64));
				stringBuilder.Append(string.Format("  disk number with CD: {0}\n", this._diskNumberWithCd));
				foreach (ZipEntry zipEntry in this._entries.Values)
				{
					stringBuilder.Append(zipEntry.Info);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000DF38 File Offset: 0x0000C138
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000DF40 File Offset: 0x0000C140
		public bool FullScan { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000DF4C File Offset: 0x0000C14C
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000DF54 File Offset: 0x0000C154
		public bool SortEntriesBeforeSaving { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000DF60 File Offset: 0x0000C160
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000DF68 File Offset: 0x0000C168
		public bool AddDirectoryWillTraverseReparsePoints { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000DF74 File Offset: 0x0000C174
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000DF7C File Offset: 0x0000C17C
		public int BufferSize
		{
			get
			{
				return this._BufferSize;
			}
			set
			{
				this._BufferSize = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000DF88 File Offset: 0x0000C188
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000DF90 File Offset: 0x0000C190
		public int CodecBufferSize { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000DF9C File Offset: 0x0000C19C
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000DFA4 File Offset: 0x0000C1A4
		public bool FlattenFoldersOnExtract { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000DFB0 File Offset: 0x0000C1B0
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000DFB8 File Offset: 0x0000C1B8
		public CompressionStrategy Strategy
		{
			get
			{
				return this._Strategy;
			}
			set
			{
				this._Strategy = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000DFC4 File Offset: 0x0000C1C4
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000DFCC File Offset: 0x0000C1CC
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000DFE0 File Offset: 0x0000C1E0
		public CompressionLevel CompressionLevel { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000DFEC File Offset: 0x0000C1EC
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
		public string Comment
		{
			get
			{
				return this._Comment;
			}
			set
			{
				this._Comment = value;
				this._contentsChanged = true;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000E004 File Offset: 0x0000C204
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000E00C File Offset: 0x0000C20C
		public bool EmitTimesInWindowsFormatWhenSaving
		{
			get
			{
				return this._emitNtfsTimes;
			}
			set
			{
				this._emitNtfsTimes = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000E018 File Offset: 0x0000C218
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000E020 File Offset: 0x0000C220
		public bool EmitTimesInUnixFormatWhenSaving
		{
			get
			{
				return this._emitUnixTimes;
			}
			set
			{
				this._emitUnixTimes = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000E02C File Offset: 0x0000C22C
		internal bool Verbose
		{
			get
			{
				return this._StatusMessageTextWriter != null;
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000E03C File Offset: 0x0000C23C
		public bool ContainsEntry(string name)
		{
			return this._entries.ContainsKey(name);
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000E04C File Offset: 0x0000C24C
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000E054 File Offset: 0x0000C254
		public bool CaseSensitiveRetrieval
		{
			get
			{
				return this._CaseSensitiveRetrieval;
			}
			set
			{
				if (value != this._CaseSensitiveRetrieval)
				{
					this._CaseSensitiveRetrieval = value;
					this._initEntriesDictionary();
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000E070 File Offset: 0x0000C270
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000E084 File Offset: 0x0000C284
		public bool UseUnicodeAsNecessary
		{
			get
			{
				return this._provisionalAlternateEncoding == Encoding.GetEncoding("UTF-8");
			}
			set
			{
				this._provisionalAlternateEncoding = (value ? Encoding.GetEncoding("UTF-8") : ZipFile.DefaultEncoding);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000E0A8 File Offset: 0x0000C2A8
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000E0B0 File Offset: 0x0000C2B0
		public Zip64Option UseZip64WhenSaving
		{
			get
			{
				return this._zip64;
			}
			set
			{
				this._zip64 = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000E0BC File Offset: 0x0000C2BC
		public bool? RequiresZip64
		{
			get
			{
				if (this._entries.Count > 65534)
				{
					return new bool?(true);
				}
				if (!this._hasBeenSaved || this._contentsChanged)
				{
					return null;
				}
				foreach (ZipEntry zipEntry in this._entries.Values)
				{
					if (zipEntry.RequiresZip64.Value)
					{
						return new bool?(true);
					}
				}
				return new bool?(false);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000E178 File Offset: 0x0000C378
		public bool? OutputUsedZip64
		{
			get
			{
				return this._OutputUsesZip64;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000E180 File Offset: 0x0000C380
		public bool? InputUsesZip64
		{
			get
			{
				if (this._entries.Count > 65534)
				{
					return new bool?(true);
				}
				foreach (ZipEntry zipEntry in this)
				{
					if (zipEntry.Source != ZipEntrySource.ZipFile)
					{
						return null;
					}
					if (zipEntry._InputUsesZip64)
					{
						return new bool?(true);
					}
				}
				return new bool?(false);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000E220 File Offset: 0x0000C420
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0000E228 File Offset: 0x0000C428
		public Encoding ProvisionalAlternateEncoding
		{
			get
			{
				return this._provisionalAlternateEncoding;
			}
			set
			{
				this._provisionalAlternateEncoding = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000E234 File Offset: 0x0000C434
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000E23C File Offset: 0x0000C43C
		public TextWriter StatusMessageTextWriter
		{
			get
			{
				return this._StatusMessageTextWriter;
			}
			set
			{
				this._StatusMessageTextWriter = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000E248 File Offset: 0x0000C448
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000E250 File Offset: 0x0000C450
		public string TempFileFolder
		{
			get
			{
				return this._TempFileFolder;
			}
			set
			{
				this._TempFileFolder = value;
				if (value == null)
				{
					return;
				}
				if (!Directory.Exists(value))
				{
					throw new FileNotFoundException(string.Format("That directory ({0}) does not exist.", value));
				}
			}
		}

		// Token: 0x170000AA RID: 170
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000E27C File Offset: 0x0000C47C
		public string Password
		{
			set
			{
				this._Password = value;
				if (this._Password == null)
				{
					this.Encryption = EncryptionAlgorithm.None;
					return;
				}
				if (this.Encryption == EncryptionAlgorithm.None)
				{
					this.Encryption = EncryptionAlgorithm.PkzipWeak;
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000E2AC File Offset: 0x0000C4AC
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000E2B4 File Offset: 0x0000C4B4
		public ExtractExistingFileAction ExtractExistingFile { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000E2C0 File Offset: 0x0000C4C0
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000E2DC File Offset: 0x0000C4DC
		public ZipErrorAction ZipErrorAction
		{
			get
			{
				if (this.ZipError != null)
				{
					this._zipErrorAction = ZipErrorAction.InvokeErrorEvent;
				}
				return this._zipErrorAction;
			}
			set
			{
				this._zipErrorAction = value;
				if (this._zipErrorAction != ZipErrorAction.InvokeErrorEvent && this.ZipError != null)
				{
					this.ZipError = null;
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000E304 File Offset: 0x0000C504
		// (set) Token: 0x0600026B RID: 619 RVA: 0x0000E30C File Offset: 0x0000C50C
		public EncryptionAlgorithm Encryption
		{
			get
			{
				return this._Encryption;
			}
			set
			{
				if (value == EncryptionAlgorithm.Unsupported)
				{
					throw new InvalidOperationException("You may not set Encryption to that value.");
				}
				this._Encryption = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000E328 File Offset: 0x0000C528
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000E330 File Offset: 0x0000C530
		public SetCompressionCallback SetCompression { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000E33C File Offset: 0x0000C53C
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000E344 File Offset: 0x0000C544
		public int MaxOutputSegmentSize
		{
			get
			{
				return this._maxOutputSegmentSize;
			}
			set
			{
				if (value < 65536 && value != 0)
				{
					throw new ZipException("The minimum acceptable segment size is 65536.");
				}
				this._maxOutputSegmentSize = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000E36C File Offset: 0x0000C56C
		public int NumberOfSegmentsForMostRecentSave
		{
			get
			{
				return (int)(this._numberOfSegmentsForMostRecentSave + 1U);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000E378 File Offset: 0x0000C578
		public long ParallelDeflateThreshold
		{
			get
			{
				return this._ParallelDeflateThreshold;
			}
			set
			{
				if (value != 0L && value != -1L && value < 65536L)
				{
					throw new ArgumentException("ParallelDeflateThreshold should be -1, 0, or > 65536");
				}
				this._ParallelDeflateThreshold = value;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000E3B0 File Offset: 0x0000C5B0
		public override string ToString()
		{
			return string.Format("ZipFile::{0}", this.Name);
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
		public static Version LibraryVersion
		{
			get
			{
				return Assembly.GetExecutingAssembly().GetName().Version;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000E3D8 File Offset: 0x0000C5D8
		internal void NotifyEntryChanged()
		{
			this._contentsChanged = true;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
		internal Stream StreamForDiskNumber(uint diskNumber)
		{
			if (diskNumber + 1U == this._diskNumberWithCd || (diskNumber == 0U && this._diskNumberWithCd == 0U))
			{
				return this.ReadStream;
			}
			return ZipSegmentedStream.ForReading(this._name, diskNumber, this._diskNumberWithCd);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000E420 File Offset: 0x0000C620
		internal void Reset()
		{
			if (this._JustSaved)
			{
				ZipFile zipFile = new ZipFile();
				zipFile._name = this._name;
				zipFile.ProvisionalAlternateEncoding = this.ProvisionalAlternateEncoding;
				ZipFile.ReadIntoInstance(zipFile);
				foreach (ZipEntry zipEntry in zipFile)
				{
					foreach (ZipEntry zipEntry2 in this)
					{
						if (zipEntry.FileName == zipEntry2.FileName)
						{
							zipEntry2.CopyMetaData(zipEntry);
							break;
						}
					}
				}
				zipFile.Dispose();
				this._JustSaved = false;
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000E504 File Offset: 0x0000C704
		public ZipFile(string fileName)
		{
			try
			{
				this._InitInstance(fileName, null);
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000E58C File Offset: 0x0000C78C
		public ZipFile(string fileName, Encoding encoding)
		{
			try
			{
				this._InitInstance(fileName, null);
				this.ProvisionalAlternateEncoding = encoding;
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000E61C File Offset: 0x0000C81C
		public ZipFile()
		{
			this._InitInstance(null, null);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000E680 File Offset: 0x0000C880
		public ZipFile(Encoding encoding)
		{
			this._InitInstance(null, null);
			this.ProvisionalAlternateEncoding = encoding;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000E6EC File Offset: 0x0000C8EC
		public ZipFile(string fileName, TextWriter statusMessageWriter)
		{
			try
			{
				this._InitInstance(fileName, statusMessageWriter);
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000E774 File Offset: 0x0000C974
		public ZipFile(string fileName, TextWriter statusMessageWriter, Encoding encoding)
		{
			try
			{
				this._InitInstance(fileName, statusMessageWriter);
				this.ProvisionalAlternateEncoding = encoding;
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000E804 File Offset: 0x0000CA04
		public void Initialize(string fileName)
		{
			try
			{
				this._InitInstance(fileName, null);
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000E844 File Offset: 0x0000CA44
		private void _initEntriesDictionary()
		{
			StringComparer comparer = this.CaseSensitiveRetrieval ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase;
			this._entries = ((this._entries == null) ? new Dictionary<string, ZipEntry>(comparer) : new Dictionary<string, ZipEntry>(this._entries, comparer));
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000E898 File Offset: 0x0000CA98
		private void _InitInstance(string zipFileName, TextWriter statusMessageWriter)
		{
			this._name = zipFileName;
			this._StatusMessageTextWriter = statusMessageWriter;
			this._contentsChanged = true;
			this.AddDirectoryWillTraverseReparsePoints = true;
			this.CompressionLevel = CompressionLevel.Default;
			this.ParallelDeflateThreshold = 524288L;
			this._initEntriesDictionary();
			if (File.Exists(this._name))
			{
				if (this.FullScan)
				{
					ZipFile.ReadIntoInstance_Orig(this);
				}
				else
				{
					ZipFile.ReadIntoInstance(this);
				}
				this._fileAlreadyExists = true;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000E914 File Offset: 0x0000CB14
		private List<ZipEntry> ZipEntriesAsList
		{
			get
			{
				if (this._zipEntriesAsList == null)
				{
					this._zipEntriesAsList = new List<ZipEntry>(this._entries.Values);
				}
				return this._zipEntriesAsList;
			}
		}

		// Token: 0x170000B4 RID: 180
		public ZipEntry this[int ix]
		{
			get
			{
				return this.ZipEntriesAsList[ix];
			}
		}

		// Token: 0x170000B5 RID: 181
		public ZipEntry this[string fileName]
		{
			get
			{
				string key = SharedUtilities.NormalizePathForUseInZipFile(fileName);
				if (this._entries.ContainsKey(key))
				{
					return this._entries[key];
				}
				return null;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000E988 File Offset: 0x0000CB88
		public ICollection<string> EntryFileNames
		{
			get
			{
				return this._entries.Keys;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000E998 File Offset: 0x0000CB98
		public ICollection<ZipEntry> Entries
		{
			get
			{
				return this._entries.Values;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000E9A8 File Offset: 0x0000CBA8
		public ICollection<ZipEntry> EntriesSorted
		{
			get
			{
				List<ZipEntry> list = new List<ZipEntry>();
				foreach (ZipEntry item in this.Entries)
				{
					list.Add(item);
				}
				StringComparison sc = this.CaseSensitiveRetrieval ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
				list.Sort((ZipEntry x, ZipEntry y) => string.Compare(x.FileName, y.FileName, sc));
				return list.AsReadOnly();
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000EA3C File Offset: 0x0000CC3C
		public int Count
		{
			get
			{
				return this._entries.Count;
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000EA4C File Offset: 0x0000CC4C
		public void RemoveEntry(ZipEntry entry)
		{
			this._entries.Remove(SharedUtilities.NormalizePathForUseInZipFile(entry.FileName));
			this._zipEntriesAsList = null;
			this._contentsChanged = true;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000EA74 File Offset: 0x0000CC74
		public void RemoveEntry(string fileName)
		{
			string fileName2 = ZipEntry.NameInArchive(fileName, null);
			ZipEntry zipEntry = this[fileName2];
			if (zipEntry == null)
			{
				throw new ArgumentException("The entry you specified was not found in the zip archive.");
			}
			this.RemoveEntry(zipEntry);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000EAB0 File Offset: 0x0000CCB0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000EAC0 File Offset: 0x0000CCC0
		protected virtual void Dispose(bool disposeManagedResources)
		{
			if (!this._disposed)
			{
				if (disposeManagedResources)
				{
					if (this._ReadStreamIsOurs && this._readstream != null)
					{
						this._readstream.Dispose();
						this._readstream = null;
					}
					if (this._temporaryFileName != null && this._name != null && this._writestream != null)
					{
						this._writestream.Dispose();
						this._writestream = null;
					}
					if (this.ParallelDeflater != null)
					{
						this.ParallelDeflater.Dispose();
						this.ParallelDeflater = null;
					}
				}
				this._disposed = true;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000EB64 File Offset: 0x0000CD64
		internal Stream ReadStream
		{
			get
			{
				if (this._readstream == null && this._name != null)
				{
					this._readstream = File.OpenRead(this._name);
					this._ReadStreamIsOurs = true;
				}
				return this._readstream;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000EB9C File Offset: 0x0000CD9C
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000EC2C File Offset: 0x0000CE2C
		private Stream WriteStream
		{
			get
			{
				if (this._writestream != null)
				{
					return this._writestream;
				}
				if (this._name == null)
				{
					return this._writestream;
				}
				if (this._maxOutputSegmentSize != 0)
				{
					this._writestream = ZipSegmentedStream.ForWriting(this._name, this._maxOutputSegmentSize);
					return this._writestream;
				}
				SharedUtilities.CreateAndOpenUniqueTempFile(this.TempFileFolder ?? Path.GetDirectoryName(this._name), out this._writestream, out this._temporaryFileName);
				return this._writestream;
			}
			set
			{
				if (value != null)
				{
					throw new ZipException("Cannot set the stream to a non-null value.");
				}
				this._writestream = null;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000EC48 File Offset: 0x0000CE48
		private string ArchiveNameForEvent
		{
			get
			{
				if (this._name == null)
				{
					return "(stream)";
				}
				return this._name;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000290 RID: 656 RVA: 0x0000EC64 File Offset: 0x0000CE64
		// (remove) Token: 0x06000291 RID: 657 RVA: 0x0000EC80 File Offset: 0x0000CE80
		public event EventHandler<SaveProgressEventArgs> SaveProgress;

		// Token: 0x06000292 RID: 658 RVA: 0x0000EC9C File Offset: 0x0000CE9C
		internal bool OnSaveBlock(ZipEntry entry, long bytesXferred, long totalBytesToXfer)
		{
			if (this.SaveProgress != null)
			{
				lock (this.LOCK)
				{
					SaveProgressEventArgs saveProgressEventArgs = SaveProgressEventArgs.ByteUpdate(this.ArchiveNameForEvent, entry, bytesXferred, totalBytesToXfer);
					this.SaveProgress(this, saveProgressEventArgs);
					if (saveProgressEventArgs.Cancel)
					{
						this._saveOperationCanceled = true;
					}
				}
			}
			return this._saveOperationCanceled;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000ED14 File Offset: 0x0000CF14
		private void OnSaveEntry(int current, ZipEntry entry, bool before)
		{
			if (this.SaveProgress != null)
			{
				lock (this.LOCK)
				{
					SaveProgressEventArgs saveProgressEventArgs = new SaveProgressEventArgs(this.ArchiveNameForEvent, before, this._entries.Count, current, entry);
					this.SaveProgress(this, saveProgressEventArgs);
					if (saveProgressEventArgs.Cancel)
					{
						this._saveOperationCanceled = true;
					}
				}
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000ED90 File Offset: 0x0000CF90
		private void OnSaveEvent(ZipProgressEventType eventFlavor)
		{
			if (this.SaveProgress != null)
			{
				lock (this.LOCK)
				{
					SaveProgressEventArgs saveProgressEventArgs = new SaveProgressEventArgs(this.ArchiveNameForEvent, eventFlavor);
					this.SaveProgress(this, saveProgressEventArgs);
					if (saveProgressEventArgs.Cancel)
					{
						this._saveOperationCanceled = true;
					}
				}
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000EE00 File Offset: 0x0000D000
		private void OnSaveStarted()
		{
			if (this.SaveProgress != null)
			{
				lock (this.LOCK)
				{
					SaveProgressEventArgs e = SaveProgressEventArgs.Started(this.ArchiveNameForEvent);
					this.SaveProgress(this, e);
				}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000EE5C File Offset: 0x0000D05C
		private void OnSaveCompleted()
		{
			if (this.SaveProgress != null)
			{
				lock (this.LOCK)
				{
					SaveProgressEventArgs e = SaveProgressEventArgs.Completed(this.ArchiveNameForEvent);
					this.SaveProgress(this, e);
				}
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000297 RID: 663 RVA: 0x0000EEB8 File Offset: 0x0000D0B8
		// (remove) Token: 0x06000298 RID: 664 RVA: 0x0000EED4 File Offset: 0x0000D0D4
		public event EventHandler<ReadProgressEventArgs> ReadProgress;

		// Token: 0x06000299 RID: 665 RVA: 0x0000EEF0 File Offset: 0x0000D0F0
		private void OnReadStarted()
		{
			if (this.ReadProgress != null)
			{
				lock (this.LOCK)
				{
					ReadProgressEventArgs e = ReadProgressEventArgs.Started(this.ArchiveNameForEvent);
					this.ReadProgress(this, e);
				}
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000EF4C File Offset: 0x0000D14C
		private void OnReadCompleted()
		{
			if (this.ReadProgress != null)
			{
				lock (this.LOCK)
				{
					ReadProgressEventArgs e = ReadProgressEventArgs.Completed(this.ArchiveNameForEvent);
					this.ReadProgress(this, e);
				}
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000EFA8 File Offset: 0x0000D1A8
		internal void OnReadBytes(ZipEntry entry)
		{
			if (this.ReadProgress != null)
			{
				lock (this.LOCK)
				{
					ReadProgressEventArgs e = ReadProgressEventArgs.ByteUpdate(this.ArchiveNameForEvent, entry, this.ReadStream.Position, this.LengthOfReadStream);
					this.ReadProgress(this, e);
				}
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000F014 File Offset: 0x0000D214
		internal void OnReadEntry(bool before, ZipEntry entry)
		{
			if (this.ReadProgress != null)
			{
				lock (this.LOCK)
				{
					ReadProgressEventArgs e = before ? ReadProgressEventArgs.Before(this.ArchiveNameForEvent, this._entries.Count) : ReadProgressEventArgs.After(this.ArchiveNameForEvent, entry, this._entries.Count);
					this.ReadProgress(this, e);
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000F09C File Offset: 0x0000D29C
		private long LengthOfReadStream
		{
			get
			{
				if (this._lengthOfReadStream == -99L)
				{
					this._lengthOfReadStream = (this._ReadStreamIsOurs ? SharedUtilities.GetFileLength(this._name) : -1L);
				}
				return this._lengthOfReadStream;
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600029E RID: 670 RVA: 0x0000F0D8 File Offset: 0x0000D2D8
		// (remove) Token: 0x0600029F RID: 671 RVA: 0x0000F0F4 File Offset: 0x0000D2F4
		public event EventHandler<ExtractProgressEventArgs> ExtractProgress;

		// Token: 0x060002A0 RID: 672 RVA: 0x0000F110 File Offset: 0x0000D310
		private void OnExtractEntry(int current, bool before, ZipEntry currentEntry, string path)
		{
			if (this.ExtractProgress != null)
			{
				lock (this.LOCK)
				{
					ExtractProgressEventArgs extractProgressEventArgs = new ExtractProgressEventArgs(this.ArchiveNameForEvent, before, this._entries.Count, current, currentEntry, path);
					this.ExtractProgress(this, extractProgressEventArgs);
					if (extractProgressEventArgs.Cancel)
					{
						this._extractOperationCanceled = true;
					}
				}
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000F18C File Offset: 0x0000D38C
		internal bool OnExtractBlock(ZipEntry entry, long bytesWritten, long totalBytesToWrite)
		{
			if (this.ExtractProgress != null)
			{
				lock (this.LOCK)
				{
					ExtractProgressEventArgs extractProgressEventArgs = ExtractProgressEventArgs.ByteUpdate(this.ArchiveNameForEvent, entry, bytesWritten, totalBytesToWrite);
					this.ExtractProgress(this, extractProgressEventArgs);
					if (extractProgressEventArgs.Cancel)
					{
						this._extractOperationCanceled = true;
					}
				}
			}
			return this._extractOperationCanceled;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000F204 File Offset: 0x0000D404
		internal bool OnSingleEntryExtract(ZipEntry entry, string path, bool before)
		{
			if (this.ExtractProgress != null)
			{
				lock (this.LOCK)
				{
					ExtractProgressEventArgs extractProgressEventArgs = before ? ExtractProgressEventArgs.BeforeExtractEntry(this.ArchiveNameForEvent, entry, path) : ExtractProgressEventArgs.AfterExtractEntry(this.ArchiveNameForEvent, entry, path);
					this.ExtractProgress(this, extractProgressEventArgs);
					if (extractProgressEventArgs.Cancel)
					{
						this._extractOperationCanceled = true;
					}
				}
			}
			return this._extractOperationCanceled;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000F290 File Offset: 0x0000D490
		internal bool OnExtractExisting(ZipEntry entry, string path)
		{
			if (this.ExtractProgress != null)
			{
				lock (this.LOCK)
				{
					ExtractProgressEventArgs extractProgressEventArgs = ExtractProgressEventArgs.ExtractExisting(this.ArchiveNameForEvent, entry, path);
					this.ExtractProgress(this, extractProgressEventArgs);
					if (extractProgressEventArgs.Cancel)
					{
						this._extractOperationCanceled = true;
					}
				}
			}
			return this._extractOperationCanceled;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000F304 File Offset: 0x0000D504
		private void OnExtractAllCompleted(string path)
		{
			if (this.ExtractProgress != null)
			{
				lock (this.LOCK)
				{
					ExtractProgressEventArgs e = ExtractProgressEventArgs.ExtractAllCompleted(this.ArchiveNameForEvent, path);
					this.ExtractProgress(this, e);
				}
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000F360 File Offset: 0x0000D560
		private void OnExtractAllStarted(string path)
		{
			if (this.ExtractProgress != null)
			{
				lock (this.LOCK)
				{
					ExtractProgressEventArgs e = ExtractProgressEventArgs.ExtractAllStarted(this.ArchiveNameForEvent, path);
					this.ExtractProgress(this, e);
				}
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060002A6 RID: 678 RVA: 0x0000F3BC File Offset: 0x0000D5BC
		// (remove) Token: 0x060002A7 RID: 679 RVA: 0x0000F3D8 File Offset: 0x0000D5D8
		public event EventHandler<AddProgressEventArgs> AddProgress;

		// Token: 0x060002A8 RID: 680 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		private void OnAddStarted()
		{
			if (this.AddProgress != null)
			{
				lock (this.LOCK)
				{
					AddProgressEventArgs e = AddProgressEventArgs.Started(this.ArchiveNameForEvent);
					this.AddProgress(this, e);
				}
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000F450 File Offset: 0x0000D650
		private void OnAddCompleted()
		{
			if (this.AddProgress != null)
			{
				lock (this.LOCK)
				{
					AddProgressEventArgs e = AddProgressEventArgs.Completed(this.ArchiveNameForEvent);
					this.AddProgress(this, e);
				}
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000F4AC File Offset: 0x0000D6AC
		internal void AfterAddEntry(ZipEntry entry)
		{
			if (this.AddProgress != null)
			{
				lock (this.LOCK)
				{
					AddProgressEventArgs e = AddProgressEventArgs.AfterEntry(this.ArchiveNameForEvent, entry, this._entries.Count);
					this.AddProgress(this, e);
				}
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060002AB RID: 683 RVA: 0x0000F514 File Offset: 0x0000D714
		// (remove) Token: 0x060002AC RID: 684 RVA: 0x0000F530 File Offset: 0x0000D730
		public event EventHandler<ZipErrorEventArgs> ZipError;

		// Token: 0x060002AD RID: 685 RVA: 0x0000F54C File Offset: 0x0000D74C
		internal bool OnZipErrorSaving(ZipEntry entry, Exception exc)
		{
			if (this.ZipError != null)
			{
				lock (this.LOCK)
				{
					ZipErrorEventArgs zipErrorEventArgs = ZipErrorEventArgs.Saving(this.Name, entry, exc);
					this.ZipError(this, zipErrorEventArgs);
					if (zipErrorEventArgs.Cancel)
					{
						this._saveOperationCanceled = true;
					}
				}
			}
			return this._saveOperationCanceled;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000F5C0 File Offset: 0x0000D7C0
		public void ExtractAll(string path)
		{
			this._InternalExtractAll(path, true);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000F5CC File Offset: 0x0000D7CC
		public void ExtractAll(string path, ExtractExistingFileAction extractExistingFile)
		{
			this.ExtractExistingFile = extractExistingFile;
			this._InternalExtractAll(path, true);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000F5E0 File Offset: 0x0000D7E0
		private void _InternalExtractAll(string path, bool overrideExtractExistingProperty)
		{
			bool flag = this.Verbose;
			this._inExtractAll = true;
			try
			{
				this.OnExtractAllStarted(path);
				int num = 0;
				foreach (ZipEntry zipEntry in this._entries.Values)
				{
					if (flag)
					{
						this.StatusMessageTextWriter.WriteLine("\n{1,-22} {2,-8} {3,4}   {4,-8}  {0}", new object[]
						{
							"Name",
							"Modified",
							"Size",
							"Ratio",
							"Packed"
						});
						this.StatusMessageTextWriter.WriteLine(new string('-', 72));
						flag = false;
					}
					if (this.Verbose)
					{
						this.StatusMessageTextWriter.WriteLine("{1,-22} {2,-8} {3,4:F0}%   {4,-8} {0}", new object[]
						{
							zipEntry.FileName,
							zipEntry.LastModified.ToString("yyyy-MM-dd HH:mm:ss"),
							zipEntry.UncompressedSize,
							zipEntry.CompressionRatio,
							zipEntry.CompressedSize
						});
						if (!string.IsNullOrEmpty(zipEntry.Comment))
						{
							this.StatusMessageTextWriter.WriteLine("  Comment: {0}", zipEntry.Comment);
						}
					}
					zipEntry.Password = this._Password;
					this.OnExtractEntry(num, true, zipEntry, path);
					if (overrideExtractExistingProperty)
					{
						zipEntry.ExtractExistingFile = this.ExtractExistingFile;
					}
					zipEntry.Extract(path);
					num++;
					this.OnExtractEntry(num, false, zipEntry, path);
					if (this._extractOperationCanceled)
					{
						break;
					}
				}
				foreach (ZipEntry zipEntry2 in this._entries.Values)
				{
					if (zipEntry2.IsDirectory || zipEntry2.FileName.EndsWith("/"))
					{
						string fileOrDirectory = zipEntry2.FileName.StartsWith("/") ? Path.Combine(path, zipEntry2.FileName.Substring(1)) : Path.Combine(path, zipEntry2.FileName);
						zipEntry2._SetTimes(fileOrDirectory, false);
					}
				}
				this.OnExtractAllCompleted(path);
			}
			finally
			{
				this._inExtractAll = false;
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000F88C File Offset: 0x0000DA8C
		public static ZipFile Read(string fileName)
		{
			return ZipFile.Read(fileName, null, ZipFile.DefaultEncoding);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000F89C File Offset: 0x0000DA9C
		public static ZipFile Read(string fileName, EventHandler<ReadProgressEventArgs> readProgress)
		{
			return ZipFile.Read(fileName, null, ZipFile.DefaultEncoding, readProgress);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000F8AC File Offset: 0x0000DAAC
		public static ZipFile Read(string fileName, TextWriter statusMessageWriter)
		{
			return ZipFile.Read(fileName, statusMessageWriter, ZipFile.DefaultEncoding);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000F8BC File Offset: 0x0000DABC
		public static ZipFile Read(string fileName, TextWriter statusMessageWriter, EventHandler<ReadProgressEventArgs> readProgress)
		{
			return ZipFile.Read(fileName, statusMessageWriter, ZipFile.DefaultEncoding, readProgress);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000F8CC File Offset: 0x0000DACC
		public static ZipFile Read(string fileName, Encoding encoding)
		{
			return ZipFile.Read(fileName, null, encoding);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000F8D8 File Offset: 0x0000DAD8
		public static ZipFile Read(string fileName, Encoding encoding, EventHandler<ReadProgressEventArgs> readProgress)
		{
			return ZipFile.Read(fileName, null, encoding, readProgress);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000F8E4 File Offset: 0x0000DAE4
		public static ZipFile Read(string fileName, TextWriter statusMessageWriter, Encoding encoding)
		{
			return ZipFile.Read(fileName, statusMessageWriter, encoding, null);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000F8F0 File Offset: 0x0000DAF0
		public static ZipFile Read(string fileName, TextWriter statusMessageWriter, Encoding encoding, EventHandler<ReadProgressEventArgs> readProgress)
		{
			ZipFile zipFile = new ZipFile();
			zipFile.ProvisionalAlternateEncoding = encoding;
			zipFile._StatusMessageTextWriter = statusMessageWriter;
			zipFile._name = fileName;
			if (readProgress != null)
			{
				zipFile.ReadProgress = readProgress;
			}
			if (zipFile.Verbose)
			{
				zipFile._StatusMessageTextWriter.WriteLine("reading from {0}...", fileName);
			}
			ZipFile.ReadIntoInstance(zipFile);
			zipFile._fileAlreadyExists = true;
			return zipFile;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000F954 File Offset: 0x0000DB54
		public static ZipFile Read(Stream zipStream)
		{
			return ZipFile.Read(zipStream, null, ZipFile.DefaultEncoding);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000F964 File Offset: 0x0000DB64
		public static ZipFile Read(Stream zipStream, EventHandler<ReadProgressEventArgs> readProgress)
		{
			return ZipFile.Read(zipStream, null, ZipFile.DefaultEncoding, readProgress);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000F974 File Offset: 0x0000DB74
		public static ZipFile Read(Stream zipStream, TextWriter statusMessageWriter)
		{
			return ZipFile.Read(zipStream, statusMessageWriter, ZipFile.DefaultEncoding);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000F984 File Offset: 0x0000DB84
		public static ZipFile Read(Stream zipStream, TextWriter statusMessageWriter, EventHandler<ReadProgressEventArgs> readProgress)
		{
			return ZipFile.Read(zipStream, statusMessageWriter, ZipFile.DefaultEncoding, readProgress);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000F994 File Offset: 0x0000DB94
		public static ZipFile Read(Stream zipStream, Encoding encoding)
		{
			return ZipFile.Read(zipStream, null, encoding);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000F9A0 File Offset: 0x0000DBA0
		public static ZipFile Read(Stream zipStream, Encoding encoding, EventHandler<ReadProgressEventArgs> readProgress)
		{
			return ZipFile.Read(zipStream, null, encoding, readProgress);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000F9AC File Offset: 0x0000DBAC
		public static ZipFile Read(Stream zipStream, TextWriter statusMessageWriter, Encoding encoding)
		{
			return ZipFile.Read(zipStream, statusMessageWriter, encoding, null);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
		public static ZipFile Read(Stream zipStream, TextWriter statusMessageWriter, Encoding encoding, EventHandler<ReadProgressEventArgs> readProgress)
		{
			if (zipStream == null)
			{
				throw new ArgumentException("The stream must be non-null", "zipStream");
			}
			ZipFile zipFile = new ZipFile();
			zipFile._provisionalAlternateEncoding = encoding;
			if (readProgress != null)
			{
				ZipFile zipFile2 = zipFile;
				zipFile2.ReadProgress = (EventHandler<ReadProgressEventArgs>)Delegate.Combine(zipFile2.ReadProgress, readProgress);
			}
			zipFile._StatusMessageTextWriter = statusMessageWriter;
			zipFile._readstream = ((zipStream.Position == 0L) ? zipStream : new OffsetStream(zipStream));
			zipFile._ReadStreamIsOurs = false;
			if (zipFile.Verbose)
			{
				zipFile._StatusMessageTextWriter.WriteLine("reading from stream...");
			}
			ZipFile.ReadIntoInstance(zipFile);
			return zipFile;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000FA58 File Offset: 0x0000DC58
		public static ZipFile Read(byte[] buffer)
		{
			return ZipFile.Read(buffer, null, ZipFile.DefaultEncoding);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000FA68 File Offset: 0x0000DC68
		public static ZipFile Read(byte[] buffer, TextWriter statusMessageWriter)
		{
			return ZipFile.Read(buffer, statusMessageWriter, ZipFile.DefaultEncoding);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000FA78 File Offset: 0x0000DC78
		public static ZipFile Read(byte[] buffer, TextWriter statusMessageWriter, Encoding encoding)
		{
			ZipFile zipFile = new ZipFile();
			zipFile._StatusMessageTextWriter = statusMessageWriter;
			zipFile._provisionalAlternateEncoding = encoding;
			zipFile._readstream = new MemoryStream(buffer);
			zipFile._ReadStreamIsOurs = true;
			if (zipFile.Verbose)
			{
				zipFile._StatusMessageTextWriter.WriteLine("reading from byte[]...");
			}
			ZipFile.ReadIntoInstance(zipFile);
			return zipFile;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000FAD4 File Offset: 0x0000DCD4
		private static void ReadIntoInstance(ZipFile zf)
		{
			Stream readStream = zf.ReadStream;
			try
			{
				if (!readStream.CanSeek)
				{
					ZipFile.ReadIntoInstance_Orig(zf);
					return;
				}
				zf.OnReadStarted();
				uint num = ZipFile.VerifyBeginningOfZipFile(readStream);
				if (num == 101010256U)
				{
					return;
				}
				int num2 = 0;
				bool flag = false;
				long num3 = readStream.Length - 64L;
				long num4 = Math.Max(readStream.Length - 16384L, 10L);
				do
				{
					readStream.Seek(num3, SeekOrigin.Begin);
					long num5 = SharedUtilities.FindSignature(readStream, 101010256);
					if (num5 != -1L)
					{
						flag = true;
					}
					else
					{
						num2++;
						num3 -= (long)(32 * (num2 + 1) * num2);
						if (num3 < 0L)
						{
							num3 = 0L;
						}
					}
				}
				while (!flag && num3 > num4);
				if (flag)
				{
					zf._locEndOfCDS = readStream.Position - 4L;
					byte[] array = new byte[16];
					readStream.Read(array, 0, array.Length);
					zf._diskNumberWithCd = (uint)BitConverter.ToUInt16(array, 2);
					if (zf._diskNumberWithCd == 65535U)
					{
						throw new ZipException("Spanned archives with more than 65534 segments are not supported at this time.");
					}
					zf._diskNumberWithCd += 1U;
					int startIndex = 12;
					uint num6 = BitConverter.ToUInt32(array, startIndex);
					if (num6 == 4294967295U)
					{
						ZipFile.Zip64SeekToCentralDirectory(zf);
					}
					else
					{
						readStream.Seek((long)((ulong)num6), SeekOrigin.Begin);
					}
					ZipFile.ReadCentralDirectory(zf);
				}
				else
				{
					readStream.Seek(0L, SeekOrigin.Begin);
					ZipFile.ReadIntoInstance_Orig(zf);
				}
			}
			catch
			{
				if (zf._ReadStreamIsOurs && zf._readstream != null)
				{
					zf._readstream.Close();
					zf._readstream.Dispose();
					zf._readstream = null;
				}
				throw;
			}
			zf._contentsChanged = false;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
		private static void Zip64SeekToCentralDirectory(ZipFile zf)
		{
			Stream readStream = zf.ReadStream;
			byte[] array = new byte[16];
			readStream.Seek(-40L, SeekOrigin.Current);
			readStream.Read(array, 0, 16);
			long offset = BitConverter.ToInt64(array, 8);
			readStream.Seek(offset, SeekOrigin.Begin);
			uint num = (uint)SharedUtilities.ReadInt(readStream);
			if (num != 101075792U)
			{
				throw new BadReadException(string.Format("  ZipFile::Read(): Bad signature (0x{0:X8}) looking for ZIP64 EoCD Record at position 0x{1:X8}", num, readStream.Position));
			}
			readStream.Read(array, 0, 8);
			long num2 = BitConverter.ToInt64(array, 0);
			array = new byte[num2];
			readStream.Read(array, 0, array.Length);
			offset = BitConverter.ToInt64(array, 36);
			readStream.Seek(offset, SeekOrigin.Begin);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000FD54 File Offset: 0x0000DF54
		private static uint VerifyBeginningOfZipFile(Stream s)
		{
			return (uint)SharedUtilities.ReadInt(s);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000FD70 File Offset: 0x0000DF70
		private static void ReadCentralDirectory(ZipFile zf)
		{
			bool flag = false;
			ZipEntry zipEntry;
			while ((zipEntry = ZipEntry.ReadDirEntry(zf)) != null)
			{
				zipEntry.ResetDirEntry();
				zf.OnReadEntry(true, null);
				if (zf.Verbose)
				{
					zf.StatusMessageTextWriter.WriteLine("entry {0}", zipEntry.FileName);
				}
				zf._entries.Add(zipEntry.FileName, zipEntry);
				if (zipEntry._InputUsesZip64)
				{
					flag = true;
				}
			}
			if (flag)
			{
				zf.UseZip64WhenSaving = Zip64Option.Always;
			}
			if (zf._locEndOfCDS > 0L)
			{
				zf.ReadStream.Seek(zf._locEndOfCDS, SeekOrigin.Begin);
			}
			ZipFile.ReadCentralDirectoryFooter(zf);
			if (zf.Verbose && !string.IsNullOrEmpty(zf.Comment))
			{
				zf.StatusMessageTextWriter.WriteLine("Zip file Comment: {0}", zf.Comment);
			}
			if (zf.Verbose)
			{
				zf.StatusMessageTextWriter.WriteLine("read in {0} entries.", zf._entries.Count);
			}
			zf.OnReadCompleted();
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000FE78 File Offset: 0x0000E078
		private static void ReadIntoInstance_Orig(ZipFile zf)
		{
			zf.OnReadStarted();
			zf._entries = new Dictionary<string, ZipEntry>();
			if (zf.Verbose)
			{
				if (zf.Name == null)
				{
					zf.StatusMessageTextWriter.WriteLine("Reading zip from stream...");
				}
				else
				{
					zf.StatusMessageTextWriter.WriteLine("Reading zip {0}...", zf.Name);
				}
			}
			bool first = true;
			ZipContainer zc = new ZipContainer(zf);
			ZipEntry zipEntry;
			while ((zipEntry = ZipEntry.ReadEntry(zc, first)) != null)
			{
				if (zf.Verbose)
				{
					zf.StatusMessageTextWriter.WriteLine("  {0}", zipEntry.FileName);
				}
				zf._entries.Add(zipEntry.FileName, zipEntry);
				first = false;
			}
			try
			{
				ZipEntry zipEntry2;
				while ((zipEntry2 = ZipEntry.ReadDirEntry(zf)) != null)
				{
					ZipEntry zipEntry3 = zf._entries[zipEntry2.FileName];
					if (zipEntry3 != null)
					{
						zipEntry3._Comment = zipEntry2.Comment;
						if (zipEntry2.IsDirectory)
						{
							zipEntry3.MarkAsDirectory();
						}
					}
				}
				if (zf._locEndOfCDS > 0L)
				{
					zf.ReadStream.Seek(zf._locEndOfCDS, SeekOrigin.Begin);
				}
				ZipFile.ReadCentralDirectoryFooter(zf);
				if (zf.Verbose && !string.IsNullOrEmpty(zf.Comment))
				{
					zf.StatusMessageTextWriter.WriteLine("Zip file Comment: {0}", zf.Comment);
				}
			}
			catch
			{
			}
			zf.OnReadCompleted();
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000FFE8 File Offset: 0x0000E1E8
		private static void ReadCentralDirectoryFooter(ZipFile zf)
		{
			Stream readStream = zf.ReadStream;
			int num = SharedUtilities.ReadSignature(readStream);
			int num2 = 0;
			byte[] array;
			if ((long)num == 101075792L)
			{
				array = new byte[52];
				readStream.Read(array, 0, array.Length);
				long num3 = BitConverter.ToInt64(array, 0);
				if (num3 < 44L)
				{
					throw new ZipException("Bad DataSize in the ZIP64 Central Directory.");
				}
				zf._versionMadeBy = BitConverter.ToUInt16(array, num2);
				num2 += 2;
				zf._versionNeededToExtract = BitConverter.ToUInt16(array, num2);
				num2 += 2;
				zf._diskNumberWithCd = BitConverter.ToUInt32(array, num2);
				num2 += 2;
				array = new byte[num3 - 44L];
				readStream.Read(array, 0, array.Length);
				num = SharedUtilities.ReadSignature(readStream);
				if ((long)num != 117853008L)
				{
					throw new ZipException("Inconsistent metadata in the ZIP64 Central Directory.");
				}
				array = new byte[16];
				readStream.Read(array, 0, array.Length);
				num = SharedUtilities.ReadSignature(readStream);
			}
			if ((long)num != 101010256L)
			{
				readStream.Seek(-4L, SeekOrigin.Current);
				throw new BadReadException(string.Format("ZipFile::ReadCentralDirectoryFooter: Bad signature ({0:X8}) at position 0x{1:X8}", num, readStream.Position));
			}
			array = new byte[16];
			zf.ReadStream.Read(array, 0, array.Length);
			if (zf._diskNumberWithCd == 0U)
			{
				zf._diskNumberWithCd = (uint)BitConverter.ToUInt16(array, 2);
			}
			ZipFile.ReadZipFileComment(zf);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00010140 File Offset: 0x0000E340
		private static void ReadZipFileComment(ZipFile zf)
		{
			byte[] array = new byte[2];
			zf.ReadStream.Read(array, 0, array.Length);
			short num = (short)((int)array[0] + (int)array[1] * 256);
			if (num > 0)
			{
				array = new byte[(int)num];
				zf.ReadStream.Read(array, 0, array.Length);
				string @string = ZipFile.DefaultEncoding.GetString(array, 0, array.Length);
				byte[] bytes = ZipFile.DefaultEncoding.GetBytes(@string);
				if (ZipFile.BlocksAreEqual(array, bytes))
				{
					zf.Comment = @string;
					return;
				}
				Encoding encoding = (zf._provisionalAlternateEncoding.CodePage == 437) ? Encoding.UTF8 : zf._provisionalAlternateEncoding;
				zf.Comment = encoding.GetString(array, 0, array.Length);
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00010200 File Offset: 0x0000E400
		private static bool BlocksAreEqual(byte[] a, byte[] b)
		{
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00010240 File Offset: 0x0000E440
		public static bool IsZipFile(string fileName)
		{
			return ZipFile.IsZipFile(fileName, false);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0001024C File Offset: 0x0000E44C
		public static bool IsZipFile(string fileName, bool testExtract)
		{
			bool result = false;
			try
			{
				if (!File.Exists(fileName))
				{
					return false;
				}
				using (FileStream fileStream = File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					result = ZipFile.IsZipFile(fileStream, testExtract);
				}
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000102BC File Offset: 0x0000E4BC
		public static bool IsZipFile(Stream stream, bool testExtract)
		{
			bool result = false;
			try
			{
				if (!stream.CanRead)
				{
					return false;
				}
				Stream @null = Stream.Null;
				using (ZipFile zipFile = ZipFile.Read(stream, null, Encoding.GetEncoding("IBM437")))
				{
					if (testExtract)
					{
						foreach (ZipEntry zipEntry in zipFile)
						{
							if (!zipEntry.IsDirectory)
							{
								zipEntry.Extract(@null);
							}
						}
					}
				}
				result = true;
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0001038C File Offset: 0x0000E58C
		public void Save()
		{
			try
			{
				bool flag = false;
				this._saveOperationCanceled = false;
				this._numberOfSegmentsForMostRecentSave = 0U;
				this.OnSaveStarted();
				if (this.WriteStream == null)
				{
					throw new BadStateException("You haven't specified where to save the zip.");
				}
				if (this._name != null && this._name.EndsWith(".exe") && !this._SavingSfx)
				{
					throw new BadStateException("You specified an EXE for a plain zip file.");
				}
				if (!this._contentsChanged)
				{
					this.OnSaveCompleted();
					if (this.Verbose)
					{
						this.StatusMessageTextWriter.WriteLine("No save is necessary....");
					}
				}
				else
				{
					this.Reset();
					if (this.Verbose)
					{
						this.StatusMessageTextWriter.WriteLine("saving....");
					}
					if (this._entries.Count >= 65535 && this._zip64 == Zip64Option.Default)
					{
						throw new ZipException("The number of entries is 65535 or greater. Consider setting the UseZip64WhenSaving property on the ZipFile instance.");
					}
					int num = 0;
					ICollection<ZipEntry> collection = this.SortEntriesBeforeSaving ? this.EntriesSorted : this.Entries;
					foreach (ZipEntry zipEntry in collection)
					{
						this.OnSaveEntry(num, zipEntry, true);
						zipEntry.Write(this.WriteStream);
						if (this._saveOperationCanceled)
						{
							break;
						}
						num++;
						this.OnSaveEntry(num, zipEntry, false);
						if (this._saveOperationCanceled)
						{
							break;
						}
						if (zipEntry.IncludedInMostRecentSave)
						{
							flag |= zipEntry.OutputUsedZip64.Value;
						}
					}
					if (!this._saveOperationCanceled)
					{
						ZipSegmentedStream zipSegmentedStream = this.WriteStream as ZipSegmentedStream;
						this._numberOfSegmentsForMostRecentSave = ((zipSegmentedStream != null) ? zipSegmentedStream.CurrentSegment : 1U);
						bool flag2 = ZipOutput.WriteCentralDirectoryStructure(this.WriteStream, collection, this._numberOfSegmentsForMostRecentSave, this._zip64, this.Comment, this.ProvisionalAlternateEncoding);
						this.OnSaveEvent(ZipProgressEventType.Saving_AfterSaveTempArchive);
						this._hasBeenSaved = true;
						this._contentsChanged = false;
						flag = (flag || flag2);
						this._OutputUsesZip64 = new bool?(flag);
						if (this._name != null && (this._temporaryFileName != null || zipSegmentedStream != null))
						{
							this.WriteStream.Close();
							this.WriteStream.Dispose();
							if (this._saveOperationCanceled)
							{
								return;
							}
							if (this._fileAlreadyExists && this._readstream != null)
							{
								this._readstream.Close();
								this._readstream = null;
								foreach (ZipEntry zipEntry2 in collection)
								{
									zipEntry2._archiveStream = null;
								}
							}
							if (this._fileAlreadyExists)
							{
								File.Delete(this._name);
							}
							this.OnSaveEvent(ZipProgressEventType.Saving_BeforeRenameTempArchive);
							File.Move((zipSegmentedStream != null) ? zipSegmentedStream.CurrentName : this._temporaryFileName, this._name);
							this.OnSaveEvent(ZipProgressEventType.Saving_AfterRenameTempArchive);
							this._fileAlreadyExists = true;
						}
						this.NotifyEntriesSaveComplete(collection);
						this.OnSaveCompleted();
						this._JustSaved = true;
					}
				}
			}
			finally
			{
				this.CleanupAfterSaveOperation();
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00010708 File Offset: 0x0000E908
		private void NotifyEntriesSaveComplete(ICollection<ZipEntry> c)
		{
			foreach (ZipEntry zipEntry in c)
			{
				zipEntry.NotifySaveComplete();
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00010758 File Offset: 0x0000E958
		private void RemoveTempFile()
		{
			try
			{
				if (File.Exists(this._temporaryFileName))
				{
					File.Delete(this._temporaryFileName);
				}
			}
			catch (Exception ex)
			{
				if (this.Verbose)
				{
					this.StatusMessageTextWriter.WriteLine("ZipFile::Save: could not delete temp file: {0}.", ex.Message);
				}
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000107BC File Offset: 0x0000E9BC
		private void CleanupAfterSaveOperation()
		{
			if (this._name != null)
			{
				if (this._writestream != null)
				{
					try
					{
						this._writestream.Dispose();
					}
					catch
					{
					}
				}
				this._writestream = null;
				if (this._temporaryFileName != null)
				{
					this.RemoveTempFile();
					this._temporaryFileName = null;
				}
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00010824 File Offset: 0x0000EA24
		public void Save(string fileName)
		{
			if (this._name == null)
			{
				this._writestream = null;
			}
			this._name = fileName;
			if (Directory.Exists(this._name))
			{
				throw new ZipException("Bad Directory", new ArgumentException("That name specifies an existing directory. Please specify a filename.", "fileName"));
			}
			this._contentsChanged = true;
			this._fileAlreadyExists = File.Exists(this._name);
			this.Save();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00010898 File Offset: 0x0000EA98
		public void Save(Stream outputStream)
		{
			if (!outputStream.CanWrite)
			{
				throw new ArgumentException("The outputStream must be a writable stream.");
			}
			this._name = null;
			this._writestream = new CountingStream(outputStream);
			this._contentsChanged = true;
			this._fileAlreadyExists = false;
			this.Save();
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000108D8 File Offset: 0x0000EAD8
		public void AddSelectedFiles(string selectionCriteria)
		{
			this.AddSelectedFiles(selectionCriteria, ".", null, false);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000108E8 File Offset: 0x0000EAE8
		public void AddSelectedFiles(string selectionCriteria, bool recurseDirectories)
		{
			this.AddSelectedFiles(selectionCriteria, ".", null, recurseDirectories);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000108F8 File Offset: 0x0000EAF8
		public void AddSelectedFiles(string selectionCriteria, string directoryOnDisk)
		{
			this.AddSelectedFiles(selectionCriteria, directoryOnDisk, null, false);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00010904 File Offset: 0x0000EB04
		public void AddSelectedFiles(string selectionCriteria, string directoryOnDisk, bool recurseDirectories)
		{
			this.AddSelectedFiles(selectionCriteria, directoryOnDisk, null, recurseDirectories);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00010910 File Offset: 0x0000EB10
		public void AddSelectedFiles(string selectionCriteria, string directoryOnDisk, string directoryPathInArchive)
		{
			this.AddSelectedFiles(selectionCriteria, directoryOnDisk, directoryPathInArchive, false);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0001091C File Offset: 0x0000EB1C
		public void AddSelectedFiles(string selectionCriteria, string directoryOnDisk, string directoryPathInArchive, bool recurseDirectories)
		{
			this._AddOrUpdateSelectedFiles(selectionCriteria, directoryOnDisk, directoryPathInArchive, recurseDirectories, false);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0001092C File Offset: 0x0000EB2C
		public void UpdateSelectedFiles(string selectionCriteria, string directoryOnDisk, string directoryPathInArchive, bool recurseDirectories)
		{
			this._AddOrUpdateSelectedFiles(selectionCriteria, directoryOnDisk, directoryPathInArchive, recurseDirectories, true);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0001093C File Offset: 0x0000EB3C
		private void _AddOrUpdateSelectedFiles(string selectionCriteria, string directoryOnDisk, string directoryPathInArchive, bool recurseDirectories, bool wantUpdate)
		{
			if (directoryOnDisk == null && Directory.Exists(selectionCriteria))
			{
				directoryOnDisk = selectionCriteria;
				selectionCriteria = "*.*";
			}
			else if (string.IsNullOrEmpty(directoryOnDisk))
			{
				directoryOnDisk = ".";
			}
			while (directoryOnDisk.EndsWith("\\"))
			{
				directoryOnDisk = directoryOnDisk.Substring(0, directoryOnDisk.Length - 1);
			}
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding selection '{0}' from dir '{1}'...", selectionCriteria, directoryOnDisk);
			}
			FileSelector fileSelector = new FileSelector(selectionCriteria, this.AddDirectoryWillTraverseReparsePoints);
			ReadOnlyCollection<string> readOnlyCollection = fileSelector.SelectFiles(directoryOnDisk, recurseDirectories);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("found {0} files...", readOnlyCollection.Count);
			}
			this.OnAddStarted();
			AddOrUpdateAction action = wantUpdate ? AddOrUpdateAction.AddOrUpdate : AddOrUpdateAction.AddOnly;
			string oldValue = directoryOnDisk.ToLower();
			foreach (string text in readOnlyCollection)
			{
				string text2 = (directoryPathInArchive == null) ? null : Path.GetDirectoryName(text).ToLower().Replace(oldValue, directoryPathInArchive);
				if (File.Exists(text))
				{
					if (wantUpdate)
					{
						this.UpdateFile(text, text2);
					}
					else
					{
						this.AddFile(text, text2);
					}
				}
				else
				{
					this.AddOrUpdateDirectoryImpl(text, text2, action, false, 0);
				}
			}
			this.OnAddCompleted();
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00010AC0 File Offset: 0x0000ECC0
		public ICollection<ZipEntry> SelectEntries(string selectionCriteria)
		{
			FileSelector fileSelector = new FileSelector(selectionCriteria, this.AddDirectoryWillTraverseReparsePoints);
			return fileSelector.SelectEntries(this);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00010AE8 File Offset: 0x0000ECE8
		public ICollection<ZipEntry> SelectEntries(string selectionCriteria, string directoryPathInArchive)
		{
			FileSelector fileSelector = new FileSelector(selectionCriteria, this.AddDirectoryWillTraverseReparsePoints);
			return fileSelector.SelectEntries(this, directoryPathInArchive);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00010B10 File Offset: 0x0000ED10
		public int RemoveSelectedEntries(string selectionCriteria)
		{
			ICollection<ZipEntry> collection = this.SelectEntries(selectionCriteria);
			this.RemoveEntries(collection);
			return collection.Count;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00010B38 File Offset: 0x0000ED38
		public int RemoveSelectedEntries(string selectionCriteria, string directoryPathInArchive)
		{
			ICollection<ZipEntry> collection = this.SelectEntries(selectionCriteria, directoryPathInArchive);
			this.RemoveEntries(collection);
			return collection.Count;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00010B60 File Offset: 0x0000ED60
		public void ExtractSelectedEntries(string selectionCriteria)
		{
			foreach (ZipEntry zipEntry in this.SelectEntries(selectionCriteria))
			{
				zipEntry.Password = this._Password;
				zipEntry.Extract();
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		public void ExtractSelectedEntries(string selectionCriteria, ExtractExistingFileAction extractExistingFile)
		{
			foreach (ZipEntry zipEntry in this.SelectEntries(selectionCriteria))
			{
				zipEntry.Password = this._Password;
				zipEntry.Extract(extractExistingFile);
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00010C28 File Offset: 0x0000EE28
		public void ExtractSelectedEntries(string selectionCriteria, string directoryPathInArchive)
		{
			foreach (ZipEntry zipEntry in this.SelectEntries(selectionCriteria, directoryPathInArchive))
			{
				zipEntry.Password = this._Password;
				zipEntry.Extract();
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00010C8C File Offset: 0x0000EE8C
		public void ExtractSelectedEntries(string selectionCriteria, string directoryInArchive, string extractDirectory)
		{
			foreach (ZipEntry zipEntry in this.SelectEntries(selectionCriteria, directoryInArchive))
			{
				zipEntry.Password = this._Password;
				zipEntry.Extract(extractDirectory);
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00010CF0 File Offset: 0x0000EEF0
		public void ExtractSelectedEntries(string selectionCriteria, string directoryPathInArchive, string extractDirectory, ExtractExistingFileAction extractExistingFile)
		{
			foreach (ZipEntry zipEntry in this.SelectEntries(selectionCriteria, directoryPathInArchive))
			{
				zipEntry.Password = this._Password;
				zipEntry.Extract(extractDirectory, extractExistingFile);
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00010D58 File Offset: 0x0000EF58
		public void SaveSelfExtractor(string exeToGenerate, SelfExtractorFlavor flavor)
		{
			this.SaveSelfExtractor(exeToGenerate, new SelfExtractorSaveOptions
			{
				Flavor = flavor
			});
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00010D80 File Offset: 0x0000EF80
		public void SaveSelfExtractor(string exeToGenerate, SelfExtractorSaveOptions options)
		{
			if (this._name == null)
			{
				this._writestream = null;
			}
			this._SavingSfx = true;
			this._name = exeToGenerate;
			if (Directory.Exists(this._name))
			{
				throw new ZipException("Bad Directory", new ArgumentException("That name specifies an existing directory. Please specify a filename.", "exeToGenerate"));
			}
			this._contentsChanged = true;
			this._fileAlreadyExists = File.Exists(this._name);
			this._SaveSfxStub(exeToGenerate, options);
			this.Save();
			this._SavingSfx = false;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00010E08 File Offset: 0x0000F008
		private void ExtractResourceToFile(Assembly a, string resourceName, string filename)
		{
			byte[] array = new byte[1024];
			using (Stream manifestResourceStream = a.GetManifestResourceStream(resourceName))
			{
				if (manifestResourceStream == null)
				{
					throw new ZipException(string.Format("missing resource '{0}'", resourceName));
				}
				using (FileStream fileStream = File.OpenWrite(filename))
				{
					int num;
					do
					{
						num = manifestResourceStream.Read(array, 0, array.Length);
						fileStream.Write(array, 0, num);
					}
					while (num > 0);
				}
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00010EA4 File Offset: 0x0000F0A4
		private void _SaveSfxStub(string exeToGenerate, SelfExtractorSaveOptions options)
		{
			string text = null;
			string text2 = null;
			try
			{
				if (File.Exists(exeToGenerate) && this.Verbose)
				{
					this.StatusMessageTextWriter.WriteLine("The existing file ({0}) will be overwritten.", exeToGenerate);
				}
				if (!exeToGenerate.EndsWith(".exe") && this.Verbose)
				{
					this.StatusMessageTextWriter.WriteLine("Warning: The generated self-extracting file will not have an .exe extension.");
				}
				text = ZipFile.GenerateTempPathname("exe");
				Assembly assembly = typeof(ZipFile).Assembly;
				CSharpCodeProvider csharpCodeProvider = new CSharpCodeProvider();
				ZipFile.ExtractorSettings extractorSettings = null;
				foreach (ZipFile.ExtractorSettings extractorSettings2 in ZipFile.SettingsList)
				{
					if (extractorSettings2.Flavor == options.Flavor)
					{
						extractorSettings = extractorSettings2;
						break;
					}
				}
				if (extractorSettings == null)
				{
					throw new BadStateException(string.Format("While saving a Self-Extracting Zip, Cannot find that flavor ({0})?", options.Flavor));
				}
				CompilerParameters compilerParameters = new CompilerParameters();
				compilerParameters.ReferencedAssemblies.Add(assembly.Location);
				if (extractorSettings.ReferencedAssemblies != null)
				{
					foreach (string value in extractorSettings.ReferencedAssemblies)
					{
						compilerParameters.ReferencedAssemblies.Add(value);
					}
				}
				compilerParameters.GenerateInMemory = false;
				compilerParameters.GenerateExecutable = true;
				compilerParameters.IncludeDebugInformation = false;
				compilerParameters.CompilerOptions = "";
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				StringBuilder stringBuilder = new StringBuilder();
				string text3 = ZipFile.GenerateTempPathname("cs");
				using (ZipFile zipFile = ZipFile.Read(executingAssembly.GetManifestResourceStream("Ionic.Zip.Resources.ZippedResources.zip")))
				{
					text2 = ZipFile.GenerateTempPathname("tmp");
					if (string.IsNullOrEmpty(options.IconFile))
					{
						Directory.CreateDirectory(text2);
						ZipEntry zipEntry = zipFile["zippedFile.ico"];
						if ((zipEntry.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
						{
							zipEntry.Attributes ^= FileAttributes.ReadOnly;
						}
						zipEntry.Extract(text2);
						string arg = Path.Combine(text2, "zippedFile.ico");
						CompilerParameters compilerParameters2 = compilerParameters;
						compilerParameters2.CompilerOptions += string.Format("/win32icon:\"{0}\"", arg);
					}
					else
					{
						CompilerParameters compilerParameters3 = compilerParameters;
						compilerParameters3.CompilerOptions += string.Format("/win32icon:\"{0}\"", options.IconFile);
					}
					compilerParameters.OutputAssembly = text;
					if (options.Flavor == SelfExtractorFlavor.WinFormsApplication)
					{
						CompilerParameters compilerParameters4 = compilerParameters;
						compilerParameters4.CompilerOptions += " /target:winexe";
					}
					if (compilerParameters.CompilerOptions == "")
					{
						compilerParameters.CompilerOptions = null;
					}
					if (extractorSettings.CopyThroughResources != null && extractorSettings.CopyThroughResources.Count != 0)
					{
						if (!Directory.Exists(text2))
						{
							Directory.CreateDirectory(text2);
						}
						foreach (string text4 in extractorSettings.CopyThroughResources)
						{
							string text5 = Path.Combine(text2, text4);
							this.ExtractResourceToFile(executingAssembly, text4, text5);
							compilerParameters.EmbeddedResources.Add(text5);
						}
					}
					compilerParameters.EmbeddedResources.Add(assembly.Location);
					stringBuilder.Append("// " + Path.GetFileName(text3) + "\n").Append("// --------------------------------------------\n//\n").Append("// This SFX source file was generated by DotNetZip ").Append(ZipFile.LibraryVersion.ToString()).Append("\n//         at ").Append(DateTime.Now.ToString("yyyy MMMM dd  HH:mm:ss")).Append("\n//\n// --------------------------------------------\n\n\n");
					if (!string.IsNullOrEmpty(options.Description))
					{
						stringBuilder.Append("[assembly: System.Reflection.AssemblyTitle(\"" + options.Description.Replace("\"", "") + "\")]\n");
					}
					else
					{
						stringBuilder.Append("[assembly: System.Reflection.AssemblyTitle(\"DotNetZip SFX Archive\")]\n");
					}
					if (!string.IsNullOrEmpty(options.ProductVersion))
					{
						stringBuilder.Append("[assembly: System.Reflection.AssemblyInformationalVersion(\"" + options.ProductVersion.Replace("\"", "") + "\")]\n");
					}
					string text6 = "Extractor: Copyright © Dino Chiesa 2008, 2009";
					if (!string.IsNullOrEmpty(options.Copyright))
					{
						text6 = text6 + "Contents: " + options.Copyright.Replace("\"", "");
					}
					if (!string.IsNullOrEmpty(options.ProductName))
					{
						stringBuilder.Append("[assembly: System.Reflection.AssemblyProduct(\"").Append(options.ProductName.Replace("\"", "")).Append("\")]\n");
					}
					else
					{
						stringBuilder.Append("[assembly: System.Reflection.AssemblyProduct(\"DotNetZip\")]\n");
					}
					stringBuilder.Append("[assembly: System.Reflection.AssemblyCopyright(\"" + text6 + "\")]\n").Append(string.Format("[assembly: System.Reflection.AssemblyVersion(\"{0}\")]\n", ZipFile.LibraryVersion.ToString()));
					if (options.FileVersion != null)
					{
						stringBuilder.Append(string.Format("[assembly: System.Reflection.AssemblyFileVersion(\"{0}\")]\n", options.FileVersion.ToString()));
					}
					stringBuilder.Append("\n\n\n");
					string text7 = options.DefaultExtractDirectory;
					if (text7 != null)
					{
						text7 = text7.Replace("\"", "").Replace("\\", "\\\\");
					}
					string text8 = options.PostExtractCommandLine;
					if (text8 != null)
					{
						text8 = text8.Replace("\\", "\\\\");
						text8 = text8.Replace("\"", "\\\"");
					}
					foreach (string text9 in extractorSettings.ResourcesToCompile)
					{
						using (Stream stream = zipFile[text9].OpenReader())
						{
							if (stream == null)
							{
								throw new ZipException(string.Format("missing resource '{0}'", text9));
							}
							using (StreamReader streamReader = new StreamReader(stream))
							{
								while (streamReader.Peek() >= 0)
								{
									string text10 = streamReader.ReadLine();
									if (text7 != null)
									{
										text10 = text10.Replace("@@EXTRACTLOCATION", text7);
									}
									text10 = text10.Replace("@@REMOVE_AFTER_EXECUTE", options.RemoveUnpackedFilesAfterExecute.ToString());
									text10 = text10.Replace("@@QUIET", options.Quiet.ToString());
									text10 = text10.Replace("@@EXTRACT_EXISTING_FILE", ((int)options.ExtractExistingFile).ToString());
									if (text8 != null)
									{
										text10 = text10.Replace("@@POST_UNPACK_CMD_LINE", text8);
									}
									stringBuilder.Append(text10).Append("\n");
								}
							}
							stringBuilder.Append("\n\n");
						}
					}
				}
				string text11 = stringBuilder.ToString();
				CompilerResults compilerResults = csharpCodeProvider.CompileAssemblyFromSource(compilerParameters, new string[]
				{
					text11
				});
				if (compilerResults == null)
				{
					throw new SfxGenerationException("Cannot compile the extraction logic!");
				}
				if (this.Verbose)
				{
					foreach (string value2 in compilerResults.Output)
					{
						this.StatusMessageTextWriter.WriteLine(value2);
					}
				}
				if (compilerResults.Errors.Count != 0)
				{
					using (TextWriter textWriter = new StreamWriter(text3))
					{
						textWriter.Write(text11);
						textWriter.Write("\n\n\n// ------------------------------------------------------------------\n");
						textWriter.Write("// Errors during compilation: \n//\n");
						string fileName = Path.GetFileName(text3);
						foreach (object obj in compilerResults.Errors)
						{
							CompilerError compilerError = (CompilerError)obj;
							textWriter.Write(string.Format("//   {0}({1},{2}): {3} {4}: {5}\n//\n", new object[]
							{
								fileName,
								compilerError.Line,
								compilerError.Column,
								compilerError.IsWarning ? "Warning" : "error",
								compilerError.ErrorNumber,
								compilerError.ErrorText
							}));
						}
					}
					throw new SfxGenerationException(string.Format("Errors compiling the extraction logic!  {0}", text3));
				}
				this.OnSaveEvent(ZipProgressEventType.Saving_AfterCompileSelfExtractor);
				using (Stream stream2 = File.OpenRead(text))
				{
					byte[] array = new byte[4000];
					int num = 1;
					while (num != 0)
					{
						num = stream2.Read(array, 0, array.Length);
						if (num != 0)
						{
							this.WriteStream.Write(array, 0, num);
						}
					}
				}
				this.OnSaveEvent(ZipProgressEventType.Saving_AfterSaveTempArchive);
			}
			finally
			{
				try
				{
					if (Directory.Exists(text2))
					{
						try
						{
							Directory.Delete(text2, true);
						}
						catch (Exception ex)
						{
							Console.WriteLine("Exception: {0}", ex.ToString());
						}
					}
					if (File.Exists(text))
					{
						try
						{
							File.Delete(text);
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00011974 File Offset: 0x0000FB74
		internal static string GenerateTempPathname(string extension)
		{
			string name = Assembly.GetExecutingAssembly().GetName().Name;
			string tempPath = Path.GetTempPath();
			int num = 0;
			string text;
			do
			{
				num++;
				string path = string.Format("{0}-{1}-{2}.{3}", new object[]
				{
					name,
					DateTime.Now.ToString("yyyyMMMdd-HHmmss"),
					num,
					extension
				});
				text = Path.Combine(tempPath, path);
			}
			while (File.Exists(text) || Directory.Exists(text));
			return text;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00011A00 File Offset: 0x0000FC00
		public IEnumerator<ZipEntry> GetEnumerator()
		{
			foreach (ZipEntry e in this._entries.Values)
			{
				yield return e;
			}
			yield break;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00011A20 File Offset: 0x0000FC20
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00011A28 File Offset: 0x0000FC28
		[DispId(-4)]
		public IEnumerator GetNewEnum()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400012C RID: 300
		public static readonly Encoding DefaultEncoding = Encoding.GetEncoding("IBM437");

		// Token: 0x0400012D RID: 301
		private TextWriter _StatusMessageTextWriter;

		// Token: 0x0400012E RID: 302
		private bool _CaseSensitiveRetrieval;

		// Token: 0x0400012F RID: 303
		private Stream _readstream;

		// Token: 0x04000130 RID: 304
		private Stream _writestream;

		// Token: 0x04000131 RID: 305
		private ushort _versionMadeBy;

		// Token: 0x04000132 RID: 306
		private ushort _versionNeededToExtract;

		// Token: 0x04000133 RID: 307
		private uint _diskNumberWithCd;

		// Token: 0x04000134 RID: 308
		private int _maxOutputSegmentSize;

		// Token: 0x04000135 RID: 309
		private uint _numberOfSegmentsForMostRecentSave;

		// Token: 0x04000136 RID: 310
		private ZipErrorAction _zipErrorAction;

		// Token: 0x04000137 RID: 311
		private bool _disposed;

		// Token: 0x04000138 RID: 312
		private Dictionary<string, ZipEntry> _entries;

		// Token: 0x04000139 RID: 313
		private List<ZipEntry> _zipEntriesAsList;

		// Token: 0x0400013A RID: 314
		private string _name;

		// Token: 0x0400013B RID: 315
		private string _Comment;

		// Token: 0x0400013C RID: 316
		internal string _Password;

		// Token: 0x0400013D RID: 317
		private bool _emitNtfsTimes = true;

		// Token: 0x0400013E RID: 318
		private bool _emitUnixTimes;

		// Token: 0x0400013F RID: 319
		private CompressionStrategy _Strategy;

		// Token: 0x04000140 RID: 320
		private bool _fileAlreadyExists;

		// Token: 0x04000141 RID: 321
		private string _temporaryFileName;

		// Token: 0x04000142 RID: 322
		private bool _contentsChanged;

		// Token: 0x04000143 RID: 323
		private bool _hasBeenSaved;

		// Token: 0x04000144 RID: 324
		private string _TempFileFolder;

		// Token: 0x04000145 RID: 325
		private bool _ReadStreamIsOurs = true;

		// Token: 0x04000146 RID: 326
		private object LOCK = new object();

		// Token: 0x04000147 RID: 327
		private bool _saveOperationCanceled;

		// Token: 0x04000148 RID: 328
		private bool _extractOperationCanceled;

		// Token: 0x04000149 RID: 329
		private EncryptionAlgorithm _Encryption;

		// Token: 0x0400014A RID: 330
		private bool _JustSaved;

		// Token: 0x0400014B RID: 331
		private long _locEndOfCDS = -1L;

		// Token: 0x0400014C RID: 332
		private bool? _OutputUsesZip64;

		// Token: 0x0400014D RID: 333
		internal bool _inExtractAll;

		// Token: 0x0400014E RID: 334
		private Encoding _provisionalAlternateEncoding = Encoding.GetEncoding("IBM437");

		// Token: 0x0400014F RID: 335
		private int _BufferSize = ZipFile.IoBufferSizeDefault;

		// Token: 0x04000150 RID: 336
		internal ParallelDeflateOutputStream ParallelDeflater;

		// Token: 0x04000151 RID: 337
		private long _ParallelDeflateThreshold;

		// Token: 0x04000152 RID: 338
		internal Zip64Option _zip64;

		// Token: 0x04000153 RID: 339
		private bool _SavingSfx;

		// Token: 0x04000154 RID: 340
		public static readonly int IoBufferSizeDefault = 32768;

		// Token: 0x04000157 RID: 343
		private long _lengthOfReadStream = -99L;

		// Token: 0x0400015B RID: 347
		private static ZipFile.ExtractorSettings[] SettingsList = new ZipFile.ExtractorSettings[]
		{
			new ZipFile.ExtractorSettings
			{
				Flavor = SelfExtractorFlavor.WinFormsApplication,
				ReferencedAssemblies = new List<string>
				{
					"System.dll",
					"System.Windows.Forms.dll",
					"System.Drawing.dll"
				},
				CopyThroughResources = new List<string>
				{
					"Ionic.Zip.WinFormsSelfExtractorStub.resources",
					"Ionic.Zip.Forms.PasswordDialog.resources",
					"Ionic.Zip.Forms.ZipContentsDialog.resources"
				},
				ResourcesToCompile = new List<string>
				{
					"WinFormsSelfExtractorStub.cs",
					"WinFormsSelfExtractorStub.Designer.cs",
					"PasswordDialog.cs",
					"PasswordDialog.Designer.cs",
					"ZipContentsDialog.cs",
					"ZipContentsDialog.Designer.cs",
					"FolderBrowserDialogEx.cs"
				}
			},
			new ZipFile.ExtractorSettings
			{
				Flavor = SelfExtractorFlavor.ConsoleApplication,
				ReferencedAssemblies = new List<string>
				{
					"System.dll"
				},
				CopyThroughResources = null,
				ResourcesToCompile = new List<string>
				{
					"CommandLineSelfExtractorStub.cs"
				}
			}
		};

		// Token: 0x0200005B RID: 91
		private class ExtractorSettings
		{
			// Token: 0x040002E1 RID: 737
			public SelfExtractorFlavor Flavor;

			// Token: 0x040002E2 RID: 738
			public List<string> ReferencedAssemblies;

			// Token: 0x040002E3 RID: 739
			public List<string> CopyThroughResources;

			// Token: 0x040002E4 RID: 740
			public List<string> ResourcesToCompile;
		}
	}
}
