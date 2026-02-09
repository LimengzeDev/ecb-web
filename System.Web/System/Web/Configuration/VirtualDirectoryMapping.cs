using System;
using System.IO;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200076E RID: 1902
	public sealed class VirtualDirectoryMapping
	{
		// Token: 0x06005BA4 RID: 23460 RVA: 0x0013D70B File Offset: 0x0013B90B
		public VirtualDirectoryMapping(string physicalDirectory, bool isAppRoot) : this(null, physicalDirectory, isAppRoot, "web.config")
		{
		}

		// Token: 0x06005BA5 RID: 23461 RVA: 0x0013D71B File Offset: 0x0013B91B
		public VirtualDirectoryMapping(string physicalDirectory, bool isAppRoot, string configFileBaseName) : this(null, physicalDirectory, isAppRoot, configFileBaseName)
		{
		}

		// Token: 0x06005BA6 RID: 23462 RVA: 0x0013D727 File Offset: 0x0013B927
		private VirtualDirectoryMapping(VirtualPath virtualDirectory, string physicalDirectory, bool isAppRoot, string configFileBaseName)
		{
			this._virtualDirectory = virtualDirectory;
			this._isAppRoot = isAppRoot;
			this.PhysicalDirectory = physicalDirectory;
			this.ConfigFileBaseName = configFileBaseName;
		}

		// Token: 0x06005BA7 RID: 23463 RVA: 0x0013D74C File Offset: 0x0013B94C
		internal VirtualDirectoryMapping Clone()
		{
			return new VirtualDirectoryMapping(this._virtualDirectory, this._physicalDirectory, this._isAppRoot, this._configFileBaseName);
		}

		// Token: 0x17001AD9 RID: 6873
		// (get) Token: 0x06005BA8 RID: 23464 RVA: 0x0013D76B File Offset: 0x0013B96B
		public string VirtualDirectory
		{
			get
			{
				if (!(this._virtualDirectory != null))
				{
					return string.Empty;
				}
				return this._virtualDirectory.VirtualPathString;
			}
		}

		// Token: 0x17001ADA RID: 6874
		// (get) Token: 0x06005BA9 RID: 23465 RVA: 0x0013D78C File Offset: 0x0013B98C
		internal VirtualPath VirtualDirectoryObject
		{
			get
			{
				return this._virtualDirectory;
			}
		}

		// Token: 0x06005BAA RID: 23466 RVA: 0x0013D794 File Offset: 0x0013B994
		internal void SetVirtualDirectory(VirtualPath virtualDirectory)
		{
			this._virtualDirectory = virtualDirectory;
		}

		// Token: 0x17001ADB RID: 6875
		// (get) Token: 0x06005BAB RID: 23467 RVA: 0x0013D79D File Offset: 0x0013B99D
		// (set) Token: 0x06005BAC RID: 23468 RVA: 0x0013D7A8 File Offset: 0x0013B9A8
		public string PhysicalDirectory
		{
			get
			{
				return this._physicalDirectory;
			}
			set
			{
				string text = value;
				if (string.IsNullOrEmpty(text))
				{
					text = null;
				}
				else
				{
					if (UrlPath.PathEndsWithExtraSlash(text))
					{
						text = text.Substring(0, text.Length - 1);
					}
					if (FileUtil.IsSuspiciousPhysicalPath(text))
					{
						throw ExceptionUtil.ParameterInvalid("PhysicalDirectory");
					}
				}
				this._physicalDirectory = text;
			}
		}

		// Token: 0x17001ADC RID: 6876
		// (get) Token: 0x06005BAD RID: 23469 RVA: 0x0013D7F5 File Offset: 0x0013B9F5
		// (set) Token: 0x06005BAE RID: 23470 RVA: 0x0013D7FD File Offset: 0x0013B9FD
		public bool IsAppRoot
		{
			get
			{
				return this._isAppRoot;
			}
			set
			{
				this._isAppRoot = value;
			}
		}

		// Token: 0x17001ADD RID: 6877
		// (get) Token: 0x06005BAF RID: 23471 RVA: 0x0013D806 File Offset: 0x0013BA06
		// (set) Token: 0x06005BB0 RID: 23472 RVA: 0x0013D80E File Offset: 0x0013BA0E
		public string ConfigFileBaseName
		{
			get
			{
				return this._configFileBaseName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw ExceptionUtil.PropertyInvalid("ConfigFileBaseName");
				}
				this._configFileBaseName = value;
			}
		}

		// Token: 0x06005BB1 RID: 23473 RVA: 0x0013D82C File Offset: 0x0013BA2C
		internal void Validate()
		{
			if (this._physicalDirectory != null)
			{
				string text = Path.Combine(this._physicalDirectory, this._configFileBaseName);
				string fullPath = Path.GetFullPath(text);
				if (Path.GetDirectoryName(fullPath) != this._physicalDirectory || Path.GetFileName(fullPath) != this._configFileBaseName || FileUtil.IsSuspiciousPhysicalPath(text))
				{
					throw ExceptionUtil.ParameterInvalid("configFileBaseName");
				}
			}
		}

		// Token: 0x04003043 RID: 12355
		private VirtualPath _virtualDirectory;

		// Token: 0x04003044 RID: 12356
		private string _physicalDirectory;

		// Token: 0x04003045 RID: 12357
		private string _configFileBaseName;

		// Token: 0x04003046 RID: 12358
		private bool _isAppRoot;

		// Token: 0x04003047 RID: 12359
		private const string DEFAULT_BASE_NAME = "web.config";
	}
}
