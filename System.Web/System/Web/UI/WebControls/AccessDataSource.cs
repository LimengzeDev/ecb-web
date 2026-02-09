using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200036E RID: 878
	[Designer("System.Web.UI.Design.WebControls.AccessDataSourceDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxBitmap(typeof(AccessDataSource))]
	[WebSysDescription("AccessDataSource_Description")]
	[WebSysDisplayName("AccessDataSource_DisplayName")]
	public class AccessDataSource : SqlDataSource
	{
		// Token: 0x06002875 RID: 10357 RVA: 0x00082C67 File Offset: 0x00080E67
		public AccessDataSource()
		{
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x00082C6F File Offset: 0x00080E6F
		public AccessDataSource(string dataFile, string selectCommand)
		{
			if (string.IsNullOrEmpty(dataFile))
			{
				throw new ArgumentNullException("dataFile");
			}
			this.DataFile = dataFile;
			base.SelectCommand = selectCommand;
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x00082C98 File Offset: 0x00080E98
		internal override DataSourceCache Cache
		{
			get
			{
				if (this._cache == null)
				{
					this._cache = new FileDataSourceCache();
				}
				return this._cache;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x00082CB3 File Offset: 0x00080EB3
		// (set) Token: 0x06002879 RID: 10361 RVA: 0x00082CCF File Offset: 0x00080ECF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string ConnectionString
		{
			get
			{
				if (this._connectionString == null)
				{
					this._connectionString = this.CreateConnectionString();
				}
				return this._connectionString;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("AccessDataSource_CannotSetConnectionString"));
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x00082CE0 File Offset: 0x00080EE0
		// (set) Token: 0x0600287B RID: 10363 RVA: 0x00082CF6 File Offset: 0x00080EF6
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.MdbDataFileEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebCategory("Data")]
		[WebSysDescription("AccessDataSource_DataFile")]
		public string DataFile
		{
			get
			{
				if (this._dataFile != null)
				{
					return this._dataFile;
				}
				return string.Empty;
			}
			set
			{
				if (this.DataFile != value)
				{
					this._dataFile = value;
					this._connectionString = null;
					this._physicalDataFile = null;
					this.RaiseDataSourceChangedEvent(EventArgs.Empty);
				}
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x00082D28 File Offset: 0x00080F28
		private FileDataSourceCache FileDataSourceCache
		{
			get
			{
				return this.Cache as FileDataSourceCache;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x0600287D RID: 10365 RVA: 0x00082D42 File Offset: 0x00080F42
		private string PhysicalDataFile
		{
			get
			{
				if (this._physicalDataFile == null)
				{
					this._physicalDataFile = this.GetPhysicalDataFilePath();
				}
				return this._physicalDataFile;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x00082D5E File Offset: 0x00080F5E
		internal string NativeProvider
		{
			get
			{
				if (this.IsAccess2007)
				{
					return "Microsoft.ACE.OLEDB.12.0";
				}
				return "Microsoft.Jet.OLEDB.4.0";
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x0600287F RID: 10367 RVA: 0x00082D73 File Offset: 0x00080F73
		internal virtual bool IsAccess2007
		{
			get
			{
				return Path.GetExtension(this.PhysicalDataFile) == ".accdb";
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002880 RID: 10368 RVA: 0x00082D8A File Offset: 0x00080F8A
		// (set) Token: 0x06002881 RID: 10369 RVA: 0x00082D91 File Offset: 0x00080F91
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string ProviderName
		{
			get
			{
				return "System.Data.OleDb";
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("AccessDataSource_CannotSetProvider", new object[]
				{
					this.ID
				}));
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002882 RID: 10370 RVA: 0x00082DB1 File Offset: 0x00080FB1
		// (set) Token: 0x06002883 RID: 10371 RVA: 0x00082DB1 File Offset: 0x00080FB1
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string SqlCacheDependency
		{
			get
			{
				throw new NotSupportedException(SR.GetString("AccessDataSource_SqlCacheDependencyNotSupported", new object[]
				{
					this.ID
				}));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("AccessDataSource_SqlCacheDependencyNotSupported", new object[]
				{
					this.ID
				}));
			}
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x00082DD4 File Offset: 0x00080FD4
		private void AddCacheFileDependency()
		{
			this.FileDataSourceCache.FileDependencies.Clear();
			string physicalDataFile = this.PhysicalDataFile;
			if (physicalDataFile.Length > 0)
			{
				this.FileDataSourceCache.FileDependencies.Add(physicalDataFile);
			}
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x00082E13 File Offset: 0x00081013
		private string CreateConnectionString()
		{
			return "Provider=" + this.NativeProvider + "; Data Source=" + this.PhysicalDataFile;
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x00082E30 File Offset: 0x00081030
		protected override SqlDataSourceView CreateDataSourceView(string viewName)
		{
			return new AccessDataSourceView(this, viewName, this.Context);
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x00082E3F File Offset: 0x0008103F
		protected override DbProviderFactory GetDbProviderFactory()
		{
			return OleDbFactory.Instance;
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x00082E48 File Offset: 0x00081048
		private string GetPhysicalDataFilePath()
		{
			string text = this.DataFile;
			if (text.Length == 0)
			{
				return null;
			}
			if (!UrlPath.IsAbsolutePhysicalPath(text))
			{
				if (base.DesignMode)
				{
					throw new NotSupportedException(SR.GetString("AccessDataSource_DesignTimeRelativePathsNotSupported", new object[]
					{
						this.ID
					}));
				}
				text = this.Context.Request.MapPath(text, base.AppRelativeTemplateSourceDirectory, true);
			}
			HttpRuntime.CheckFilePermission(text, true);
			if (!HttpRuntime.HasPathDiscoveryPermission(text))
			{
				throw new HttpException(SR.GetString("AccessDataSource_NoPathDiscoveryPermission", new object[]
				{
					HttpRuntime.GetSafePath(text),
					this.ID
				}));
			}
			return text;
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x00082EE6 File Offset: 0x000810E6
		internal override void SaveDataToCache(int startRowIndex, int maximumRows, object data, CacheDependency dependency)
		{
			this.AddCacheFileDependency();
			base.SaveDataToCache(startRowIndex, maximumRows, data, dependency);
		}

		// Token: 0x04001DF5 RID: 7669
		private const string OleDbProviderName = "System.Data.OleDb";

		// Token: 0x04001DF6 RID: 7670
		private const string JetProvider = "Microsoft.Jet.OLEDB.4.0";

		// Token: 0x04001DF7 RID: 7671
		private const string Access2007Provider = "Microsoft.ACE.OLEDB.12.0";

		// Token: 0x04001DF8 RID: 7672
		private const string Access2007FileExtension = ".accdb";

		// Token: 0x04001DF9 RID: 7673
		private FileDataSourceCache _cache;

		// Token: 0x04001DFA RID: 7674
		private string _connectionString;

		// Token: 0x04001DFB RID: 7675
		private string _dataFile;

		// Token: 0x04001DFC RID: 7676
		private string _physicalDataFile;
	}
}
