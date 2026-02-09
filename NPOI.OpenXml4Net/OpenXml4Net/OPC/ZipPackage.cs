using System;
using System.Collections;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.OpenXml4Net.OPC.Internal;
using NPOI.OpenXml4Net.OPC.Internal.Marshallers;
using NPOI.OpenXml4Net.Util;
using NPOI.Util;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000029 RID: 41
	public class ZipPackage : OPCPackage
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x0000882C File Offset: 0x00006A2C
		public ZipPackage() : base(OPCPackage.defaultPackageAccess)
		{
			this.zipArchive = null;
			try
			{
				this.contentTypeManager = new ZipContentTypeManager(null, this);
			}
			catch (InvalidFormatException)
			{
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00008870 File Offset: 0x00006A70
		public ZipPackage(Stream filestream, PackageAccess access) : base(access)
		{
			this.isStream = true;
			this.zipArchive = new ZipInputStreamZipEntrySource(new ZipInputStream(filestream));
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00008894 File Offset: 0x00006A94
		public ZipPackage(string path, PackageAccess access) : base(access)
		{
			ZipFile zipFile = null;
			try
			{
				zipFile = ZipHelper.OpenZipFile(path);
			}
			catch (IOException innerException)
			{
				throw new InvalidOperationException("Can't open the specified file: '" + path + "'", innerException);
			}
			this.zipArchive = new ZipFileZipEntrySource(zipFile);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000088E8 File Offset: 0x00006AE8
		public ZipPackage(FileInfo file, PackageAccess access) : base(access)
		{
			ZipFile zipFile = null;
			try
			{
				zipFile = ZipHelper.OpenZipFile(file);
			}
			catch (IOException innerException)
			{
				throw new InvalidOperationException("Can't open the specified file: '" + file + "'", innerException);
			}
			this.zipArchive = new ZipFileZipEntrySource(zipFile);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000893C File Offset: 0x00006B3C
		protected override PackagePart[] GetPartsImpl()
		{
			if (this.partList == null)
			{
				this.partList = new PackagePartCollection();
			}
			if (this.zipArchive == null)
			{
				PackagePart[] array = new PackagePart[this.partList.Values.Count];
				this.partList.Values.CopyTo(array, 0);
				return array;
			}
			IEnumerator entries = this.zipArchive.Entries;
			while (entries.MoveNext())
			{
				object obj = entries.Current;
				ZipEntry zipEntry = (ZipEntry)obj;
				if (zipEntry.Name.ToLower().Equals("[Content_Types].xml".ToLower()))
				{
					try
					{
						this.contentTypeManager = new ZipContentTypeManager(this.ZipArchive.GetInputStream(zipEntry), this);
						break;
					}
					catch (IOException ex)
					{
						throw new InvalidFormatException(ex.Message);
					}
				}
			}
			if (this.contentTypeManager == null)
			{
				throw new InvalidFormatException("Package should contain a content type part [M1.13]");
			}
			entries = this.zipArchive.Entries;
			while (entries.MoveNext())
			{
				object obj2 = entries.Current;
				ZipEntry zipEntry2 = (ZipEntry)obj2;
				PackagePartName packagePartName = this.BuildPartName(zipEntry2);
				if (packagePartName != null)
				{
					string contentType = this.contentTypeManager.GetContentType(packagePartName);
					if (contentType != null && contentType.Equals(ContentTypes.RELATIONSHIPS_PART))
					{
						try
						{
							this.partList[packagePartName] = new ZipPackagePart(this, zipEntry2, packagePartName, contentType);
						}
						catch (InvalidOperationException ex2)
						{
							throw new InvalidFormatException(ex2.Message);
						}
					}
				}
			}
			entries = this.zipArchive.Entries;
			while (entries.MoveNext())
			{
				object obj3 = entries.Current;
				ZipEntry zipEntry3 = obj3 as ZipEntry;
				PackagePartName packagePartName2 = this.BuildPartName(zipEntry3);
				if (packagePartName2 != null)
				{
					string contentType2 = this.contentTypeManager.GetContentType(packagePartName2);
					if (contentType2 == null || !contentType2.Equals(ContentTypes.RELATIONSHIPS_PART))
					{
						if (contentType2 != null)
						{
							try
							{
								this.partList[packagePartName2] = new ZipPackagePart(this, zipEntry3, packagePartName2, contentType2);
								continue;
							}
							catch (InvalidOperationException ex3)
							{
								throw new InvalidFormatException(ex3.Message);
							}
						}
						throw new InvalidFormatException("The part " + packagePartName2.URI.OriginalString + " does not have any content type ! Rule: Package require content types when retrieving a part from a package. [M.1.14]");
					}
				}
			}
			ZipPackagePart[] array2 = new ZipPackagePart[this.partList.Count];
			this.partList.Values.CopyTo(array2, 0);
			return array2;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00008B78 File Offset: 0x00006D78
		private PackagePartName BuildPartName(ZipEntry entry)
		{
			PackagePartName result;
			try
			{
				if (entry.Name.ToLower().Equals("[Content_Types].xml".ToLower()))
				{
					result = null;
				}
				else
				{
					result = PackagingUriHelper.CreatePartName(ZipHelper.GetOPCNameFromZipItemName(entry.Name));
				}
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00008BD0 File Offset: 0x00006DD0
		protected override PackagePart CreatePartImpl(PackagePartName partName, string contentType, bool loadRelationships)
		{
			if (contentType == null)
			{
				throw new ArgumentException("contentType");
			}
			if (partName == null)
			{
				throw new ArgumentException("partName");
			}
			PackagePart result;
			try
			{
				result = new MemoryPackagePart(this, partName, contentType, loadRelationships);
			}
			catch (InvalidFormatException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00008C1C File Offset: 0x00006E1C
		protected override void RemovePartImpl(PackagePartName partName)
		{
			if (partName == null)
			{
				throw new ArgumentException("partUri");
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00008C2C File Offset: 0x00006E2C
		protected override void FlushImpl()
		{
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00008C30 File Offset: 0x00006E30
		protected override void CloseImpl()
		{
			base.Flush();
			if (this.originalPackagePath != null && !"".Equals(this.originalPackagePath))
			{
				if (File.Exists(this.originalPackagePath))
				{
					string text = this.GenerateTempFileName(FileHelper.GetDirectory(this.originalPackagePath));
					FileInfo fileInfo = TempFile.CreateTempFile(text, ".tmp");
					try
					{
						FileStream fileStream = File.OpenWrite(fileInfo.FullName);
						base.Save(fileStream);
						if (this.zipArchive != null)
						{
							this.zipArchive.Close();
						}
						fileStream.Close();
						FileHelper.CopyFile(fileInfo.FullName, this.originalPackagePath);
						return;
					}
					finally
					{
						File.Delete(text);
						ZipPackage.logger.Log(5, "The temporary file: '" + text + "' cannot be deleted ! Make sure that no other application use it.");
					}
				}
				throw new InvalidOperationException("Can't close a package not previously open with the open() method !");
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00008D0C File Offset: 0x00006F0C
		private string GenerateTempFileName(string directory)
		{
			string text;
			FileInfo fileInfo;
			do
			{
				text = directory + "\\OpenXml4Net" + DateTime.Now.Ticks;
				fileInfo = new FileInfo(text);
			}
			while (File.Exists(text));
			return fileInfo.Name;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00008D50 File Offset: 0x00006F50
		protected override void RevertImpl()
		{
			try
			{
				if (this.zipArchive != null)
				{
					this.zipArchive.Close();
				}
			}
			catch (IOException)
			{
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00008D88 File Offset: 0x00006F88
		protected override PackagePart GetPartImpl(PackagePartName partName)
		{
			if (this.partList.ContainsKey(partName))
			{
				return this.partList[partName];
			}
			return null;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00008DA8 File Offset: 0x00006FA8
		protected override void SaveImpl(Stream outputStream)
		{
			base.ThrowExceptionIfReadOnly();
			ZipOutputStream zipOutputStream = null;
			try
			{
				if (!(outputStream is ZipOutputStream))
				{
					zipOutputStream = new ZipOutputStream(outputStream);
				}
				else
				{
					zipOutputStream = (ZipOutputStream)outputStream;
				}
				zipOutputStream.UseZip64 = UseZip64.Off;
				if (base.GetPartsByRelationshipType("http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties").Count == 0 && base.GetPartsByRelationshipType("http://schemas.openxmlformats.org/officedocument/2006/relationships/metadata/core-properties").Count == 0)
				{
					ZipPackage.logger.Log(1, "Save core properties part");
					base.GetPackageProperties();
					base.AddPackagePart(this.packageProperties);
					this.relationships.AddRelationship(this.packageProperties.PartName.URI, TargetMode.Internal, "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties", null);
					if (!this.contentTypeManager.IsContentTypeRegister(ContentTypes.CORE_PROPERTIES_PART))
					{
						this.contentTypeManager.AddContentType(this.packageProperties.PartName, ContentTypes.CORE_PROPERTIES_PART);
					}
				}
				ZipPackage.logger.Log(1, "Save package relationships");
				ZipPartMarshaller.MarshallRelationshipPart(base.Relationships, PackagingUriHelper.PACKAGE_RELATIONSHIPS_ROOT_PART_NAME, zipOutputStream);
				ZipPackage.logger.Log(1, "Save content types part");
				this.contentTypeManager.Save(zipOutputStream);
				foreach (PackagePart packagePart in base.GetParts())
				{
					if (!packagePart.IsRelationshipPart)
					{
						ZipPackage.logger.Log(1, "Save part '" + ZipHelper.GetZipItemNameFromOPCName(packagePart.PartName.Name) + "'");
						if (this.partMarshallers.ContainsKey(packagePart._contentType))
						{
							PartMarshaller partMarshaller = this.partMarshallers[packagePart._contentType];
							if (!partMarshaller.Marshall(packagePart, zipOutputStream))
							{
								throw new OpenXml4NetException(string.Concat(new object[]
								{
									"The part ",
									packagePart.PartName.URI,
									" fail to be saved in the stream with marshaller ",
									partMarshaller
								}));
							}
						}
						else if (!this.defaultPartMarshaller.Marshall(packagePart, zipOutputStream))
						{
							throw new OpenXml4NetException(string.Concat(new object[]
							{
								"The part ",
								packagePart.PartName.URI,
								" fail to be saved in the stream with marshaller ",
								this.defaultPartMarshaller
							}));
						}
					}
				}
				if (this.isStream)
				{
					zipOutputStream.Finish();
				}
				else
				{
					zipOutputStream.Close();
				}
			}
			catch (Exception ex)
			{
				ZipPackage.logger.Log(7, "fail to save: an error occurs while saving the package : " + ex.Message);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00009048 File Offset: 0x00007248
		public ZipEntrySource ZipArchive
		{
			get
			{
				return this.zipArchive;
			}
		}

		// Token: 0x040000E5 RID: 229
		private static POILogger logger = POILogFactory.GetLogger(typeof(ZipPackage));

		// Token: 0x040000E6 RID: 230
		private ZipEntrySource zipArchive;

		// Token: 0x040000E7 RID: 231
		private bool isStream;
	}
}
