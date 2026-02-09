using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.Compilation;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006C1 RID: 1729
	public sealed class CodeSubDirectory : ConfigurationElement
	{
		// Token: 0x06005361 RID: 21345 RVA: 0x00124BF0 File Offset: 0x00122DF0
		static CodeSubDirectory()
		{
			CodeSubDirectory._properties = new ConfigurationPropertyCollection();
			CodeSubDirectory._properties.Add(CodeSubDirectory._propDirectoryName);
		}

		// Token: 0x06005362 RID: 21346 RVA: 0x00117C72 File Offset: 0x00115E72
		internal CodeSubDirectory()
		{
		}

		// Token: 0x06005363 RID: 21347 RVA: 0x00124C30 File Offset: 0x00122E30
		public CodeSubDirectory(string directoryName)
		{
			this.DirectoryName = directoryName;
		}

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x06005364 RID: 21348 RVA: 0x00124C3F File Offset: 0x00122E3F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CodeSubDirectory._properties;
			}
		}

		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x06005365 RID: 21349 RVA: 0x00124C46 File Offset: 0x00122E46
		// (set) Token: 0x06005366 RID: 21350 RVA: 0x00124C58 File Offset: 0x00122E58
		[ConfigurationProperty("directoryName", IsRequired = true, IsKey = true, DefaultValue = "")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		public string DirectoryName
		{
			get
			{
				return (string)base[CodeSubDirectory._propDirectoryName];
			}
			set
			{
				base[CodeSubDirectory._propDirectoryName] = value;
			}
		}

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x06005367 RID: 21351 RVA: 0x00124C66 File Offset: 0x00122E66
		internal string AssemblyName
		{
			get
			{
				return this.DirectoryName;
			}
		}

		// Token: 0x06005368 RID: 21352 RVA: 0x00124C70 File Offset: 0x00122E70
		internal void DoRuntimeValidation()
		{
			string directoryName = this.DirectoryName;
			if (BuildManager.IsPrecompiledApp)
			{
				return;
			}
			if (!Util.IsValidFileName(directoryName))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_CodeSubDirectory", new object[]
				{
					directoryName
				}), base.ElementInformation.Properties["directoryName"].Source, base.ElementInformation.Properties["directoryName"].LineNumber);
			}
			VirtualPath virtualPath = HttpRuntime.CodeDirectoryVirtualPath.SimpleCombineWithDir(directoryName);
			if (!VirtualPathProvider.DirectoryExistsNoThrow(virtualPath))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_CodeSubDirectory_Not_Exist", new object[]
				{
					virtualPath
				}), base.ElementInformation.Properties["directoryName"].Source, base.ElementInformation.Properties["directoryName"].LineNumber);
			}
			string path = virtualPath.MapPathInternal();
			FindFileData findFileData;
			FindFileData.FindFile(path, out findFileData);
			if (!StringUtil.EqualsIgnoreCase(directoryName, findFileData.FileNameLong))
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_CodeSubDirectory", new object[]
				{
					directoryName
				}), base.ElementInformation.Properties["directoryName"].Source, base.ElementInformation.Properties["directoryName"].LineNumber);
			}
			if (BuildManager.IsReservedAssemblyName(directoryName))
			{
				throw new ConfigurationErrorsException(SR.GetString("Reserved_AssemblyName", new object[]
				{
					directoryName
				}), base.ElementInformation.Properties["directoryName"].Source, base.ElementInformation.Properties["directoryName"].LineNumber);
			}
		}

		// Token: 0x04002BE0 RID: 11232
		private const string dirNameAttribName = "directoryName";

		// Token: 0x04002BE1 RID: 11233
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002BE2 RID: 11234
		private static readonly ConfigurationProperty _propDirectoryName = new ConfigurationProperty("directoryName", typeof(string), null, StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);
	}
}
